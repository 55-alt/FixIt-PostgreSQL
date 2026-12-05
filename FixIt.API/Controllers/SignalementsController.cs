using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FixIt.API.Data;
using FixIt.API.DTOs;
using FixIt.API.Models;

namespace FixIt.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class SignalementsController : ControllerBase
{
    private readonly FixItDbContext _context;

    // Liste officielle des statuts autorisés dans FixIt
    private static readonly string[] StatutsValides =
    [
        "En attente",
        "En cours",
        "En attente d'information",
        "Résolu",
        "Fermé",
        "Rejeté"
    ];

    public SignalementsController(FixItDbContext context)
    {
        _context = context;
    }

    // Helper pour récupérer l'ID et le Rôle de l'utilisateur connecté depuis son Token JWT
    private (int? UserId, string Role, string Nom) GetInfosUtilisateurConnecte()
    {
        var idStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        int? userId = int.TryParse(idStr, out int parsedId) ? parsedId : null;
        string role = User.FindFirstValue(ClaimTypes.Role) ?? "User";
        string nom = User.FindFirstValue(ClaimTypes.Name) ?? "Utilisateur";
        return (userId, role, nom);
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
        var (userId, role, _) = GetInfosUtilisateurConnecte();

        var query = _context.Signalements
            .Include(s => s.Createur)
            .Include(s => s.Technicien)
            .Include(s => s.Commentaires)
            .AsQueryable();

        // Filtrage automatique par rôle :
        // - Un Demandeur ("User") ne voit que ses propres signalements
        // - Un Technicien ("Technician") ne voit QUE les signalements qui lui sont attribués
        // - Un Admin voit tous les signalements
        if (userId.HasValue)
        {
            if (role == "User" || mesSignalementsSeulement)
            {
                query = query.Where(s => s.CreateurId == userId.Value);
            }
            else if (role == "Technician")
            {
                query = query.Where(s => s.TechnicienId == userId.Value);
            }
        }

        // Recherche par titre ou description
        string? termeRecherche = !string.IsNullOrWhiteSpace(search) ? search : recherche;
        if (!string.IsNullOrWhiteSpace(termeRecherche))
        {
            string terme = termeRecherche.Trim().ToLower();
            query = query.Where(s =>
                s.Titre.ToLower().Contains(terme) ||
                s.Description.ToLower().Contains(terme));
        }

        // Filtre par catégorie
        if (!string.IsNullOrWhiteSpace(categorie))
        {
            string cat = categorie.Trim().ToLower();
            query = query.Where(s => s.Categorie.ToLower() == cat);
        }

        // Filtre par priorité
        if (!string.IsNullOrWhiteSpace(priorite))
        {
            string prio = priorite.Trim().ToLower();
            query = query.Where(s => s.Priorite.ToLower() == prio);
        }

        // Filtre par statut
        if (!string.IsNullOrWhiteSpace(statut))
        {
            string st = statut.Trim().ToLower();
            query = query.Where(s => s.Statut.ToLower() == st);
        }

        // Filtre par date (format YYYY-MM-DD)
        if (!string.IsNullOrWhiteSpace(date) && DateTime.TryParse(date, out DateTime dateFiltre))
        {
            var debutJour = dateFiltre.Date;
            var finJour = debutJour.AddDays(1);
            query = query.Where(s => s.DateCreation >= debutJour && s.DateCreation < finJour);
        }

        return await query
            .OrderByDescending(s => s.DateCreation)
            .ToListAsync();
    }

