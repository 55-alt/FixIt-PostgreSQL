using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using FixIt.API.DTOs;
using FixIt.API.Models;
using FixIt.API.Services;

namespace FixIt.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class SignalementsController : ControllerBase
{
    private readonly SignalementService _signalementService;

    public SignalementsController(SignalementService signalementService)
    {
        _signalementService = signalementService;
    }

    private UtilisateurConnecte GetUtilisateurConnecte()
    {
        var idStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        int? userId = int.TryParse(idStr, out int parsedId) ? parsedId : null;
        string role = User.FindFirstValue(ClaimTypes.Role) ?? "User";
        string nom = User.FindFirstValue(ClaimTypes.Name) ?? "Utilisateur";
        return new UtilisateurConnecte(userId, role, nom);
    }

    // GET : api/Signalements?search=...&recherche=...&categorie=...&priorite=...&statut=...&date=...
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Signalement>>> GetSignalements(
        [FromQuery] string? search = null,
        [FromQuery] string? recherche = null,
        [FromQuery] string? categorie = null,
        [FromQuery] string? priorite = null,
        [FromQuery] string? statut = null,
        [FromQuery] string? date = null,
        [FromQuery] bool mesSignalementsSeulement = false)
    {
        var filtre = new SignalementFiltre(search, recherche, categorie, priorite, statut, date, mesSignalementsSeulement);
        return await _signalementService.GetSignalementsAsync(GetUtilisateurConnecte(), filtre);
    }

    // GET : api/Signalements/stats (Statistiques réelles adaptées au rôle)
    [HttpGet("stats")]
    public async Task<ActionResult<DashboardStatsDto>> GetStatistiques()
    {
        var stats = await _signalementService.GetStatistiquesAsync(GetUtilisateurConnecte());
        return Ok(stats);
    }

    // GET : api/Signalements/5
    [HttpGet("{id}")]
    public async Task<ActionResult<Signalement>> GetSignalement(int id)
    {
        var resultat = await _signalementService.GetSignalementAsync(id, GetUtilisateurConnecte());
        return resultat.EstSucces ? resultat.Valeur! : ConvertirErreur(resultat);
    }

    // POST : api/Signalements (Créer un signalement)
    [HttpPost]
    public async Task<ActionResult<Signalement>> CreateSignalement(SignalementCreateDto dto)
    {
        var resultat = await _signalementService.CreerSignalementAsync(dto, GetUtilisateurConnecte());
        if (!resultat.EstSucces)
        {
            return ConvertirErreur(resultat);
        }

        return CreatedAtAction(
            nameof(GetSignalement),
            new { id = resultat.Valeur!.Id },
            resultat.Valeur);
    }

    // PUT : api/Signalements/5 (Modifier le contenu d'un signalement)
    [Authorize]
    [HttpPut("{id}")]
    public async Task<ActionResult<Signalement>> UpdateSignalement(int id, SignalementUpdateDto dto)
    {
        var resultat = await _signalementService.ModifierSignalementAsync(id, dto, GetUtilisateurConnecte());
        return resultat.EstSucces ? resultat.Valeur! : ConvertirErreur(resultat);
    }

    // PUT : api/Signalements/5/statut (Faire évoluer le statut + commentaire de résolution)
    [Authorize]
    [HttpPut("{id}/statut")]
    public async Task<ActionResult<Signalement>> ChangerStatut(int id, SignalementStatutDto dto)
    {
        var resultat = await _signalementService.ChangerStatutAsync(id, dto, GetUtilisateurConnecte());
        return resultat.EstSucces ? resultat.Valeur! : ConvertirErreur(resultat);
    }

    // PUT : api/Signalements/5/affecter (et alias /assign)
    [Authorize(Roles = "Admin,Technician")]
    [HttpPut("{id}/affecter")]
    [HttpPut("{id}/assign")]
    public async Task<ActionResult<Signalement>> AffecterTechnicien(int id, SignalementAssignDto dto)
    {
        var resultat = await _signalementService.AffecterTechnicienAsync(id, dto, GetUtilisateurConnecte());
        return resultat.EstSucces ? resultat.Valeur! : ConvertirErreur(resultat);
    }

    // POST : api/Signalements/5/commentaires (Ajouter un commentaire de suivi)
    [Authorize]
    [HttpPost("{id}/commentaires")]
    public async Task<ActionResult<Commentaire>> AjouterCommentaire(int id, CommentaireCreateDto dto)
    {
        var resultat = await _signalementService.AjouterCommentaireAsync(id, dto, GetUtilisateurConnecte());
        return resultat.EstSucces ? Ok(resultat.Valeur) : ConvertirErreur(resultat);
    }

    // DELETE : api/Signalements/5 (Supprimer ou annuler un signalement)
    [Authorize]
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteSignalement(int id)
    {
        var resultat = await _signalementService.SupprimerSignalementAsync(id, GetUtilisateurConnecte());
        return resultat.EstSucces ? Ok(new { message = resultat.Valeur }) : ConvertirErreur(resultat);
    }

    private ActionResult ConvertirErreur<T>(ServiceResult<T> resultat)
    {
        var corps = new { message = resultat.MessageErreur };
        return resultat.Erreur switch
        {
            TypeErreurService.Introuvable => NotFound(corps),
            TypeErreurService.Interdit => StatusCode(403, corps),
            TypeErreurService.RequeteInvalide => BadRequest(corps),
            TypeErreurService.NonAuthentifie => Unauthorized(corps),
            _ => StatusCode(500, corps)
        };
    }
}
