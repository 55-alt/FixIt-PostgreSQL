using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FixIt.API.Data;
using FixIt.API.DTOs;
using FixIt.API.Models;
using FixIt.API.Services;

namespace FixIt.API.Controllers;

[Route("api/[controller]")]
[Route("api/Users")]
[ApiController]
[Authorize]
public class UtilisateursController : ControllerBase
{
    private readonly FixItDbContext _context;
    private readonly AuthService _authService;

    private static readonly string[] RolesValides = ["User", "Technician", "Admin"];

    public UtilisateursController(FixItDbContext context, AuthService authService)
    {
        _context = context;
        _authService = authService;
    }

    // GET : api/Utilisateurs/techniciens (Liste des techniciens actifs pour l'affectation des tickets)
    [HttpGet("techniciens")]
    public async Task<ActionResult<IEnumerable<UtilisateurResponseDto>>> GetTechniciens()
    {
        var techniciens = await _context.Utilisateurs
            .Where(u => u.Role == "Technician" && u.Actif)
            .OrderBy(u => u.NomComplet)
            .Select(u => new UtilisateurResponseDto
            {
                Id = u.Id,
                NomComplet = u.NomComplet,
                Email = u.Email,
                Role = u.Role,
                Specialite = u.Specialite,
                DateInscription = u.DateInscription,
                Actif = u.Actif
            })
            .ToListAsync();

        return Ok(techniciens);
    }

    // GET : api/Utilisateurs (Administration de tous les comptes utilisateurs et techniciens)
    [Authorize(Roles = "Admin")]
    [HttpGet]
    public async Task<ActionResult<IEnumerable<UtilisateurResponseDto>>> GetUtilisateurs()
    {
        var utilisateurs = await _context.Utilisateurs
            .OrderByDescending(u => u.DateInscription)
            .Select(u => new UtilisateurResponseDto
            {
                Id = u.Id,
                NomComplet = u.NomComplet,
                Email = u.Email,
                Role = u.Role,
                Specialite = u.Specialite,
                DateInscription = u.DateInscription,
                Actif = u.Actif
            })
            .ToListAsync();

        return Ok(utilisateurs);
    }

    // POST : api/Utilisateurs (Création d'un compte par l'Administrateur, ex: nouveau Technicien)
    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<ActionResult<UtilisateurResponseDto>> CreerUtilisateur(CreerUtilisateurAdminDto dto)
    {
        string emailNormalise = dto.Email.Trim().ToLowerInvariant();

        if (!RolesValides.Contains(dto.Role))
        {
            return BadRequest(new { message = "Le rôle sélectionné n'est pas valide (User, Technician ou Admin)." });
        }

        bool emailExiste = await _context.Utilisateurs
            .AnyAsync(u => u.Email.ToLower() == emailNormalise);

        if (emailExiste)
        {
            return BadRequest(new { message = "Un compte utilise déjà cette adresse email." });
        }

        var nouvelUtilisateur = new Utilisateur
        {
            NomComplet = dto.NomComplet.Trim(),
            Email = emailNormalise,
            MotDePasseHash = _authService.HacherMotDePasse(dto.MotDePasse),
            Role = dto.Role,
            Specialite = string.IsNullOrWhiteSpace(dto.Specialite) ? null : dto.Specialite.Trim(),
            DateInscription = DateTime.Now,
            Actif = true
        };

        _context.Utilisateurs.Add(nouvelUtilisateur);
        await _context.SaveChangesAsync();

        _context.Notifications.Add(new Notification
        {
            UtilisateurId = nouvelUtilisateur.Id,
            Message = $"Bienvenue sur FixIt, {nouvelUtilisateur.NomComplet} ! Votre compte ({nouvelUtilisateur.Role}) a été créé par l'administrateur.",
            Type = "Info",
            DateCreation = DateTime.Now
        });
        await _context.SaveChangesAsync();

        return Ok(new UtilisateurResponseDto
        {
            Id = nouvelUtilisateur.Id,
            NomComplet = nouvelUtilisateur.NomComplet,
            Email = nouvelUtilisateur.Email,
            Role = nouvelUtilisateur.Role,
            Specialite = nouvelUtilisateur.Specialite,
            DateInscription = nouvelUtilisateur.DateInscription,
            Actif = nouvelUtilisateur.Actif
        });
    }

    // PUT : api/Utilisateurs/5/role (Modification du rôle et de la spécialité par l'Admin)
    [Authorize(Roles = "Admin")]
    [HttpPut("{id}/role")]
    public async Task<ActionResult<UtilisateurResponseDto>> ModifierRole(int id, ModifierRoleUtilisateurDto dto)
    {
        if (!RolesValides.Contains(dto.Role))
        {
            return BadRequest(new { message = "Le rôle spécifié n'est pas valide." });
        }

        var utilisateur = await _context.Utilisateurs.FindAsync(id);
        if (utilisateur == null)
        {
            return NotFound(new { message = "Utilisateur introuvable." });
        }

        utilisateur.Role = dto.Role;
        utilisateur.Specialite = string.IsNullOrWhiteSpace(dto.Specialite) ? null : dto.Specialite.Trim();

        _context.Notifications.Add(new Notification
        {
            UtilisateurId = utilisateur.Id,
            Message = $"Votre profil a été mis à jour par l'administrateur (Rôle : {utilisateur.Role}).",
            Type = "Info",
            DateCreation = DateTime.Now
        });

        await _context.SaveChangesAsync();

        return Ok(new UtilisateurResponseDto
        {
            Id = utilisateur.Id,
            NomComplet = utilisateur.NomComplet,
            Email = utilisateur.Email,
            Role = utilisateur.Role,
            Specialite = utilisateur.Specialite,
            DateInscription = utilisateur.DateInscription,
            Actif = utilisateur.Actif
        });
    }

    // PUT : api/Utilisateurs/5/statut (Activation / Désactivation d'un compte par l'Admin)
    [Authorize(Roles = "Admin")]
    [HttpPut("{id}/statut")]
    public async Task<ActionResult<UtilisateurResponseDto>> ModifierStatut(int id, ModifierStatutUtilisateurDto dto)
    {
        var adminIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (int.TryParse(adminIdStr, out int adminId) && adminId == id && !dto.Actif)
        {
            return BadRequest(new { message = "Vous ne pouvez pas désactiver votre propre compte administrateur." });
        }

        var utilisateur = await _context.Utilisateurs.FindAsync(id);
        if (utilisateur == null)
        {
            return NotFound(new { message = "Utilisateur introuvable." });
        }

        utilisateur.Actif = dto.Actif;
        await _context.SaveChangesAsync();

        return Ok(new UtilisateurResponseDto
        {
            Id = utilisateur.Id,
            NomComplet = utilisateur.NomComplet,
            Email = utilisateur.Email,
            Role = utilisateur.Role,
            Specialite = utilisateur.Specialite,
            DateInscription = utilisateur.DateInscription,
            Actif = utilisateur.Actif
        });
    }
}