    // GET : api/Signalements/stats (Statistiques réelles adaptées au rôle)
    [HttpGet("stats")]
    public async Task<ActionResult<DashboardStatsDto>> GetStatistiques()
    {
        var (userId, role, _) = GetInfosUtilisateurConnecte();

        var query = _context.Signalements.AsQueryable();

        if (userId.HasValue)
        {
            if (role == "User")
            {
                query = query.Where(s => s.CreateurId == userId.Value);
            }
            else if (role == "Technician")
            {
                query = query.Where(s => s.TechnicienId == userId.Value);
            }
        }

        var liste = await query.ToListAsync();
        int total = liste.Count;

        var stats = new DashboardStatsDto
        {
            Total = total,
            EnAttente = liste.Count(s => s.Statut.Equals("En attente", StringComparison.OrdinalIgnoreCase)),
            EnCours = liste.Count(s => s.Statut.Equals("En cours", StringComparison.OrdinalIgnoreCase)),
            EnAttenteInfo = liste.Count(s => s.Statut.Equals("En attente d'information", StringComparison.OrdinalIgnoreCase)),
            Resolus = liste.Count(s => s.Statut.Equals("Résolu", StringComparison.OrdinalIgnoreCase) || s.Statut.Equals("Resolu", StringComparison.OrdinalIgnoreCase)),
            Fermes = liste.Count(s => s.Statut.Equals("Fermé", StringComparison.OrdinalIgnoreCase)),
            Rejetes = liste.Count(s => s.Statut.Equals("Rejeté", StringComparison.OrdinalIgnoreCase)),
            NonAffectes = liste.Count(s => s.TechnicienId == null)
        };

        // Répartition par catégorie
        string[] categories = ["Matériel", "Réseau", "Logiciel", "Autre"];
        foreach (var cat in categories)
        {
            int count = liste.Count(s => NormaliserCategorie(s.Categorie).Equals(cat, StringComparison.OrdinalIgnoreCase));
            stats.ParCategorie.Add(new RepartitionItemDto
            {
                Label = cat,
                Count = count,
                Percentage = total > 0 ? Math.Round((double)count * 100 / total, 1) : 0
            });
        }

        // Répartition par priorité
        string[] priorites = ["Critique", "Haute", "Moyenne", "Basse"];
        foreach (var prio in priorites)
        {
            int count = liste.Count(s => NormaliserPriorite(s.Priorite).Equals(prio, StringComparison.OrdinalIgnoreCase));
            stats.ParPriorite.Add(new RepartitionItemDto
            {
                Label = prio,
                Count = count,
                Percentage = total > 0 ? Math.Round((double)count * 100 / total, 1) : 0
            });
        }

        // Évolution sur les 7 derniers jours
        for (int i = 6; i >= 0; i--)
        {
            var jour = DateTime.Now.Date.AddDays(-i);
            int count = liste.Count(s => s.DateCreation.Date == jour);
            stats.EvolutionRecente.Add(new RepartitionItemDto
            {
                Label = jour.ToString("dd/MM"),
                Count = count,
                Percentage = total > 0 ? Math.Round((double)count * 100 / total, 1) : 0
            });
        }

        return Ok(stats);
    }

    // GET : api/Signalements/5
    [HttpGet("{id}")]
    public async Task<ActionResult<Signalement>> GetSignalement(int id)
    {
        var signalement = await _context.Signalements
            .Include(s => s.Createur)
            .Include(s => s.Technicien)
            .Include(s => s.Commentaires.OrderBy(c => c.DateCreation))
                .ThenInclude(c => c.Auteur)
            .FirstOrDefaultAsync(s => s.Id == id);

        if (signalement == null)
        {
            return NotFound(new { message = $"Le signalement #{id} est introuvable." });
        }

        var (userId, role, _) = GetInfosUtilisateurConnecte();
        if (userId.HasValue && role == "User" && signalement.CreateurId.HasValue && signalement.CreateurId != userId.Value)
        {
            return StatusCode(403, new { message = "Vous n'êtes pas autorisé à consulter le signalement d'un autre utilisateur." });
        }

        if (userId.HasValue && role == "Technician" && signalement.TechnicienId != userId.Value)
        {
            return StatusCode(403, new { message = "Vous n'êtes autorisé à consulter que les signalements qui vous sont attribués." });
        }

        return signalement;
    }

    // POST : api/Signalements (Créer un signalement)
    [HttpPost]
    public async Task<ActionResult<Signalement>> CreateSignalement(SignalementCreateDto dto)
    {
        var (userId, role, nomUtilisateur) = GetInfosUtilisateurConnecte();

        if (role == "Technician")
        {
            return StatusCode(403, new { message = "Un technicien traite les signalements et ne peut pas en déclarer." });
        }

        // Si la requête est envoyée sans token, rattacher par défaut à l'utilisateur de démo pour compatibilité
        if (!userId.HasValue)
        {
            var defaultUser = await _context.Utilisateurs.FirstOrDefaultAsync(u => u.Role == "User");
            userId = defaultUser?.Id;
            nomUtilisateur = defaultUser?.NomComplet ?? "Utilisateur";
        }

        var signalement = new Signalement
        {
            Titre = dto.Titre.Trim(),
            Categorie = NormaliserCategorie(dto.Categorie),
            Priorite = NormaliserPriorite(dto.Priorite),
            Description = dto.Description.Trim(),
            Statut = "En attente",
            DateCreation = DateTime.Now,
            CreateurId = userId
        };

        _context.Signalements.Add(signalement);
        await _context.SaveChangesAsync();

        // Notification automatique pour l'utilisateur créateur et les administrateurs
        if (userId.HasValue)
        {
            _context.Notifications.Add(new Notification
            {
                UtilisateurId = userId.Value,
                SignalementId = signalement.Id,
                Message = $"Votre signalement « {signalement.Titre} » (#{signalement.Id}) a bien été créé.",
                Type = "Creation",
                DateCreation = DateTime.Now
            });
        }

        var admins = await _context.Utilisateurs.Where(u => u.Role == "Admin").ToListAsync();
        foreach (var admin in admins)
        {
            if (admin.Id != userId)
            {
                _context.Notifications.Add(new Notification
                {
                    UtilisateurId = admin.Id,
                    SignalementId = signalement.Id,
                    Message = $"Nouveau signalement #{signalement.Id} (« {signalement.Titre} ») déclaré par {nomUtilisateur}.",
                    Type = "Creation",
                    DateCreation = DateTime.Now
                });
            }
        }

        await _context.SaveChangesAsync();

        return CreatedAtAction(
            nameof(GetSignalement),
            new { id = signalement.Id },
            signalement
        );
    }

