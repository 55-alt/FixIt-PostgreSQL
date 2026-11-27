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
[ApiController]
public class AuthController : ControllerBase
{
    private readonly FixItDbContext _context;
    private readonly AuthService _authService;

    public AuthController(FixItDbContext context, AuthService authService)
    {
        _context = context;
        _authService = authService;
    }

    // POST : api/Auth/register
    [HttpPost("register")]
    public async Task<ActionResult<AuthResponseDto>> Register(RegisterDto dto)
    {
        string emailNormalise = dto.Email.Trim().ToLowerInvariant();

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
            Role = "User",
            Specialite = string.IsNullOrWhiteSpace(dto.Specialite) ? "Utilisateur / Demandeur" : dto.Specialite.Trim(),
            DateInscription = DateTime.Now,
            Actif = true
        };

        _context.Utilisateurs.Add(nouvelUtilisateur);
        await _context.SaveChangesAsync();

        // Création d'une notification de bienvenue
        _context.Notifications.Add(new Notification
        {
            UtilisateurId = nouvelUtilisateur.Id,
            Message = $"Bienvenue sur FixIt, {nouvelUtilisateur.NomComplet} ! Votre espace est prêt.",
            Type = "Info",
            DateCreation = DateTime.Now
        });
        await _context.SaveChangesAsync();

        var (token, expiration) = _authService.GenererTokenJwt(nouvelUtilisateur);

        return Ok(new AuthResponseDto
        {
            Token = token,
            Expiration = expiration,
            Utilisateur = MapperUtilisateur(nouvelUtilisateur)
        });
    }

    // POST : api/Auth/login
    [HttpPost("login")]
    public async Task<ActionResult<AuthResponseDto>> Login(LoginDto dto)
    {
        string emailNormalise = dto.Email.Trim().ToLowerInvariant();

        var utilisateur = await _context.Utilisateurs
            .FirstOrDefaultAsync(u => u.Email.ToLower() == emailNormalise);

        if (utilisateur == null || !_authService.VerifierMotDePasse(dto.MotDePasse, utilisateur.MotDePasseHash))
        {
            return Unauthorized(new { message = "Adresse email ou mot de passe incorrect." });
        }

        if (!utilisateur.Actif)
        {
            return StatusCode(403, new { message = "Ce compte utilisateur a été désactivé par l'administrateur." });
        }

        var (token, expiration) = _authService.GenererTokenJwt(utilisateur);

        return Ok(new AuthResponseDto
        {
            Token = token,
            Expiration = expiration,
            Utilisateur = MapperUtilisateur(utilisateur)
        });
    }

    // GET : api/Auth/me
    [Authorize]
    [HttpGet("me")]
    public async Task<ActionResult<UtilisateurResponseDto>> GetCurrentUser()
    {
        var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(userIdStr, out int userId))
        {
            return Unauthorized(new { message = "Session invalide." });
        }

        var utilisateur = await _context.Utilisateurs.FindAsync(userId);
        if (utilisateur == null || !utilisateur.Actif)
        {
            return Unauthorized(new { message = "Utilisateur introuvable ou désactivé." });
        }

        return Ok(MapperUtilisateur(utilisateur));
    }

    private static UtilisateurResponseDto MapperUtilisateur(Utilisateur u)
    {
        return new UtilisateurResponseDto
        {
            Id = u.Id,
            NomComplet = u.NomComplet,
            Email = u.Email,
            Role = u.Role,
            Specialite = u.Specialite,
            DateInscription = u.DateInscription,
            Actif = u.Actif
        };
    }
}