    // PUT : api/Signalements/5 (Modifier le contenu d'un signalement)
    [Authorize]
    [HttpPut("{id}")]
    public async Task<ActionResult<Signalement>> UpdateSignalement(int id, SignalementUpdateDto dto)
    {
        var signalement = await _context.Signalements.FindAsync(id);
        if (signalement == null)
        {
            return NotFound(new { message = $"Le signalement #{id} est introuvable." });
        }

        var (userId, role, _) = GetInfosUtilisateurConnecte();

        // Règle métier : Un utilisateur ("User") ne peut modifier que son propre signalement,
        // et uniquement si son statut est encore "En attente" ou "En attente d'information".
        if (role == "User")
        {
            if (signalement.CreateurId != userId)
            {
                return StatusCode(403, new { message = "Vous ne pouvez modifier que vos propres signalements." });
            }

            if (signalement.Statut != "En attente" && signalement.Statut != "En attente d'information")
            {
                return BadRequest(new { message = "Ce signalement est déjà en cours de traitement ou clôturé et ne peut plus être modifié." });
            }
        }

        signalement.Titre = dto.Titre.Trim();
        signalement.Categorie = NormaliserCategorie(dto.Categorie);
        signalement.Priorite = NormaliserPriorite(dto.Priorite);
        signalement.Description = dto.Description.Trim();
        signalement.DateMiseAJour = DateTime.Now;

        await _context.SaveChangesAsync();

        return await GetSignalement(id);
    }

    // PUT : api/Signalements/5/statut (Faire évoluer le statut + commentaire de résolution)
    [Authorize]
    [HttpPut("{id}/statut")]
    public async Task<ActionResult<Signalement>> ChangerStatut(int id, SignalementStatutDto dto)
    {
        var signalement = await _context.Signalements
            .Include(s => s.Createur)
            .Include(s => s.Technicien)
            .FirstOrDefaultAsync(s => s.Id == id);

        if (signalement == null)
        {
            return NotFound(new { message = $"Le signalement #{id} est introuvable." });
        }

        var (userId, role, nomActeur) = GetInfosUtilisateurConnecte();

        // Vérifier que le statut demandé fait partie des statuts officiels
        string? statutNormalise = StatutsValides.FirstOrDefault(
            s => s.Equals(dto.Statut.Trim(), StringComparison.OrdinalIgnoreCase));

        if (statutNormalise == null)
        {
            return BadRequest(new { message = $"Le statut « {dto.Statut} » n'est pas valide." });
        }

        // Contrôle des droits selon le rôle :
        if (role == "User")
        {
            if (signalement.CreateurId != userId)
            {
                return StatusCode(403, new { message = "Vous ne pouvez ajouter une note que sur vos propres signalements." });
            }
            // Le demandeur peut enregistrer ou compléter la note technique, sans modifier le statut de traitement
            statutNormalise = signalement.Statut;
        }

        if (role == "Technician")
        {
            // Un technicien ne peut pas rejeter définitivement un ticket s'il ne lui appartient pas,
            // mais s'il prend en charge un ticket non affecté, il devient automatiquement le technicien affecté
            if (signalement.TechnicienId == null && userId.HasValue)
            {
                signalement.TechnicienId = userId.Value;
            }
            else if (signalement.TechnicienId != userId)
            {
                return StatusCode(403, new { message = "Ce signalement est attribué à un autre technicien." });
            }
        }

        string ancienStatut = signalement.Statut;
        signalement.Statut = statutNormalise;
        signalement.DateMiseAJour = DateTime.Now;

        if (!string.IsNullOrWhiteSpace(dto.CommentaireResolution))
        {
            signalement.CommentaireResolution = dto.CommentaireResolution.Trim();

            // Ajouter également une trace dans les commentaires du ticket
            if (userId.HasValue)
            {
                _context.Commentaires.Add(new Commentaire
                {
                    SignalementId = signalement.Id,
                    AuteurId = userId.Value,
                    Contenu = $"[Statut → {statutNormalise}] {dto.CommentaireResolution.Trim()}",
                    DateCreation = DateTime.Now
                });
            }
        }

        // Création automatique d'une notification pour le demandeur
        if (signalement.CreateurId.HasValue && signalement.CreateurId != userId)
        {
            string typeNotif = (statutNormalise == "Résolu" || statutNormalise == "Fermé") ? "Resolution" : "Statut";
            _context.Notifications.Add(new Notification
            {
                UtilisateurId = signalement.CreateurId.Value,
                SignalementId = signalement.Id,
                Message = $"Le statut de votre signalement « {signalement.Titre} » est passé de « {ancienStatut} » à « {statutNormalise} » (par {nomActeur}).",
                Type = typeNotif,
                DateCreation = DateTime.Now
            });
        }

        await _context.SaveChangesAsync();

        return await GetSignalement(id);
    }

    // PUT : api/Signalements/5/affecter (et alias /assign - Affecter un technicien par l'Admin ou prise en charge par un Technicien)
    [Authorize(Roles = "Admin,Technician")]
    [HttpPut("{id}/affecter")]
    [HttpPut("{id}/assign")]
    public async Task<ActionResult<Signalement>> AffecterTechnicien(int id, SignalementAssignDto dto)
    {
        var signalement = await _context.Signalements
            .Include(s => s.Createur)
            .Include(s => s.Technicien)
            .FirstOrDefaultAsync(s => s.Id == id);

        if (signalement == null)
        {
            return NotFound(new { message = $"Le signalement #{id} est introuvable." });
        }

        var (userId, role, _) = GetInfosUtilisateurConnecte();

        // Un technicien ne peut s'affecter un ticket qu'à lui-même
        if (role == "Technician" && dto.TechnicienId != userId)
        {
            return StatusCode(403, new { message = "Un technicien ne peut attribuer un signalement qu'à lui-même." });
        }

        if (!string.IsNullOrWhiteSpace(dto.Priorite))
        {
            signalement.Priorite = NormaliserPriorite(dto.Priorite);
        }

        if (dto.TechnicienId.HasValue)
        {
            var technicien = await _context.Utilisateurs
                .FirstOrDefaultAsync(u => u.Id == dto.TechnicienId.Value && (u.Role == "Technician" || u.Role == "Admin"));

            if (technicien == null)
            {
                return BadRequest(new { message = "Le technicien sélectionné est introuvable." });
            }

            signalement.TechnicienId = technicien.Id;
            signalement.DateMiseAJour = DateTime.Now;

            // Si le ticket était "En attente", le passer automatiquement "En cours" lors de l'affectation
            if (signalement.Statut == "En attente")
            {
                signalement.Statut = "En cours";
            }

            // Notification pour le technicien affecté (si affecté par l'Admin)
            if (technicien.Id != userId)
            {
                _context.Notifications.Add(new Notification
                {
                    UtilisateurId = technicien.Id,
                    SignalementId = signalement.Id,
                    Message = $"Le signalement #{signalement.Id} (« {signalement.Titre} ») vous a été affecté par l'administrateur.",
                    Type = "Affectation",
                    DateCreation = DateTime.Now
                });
            }

            // Notification pour le demandeur
            if (signalement.CreateurId.HasValue && signalement.CreateurId != userId)
            {
                _context.Notifications.Add(new Notification
                {
                    UtilisateurId = signalement.CreateurId.Value,
                    SignalementId = signalement.Id,
                    Message = $"Votre signalement « {signalement.Titre} » a été pris en charge par le technicien {technicien.NomComplet}.",
                    Type = "Affectation",
                    DateCreation = DateTime.Now
                });
            }
        }
        else
        {
            // Désaffectation par l'Admin
            signalement.TechnicienId = null;
            signalement.DateMiseAJour = DateTime.Now;
        }

        await _context.SaveChangesAsync();

        return await GetSignalement(id);
    }

    // POST : api/Signalements/5/commentaires (Ajouter un commentaire de suivi)
    [Authorize]
    [HttpPost("{id}/commentaires")]
    public async Task<ActionResult<Commentaire>> AjouterCommentaire(int id, CommentaireCreateDto dto)
    {
        var signalement = await _context.Signalements.FindAsync(id);
        if (signalement == null)
        {
            return NotFound(new { message = $"Le signalement #{id} est introuvable." });
        }

        var (userId, role, nomAuteur) = GetInfosUtilisateurConnecte();
        if (!userId.HasValue)
        {
            return Unauthorized(new { message = "Utilisateur non authentifié." });
        }

        if (role == "User" && signalement.CreateurId != userId.Value)
        {
            return StatusCode(403, new { message = "Vous ne pouvez commenter que vos propres signalements." });
        }

        var commentaire = new Commentaire
        {
            SignalementId = id,
            AuteurId = userId.Value,
            Contenu = dto.Contenu.Trim(),
            DateCreation = DateTime.Now
        };

        // Si le signalement était "En attente d'information" et que le demandeur répond, le repasser "En cours"
        if (role == "User" && signalement.Statut == "En attente d'information")
        {
            signalement.Statut = "En cours";
        }

        signalement.DateMiseAJour = DateTime.Now;
        _context.Commentaires.Add(commentaire);

        // Notifier l'autre partie (le demandeur si c'est le technicien/admin qui écrit, ou le technicien si c'est le demandeur)
        if (role == "User" && signalement.TechnicienId.HasValue)
        {
            _context.Notifications.Add(new Notification
            {
                UtilisateurId = signalement.TechnicienId.Value,
                SignalementId = signalement.Id,
                Message = $"{nomAuteur} a répondu sur le signalement #{signalement.Id} (« {signalement.Titre} »).",
                Type = "Commentaire",
                DateCreation = DateTime.Now
            });
        }
        else if (role != "User" && signalement.CreateurId.HasValue && signalement.CreateurId.Value != userId.Value)
        {
            _context.Notifications.Add(new Notification
            {
                UtilisateurId = signalement.CreateurId.Value,
                SignalementId = signalement.Id,
                Message = $"Nouveau commentaire de {nomAuteur} sur votre signalement « {signalement.Titre} ».",
                Type = "Commentaire",
                DateCreation = DateTime.Now
            });
        }

        await _context.SaveChangesAsync();

        var commentaireComplet = await _context.Commentaires
            .Include(c => c.Auteur)
            .FirstAsync(c => c.Id == commentaire.Id);

        return Ok(commentaireComplet);
    }

    // DELETE : api/Signalements/5 (Supprimer ou annuler un signalement)
    [Authorize]
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteSignalement(int id)
    {
        var signalement = await _context.Signalements.FindAsync(id);
        if (signalement == null)
        {
            return NotFound(new { message = $"Le signalement #{id} est introuvable." });
        }

        var (userId, role, _) = GetInfosUtilisateurConnecte();

        // Règle métier :
        // - L'Admin peut supprimer n'importe quel signalement
        // - Le Demandeur ("User") peut annuler/supprimer son propre signalement uniquement s'il est encore "En attente"
        // - Un Technicien ne supprime pas de signalements
        if (role == "Technician")
        {
            return StatusCode(403, new { message = "Les techniciens ne sont pas autorisés à supprimer des signalements." });
        }

        if (role == "User")
        {
            if (signalement.CreateurId != userId)
            {
                return StatusCode(403, new { message = "Vous ne pouvez annuler que vos propres signalements." });
            }

            if (signalement.Statut != "En attente")
            {
                return BadRequest(new { message = "Impossible d'annuler un signalement déjà pris en charge." });
            }
        }

        _context.Signalements.Remove(signalement);
        await _context.SaveChangesAsync();

        return Ok(new { message = $"Le signalement #{id} a été supprimé avec succès." });
    }

    private static string NormaliserCategorie(string categorie)
    {
        return categorie.Trim().ToLowerInvariant() switch
        {
            "materiel" or "matériel" => "Matériel",
            "reseau" or "réseau" => "Réseau",
            "logiciel" => "Logiciel",
            _ => "Autre"
        };
    }

    private static string NormaliserPriorite(string priorite)
    {
        return priorite.Trim().ToLowerInvariant() switch
        {
            "critique" => "Critique",
            "haute" => "Haute",
            "moyenne" => "Moyenne",
            _ => "Basse"
        };
    }
}
