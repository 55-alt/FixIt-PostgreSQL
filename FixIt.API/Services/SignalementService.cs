using Microsoft.EntityFrameworkCore;
using FixIt.API.Data;
using FixIt.API.DTOs;
using FixIt.API.Models;

namespace FixIt.API.Services;

public class SignalementService
{
    private readonly FixItDbContext _context;
    private readonly NotificationService _notificationService;

    private static readonly string[] StatutsValides =
    [
        "En attente",
        "En cours",
        "En attente d'information",
        "Résolu",
        "Fermé",
        "Rejeté"
    ];

    private static readonly string[] CategoriesOfficielles = ["Matériel", "Réseau", "Logiciel", "Autre"];
    private static readonly string[] PrioritesOfficielles = ["Critique", "Haute", "Moyenne", "Basse"];

    public SignalementService(FixItDbContext context, NotificationService notificationService)
    {
        _context = context;
        _notificationService = notificationService;
    }

    public async Task<List<Signalement>> GetSignalementsAsync(UtilisateurConnecte acteur, SignalementFiltre filtre)
    {
        var query = _context.Signalements
            .Include(s => s.Createur)
            .Include(s => s.Technicien)
            .Include(s => s.Commentaires)
            .AsQueryable();

        query = AppliquerFiltreRole(query, acteur, filtre.MesSignalementsSeulement);
        query = AppliquerFiltreRecherche(query, filtre.Search, filtre.Recherche);
        query = AppliquerFiltresChamps(query, filtre);
        query = AppliquerFiltreDate(query, filtre.Date);

        return await query
            .OrderByDescending(s => s.DateCreation)
            .ToListAsync();
    }

    public async Task<DashboardStatsDto> GetStatistiquesAsync(UtilisateurConnecte acteur)
    {
        var query = AppliquerFiltreRole(_context.Signalements.AsQueryable(), acteur, false);
        var liste = await query.ToListAsync();

        var stats = ConstruireCompteursStatuts(liste);
        stats.ParCategorie = CalculerRepartition(liste, CategoriesOfficielles, s => NormaliserCategorie(s.Categorie));
        stats.ParPriorite = CalculerRepartition(liste, PrioritesOfficielles, s => NormaliserPriorite(s.Priorite));
        stats.EvolutionRecente = CalculerEvolution7Jours(liste);

        return stats;
    }

    public async Task<ServiceResult<Signalement>> GetSignalementAsync(int id, UtilisateurConnecte acteur)
    {
        var signalement = await _context.Signalements
            .Include(s => s.Createur)
            .Include(s => s.Technicien)
            .Include(s => s.Commentaires.OrderBy(c => c.DateCreation))
                .ThenInclude(c => c.Auteur)
            .FirstOrDefaultAsync(s => s.Id == id);

        if (signalement == null)
        {
            return ServiceResult<Signalement>.Introuvable($"Le signalement #{id} est introuvable.");
        }

        string? erreurAcces = VerifierAccesLecture(signalement, acteur);
        if (erreurAcces != null)
        {
            return ServiceResult<Signalement>.Interdit(erreurAcces);
        }

        return ServiceResult<Signalement>.Ok(signalement);
    }

    public async Task<ServiceResult<Signalement>> CreerSignalementAsync(SignalementCreateDto dto, UtilisateurConnecte acteur)
    {
        if (acteur.Role == "Technician")
        {
            return ServiceResult<Signalement>.Interdit("Un technicien traite les signalements et ne peut pas en déclarer.");
        }

        var (createurId, nomCreateur) = await ResoudreCreateurAsync(acteur);

        var signalement = new Signalement
        {
            Titre = dto.Titre.Trim(),
            Categorie = NormaliserCategorie(dto.Categorie),
            Priorite = NormaliserPriorite(dto.Priorite),
            Description = dto.Description.Trim(),
            Statut = "En attente",
            DateCreation = DateTime.Now,
            CreateurId = createurId
        };

        _context.Signalements.Add(signalement);
        await _context.SaveChangesAsync();

        await _notificationService.NotifierCreationAsync(signalement, createurId, nomCreateur);
        await _context.SaveChangesAsync();

        return ServiceResult<Signalement>.Ok(signalement);
    }

    public async Task<ServiceResult<Signalement>> ModifierSignalementAsync(int id, SignalementUpdateDto dto, UtilisateurConnecte acteur)
    {
        var signalement = await _context.Signalements.FindAsync(id);
        if (signalement == null)
        {
            return ServiceResult<Signalement>.Introuvable($"Le signalement #{id} est introuvable.");
        }

        var verification = VerifierDroitsModification(signalement, acteur);
        if (!verification.EstSucces)
        {
            return verification;
        }

        signalement.Titre = dto.Titre.Trim();
        signalement.Categorie = NormaliserCategorie(dto.Categorie);
        signalement.Priorite = NormaliserPriorite(dto.Priorite);
        signalement.Description = dto.Description.Trim();
        signalement.DateMiseAJour = DateTime.Now;

        await _context.SaveChangesAsync();

        return await GetSignalementAsync(id, acteur);
    }

    public async Task<ServiceResult<Signalement>> ChangerStatutAsync(int id, SignalementStatutDto dto, UtilisateurConnecte acteur)
    {
        var signalement = await ChargerSignalementAvecActeursAsync(id);
        if (signalement == null)
        {
            return ServiceResult<Signalement>.Introuvable($"Le signalement #{id} est introuvable.");
        }

        string? statutNormalise = NormaliserStatut(dto.Statut);
        if (statutNormalise == null)
        {
            return ServiceResult<Signalement>.RequeteInvalide($"Le statut « {dto.Statut} » n'est pas valide.");
        }

        var resultatDroits = AppliquerReglesRoleStatut(signalement, statutNormalise, acteur);
        if (!resultatDroits.EstSucces)
        {
            return ServiceResult<Signalement>.Interdit(resultatDroits.MessageErreur!);
        }

        string statutFinal = resultatDroits.Valeur!;
        string ancienStatut = signalement.Statut;
        signalement.Statut = statutFinal;
        signalement.DateMiseAJour = DateTime.Now;

        AjouterCommentaireResolutionSiPresent(signalement, statutFinal, dto.CommentaireResolution, acteur.UserId);
        _notificationService.NotifierChangementStatut(signalement, ancienStatut, statutFinal, acteur.UserId, acteur.Nom);

        await _context.SaveChangesAsync();

        return await GetSignalementAsync(id, acteur);
    }

    public async Task<ServiceResult<Signalement>> AffecterTechnicienAsync(int id, SignalementAssignDto dto, UtilisateurConnecte acteur)
    {
        var signalement = await ChargerSignalementAvecActeursAsync(id);
        if (signalement == null)
        {
            return ServiceResult<Signalement>.Introuvable($"Le signalement #{id} est introuvable.");
        }

        if (acteur.Role == "Technician" && dto.TechnicienId != acteur.UserId)
        {
            return ServiceResult<Signalement>.Interdit("Un technicien ne peut attribuer un signalement qu'à lui-même.");
        }

        if (!string.IsNullOrWhiteSpace(dto.Priorite))
        {
            signalement.Priorite = NormaliserPriorite(dto.Priorite);
        }

        if (dto.TechnicienId.HasValue)
        {
            var resultatAffectation = await AppliquerAffectationAsync(signalement, dto.TechnicienId.Value, acteur.UserId);
            if (!resultatAffectation.EstSucces)
            {
                return resultatAffectation;
            }
        }
        else
        {
            signalement.TechnicienId = null;
            signalement.DateMiseAJour = DateTime.Now;
        }

        await _context.SaveChangesAsync();

        return await GetSignalementAsync(id, acteur);
    }

    public async Task<ServiceResult<Commentaire>> AjouterCommentaireAsync(int id, CommentaireCreateDto dto, UtilisateurConnecte acteur)
    {
        var signalement = await _context.Signalements.FindAsync(id);
        if (signalement == null)
        {
            return ServiceResult<Commentaire>.Introuvable($"Le signalement #{id} est introuvable.");
        }

        if (!acteur.UserId.HasValue)
        {
            return ServiceResult<Commentaire>.NonAuthentifie("Utilisateur non authentifié.");
        }

        if (acteur.Role == "User" && signalement.CreateurId != acteur.UserId.Value)
        {
            return ServiceResult<Commentaire>.Interdit("Vous ne pouvez commenter que vos propres signalements.");
        }

        var commentaire = new Commentaire
        {
            SignalementId = id,
            AuteurId = acteur.UserId.Value,
            Contenu = dto.Contenu.Trim(),
            DateCreation = DateTime.Now
        };

        if (acteur.Role == "User" && signalement.Statut == "En attente d'information")
        {
            signalement.Statut = "En cours";
        }

        signalement.DateMiseAJour = DateTime.Now;
        _context.Commentaires.Add(commentaire);
        _notificationService.NotifierCommentaire(signalement, acteur.UserId.Value, acteur.Role, acteur.Nom);

        await _context.SaveChangesAsync();

        var commentaireComplet = await _context.Commentaires
            .Include(c => c.Auteur)
            .FirstAsync(c => c.Id == commentaire.Id);

        return ServiceResult<Commentaire>.Ok(commentaireComplet);
    }

    public async Task<ServiceResult<string>> SupprimerSignalementAsync(int id, UtilisateurConnecte acteur)
    {
        var signalement = await _context.Signalements.FindAsync(id);
        if (signalement == null)
        {
            return ServiceResult<string>.Introuvable($"Le signalement #{id} est introuvable.");
        }

        var verification = VerifierDroitsSuppression(signalement, acteur);
        if (!verification.EstSucces)
        {
            return verification;
        }

        _context.Signalements.Remove(signalement);
        await _context.SaveChangesAsync();

        return ServiceResult<string>.Ok($"Le signalement #{id} a été supprimé avec succès.");
    }

    public static string? NormaliserStatut(string statut)
    {
        string valeur = statut.Trim();
        return StatutsValides.FirstOrDefault(s => s.Equals(valeur, StringComparison.OrdinalIgnoreCase));
    }

    public static string NormaliserCategorie(string categorie)
    {
        return categorie.Trim().ToLowerInvariant() switch
        {
            "materiel" or "matériel" => "Matériel",
            "reseau" or "réseau" => "Réseau",
            "logiciel" => "Logiciel",
            _ => "Autre"
        };
    }

    public static string NormaliserPriorite(string priorite)
    {
        return priorite.Trim().ToLowerInvariant() switch
        {
            "critique" => "Critique",
            "haute" => "Haute",
            "moyenne" => "Moyenne",
            _ => "Basse"
        };
    }

    private Task<Signalement?> ChargerSignalementAvecActeursAsync(int id)
    {
        return _context.Signalements
            .Include(s => s.Createur)
            .Include(s => s.Technicien)
            .FirstOrDefaultAsync(s => s.Id == id);
    }

    private async Task<(int? UserId, string Nom)> ResoudreCreateurAsync(UtilisateurConnecte acteur)
    {
        if (acteur.UserId.HasValue)
        {
            return (acteur.UserId, acteur.Nom);
        }

        var defaultUser = await _context.Utilisateurs.FirstOrDefaultAsync(u => u.Role == "User");
        return (defaultUser?.Id, defaultUser?.NomComplet ?? "Utilisateur");
    }

    private static IQueryable<Signalement> AppliquerFiltreRole(
        IQueryable<Signalement> query,
        UtilisateurConnecte acteur,
        bool mesSignalementsSeulement)
    {
        if (!acteur.UserId.HasValue)
        {
            return query;
        }

        if (acteur.Role == "User" || mesSignalementsSeulement)
        {
            return query.Where(s => s.CreateurId == acteur.UserId.Value);
        }

        if (acteur.Role == "Technician")
        {
            return query.Where(s => s.TechnicienId == acteur.UserId.Value);
        }

        return query;
    }

    private static IQueryable<Signalement> AppliquerFiltreRecherche(
        IQueryable<Signalement> query,
        string? search,
        string? recherche)
    {
        string? termeRecherche = !string.IsNullOrWhiteSpace(search) ? search : recherche;
        if (string.IsNullOrWhiteSpace(termeRecherche))
        {
            return query;
        }

        string terme = termeRecherche.Trim().ToLower();
        return query.Where(s =>
            s.Titre.ToLower().Contains(terme) ||
            s.Description.ToLower().Contains(terme));
    }

    private static IQueryable<Signalement> AppliquerFiltresChamps(
        IQueryable<Signalement> query,
        SignalementFiltre filtre)
    {
        if (!string.IsNullOrWhiteSpace(filtre.Categorie))
        {
            string cat = filtre.Categorie.Trim().ToLower();
            query = query.Where(s => s.Categorie.ToLower() == cat);
        }

        if (!string.IsNullOrWhiteSpace(filtre.Priorite))
        {
            string prio = filtre.Priorite.Trim().ToLower();
            query = query.Where(s => s.Priorite.ToLower() == prio);
        }

        if (!string.IsNullOrWhiteSpace(filtre.Statut))
        {
            string st = filtre.Statut.Trim().ToLower();
            query = query.Where(s => s.Statut.ToLower() == st);
        }

        return query;
    }

    private static IQueryable<Signalement> AppliquerFiltreDate(IQueryable<Signalement> query, string? date)
    {
        if (string.IsNullOrWhiteSpace(date) || !DateTime.TryParse(date, out DateTime dateFiltre))
        {
            return query;
        }

        var debutJour = dateFiltre.Date;
        var finJour = debutJour.AddDays(1);
        return query.Where(s => s.DateCreation >= debutJour && s.DateCreation < finJour);
    }

    private static DashboardStatsDto ConstruireCompteursStatuts(List<Signalement> liste)
    {
        return new DashboardStatsDto
        {
            Total = liste.Count,
            EnAttente = liste.Count(s => s.Statut.Equals("En attente", StringComparison.OrdinalIgnoreCase)),
            EnCours = liste.Count(s => s.Statut.Equals("En cours", StringComparison.OrdinalIgnoreCase)),
            EnAttenteInfo = liste.Count(s => s.Statut.Equals("En attente d'information", StringComparison.OrdinalIgnoreCase)),
            Resolus = liste.Count(s =>
                s.Statut.Equals("Résolu", StringComparison.OrdinalIgnoreCase) ||
                s.Statut.Equals("Resolu", StringComparison.OrdinalIgnoreCase)),
            Fermes = liste.Count(s => s.Statut.Equals("Fermé", StringComparison.OrdinalIgnoreCase)),
            Rejetes = liste.Count(s => s.Statut.Equals("Rejeté", StringComparison.OrdinalIgnoreCase)),
            NonAffectes = liste.Count(s => s.TechnicienId == null)
        };
    }

    private static List<RepartitionItemDto> CalculerRepartition(
        List<Signalement> liste,
        string[] labels,
        Func<Signalement, string> extracteur)
    {
        int total = liste.Count;
        var resultat = new List<RepartitionItemDto>();

        foreach (var label in labels)
        {
            int count = liste.Count(s => extracteur(s).Equals(label, StringComparison.OrdinalIgnoreCase));
            resultat.Add(new RepartitionItemDto
            {
                Label = label,
                Count = count,
                Percentage = CalculerPourcentage(count, total)
            });
        }

        return resultat;
    }

    private static List<RepartitionItemDto> CalculerEvolution7Jours(List<Signalement> liste)
    {
        int total = liste.Count;
        var evolution = new List<RepartitionItemDto>();

        for (int i = 6; i >= 0; i--)
        {
            var jour = DateTime.Now.Date.AddDays(-i);
            int count = liste.Count(s => s.DateCreation.Date == jour);
            evolution.Add(new RepartitionItemDto
            {
                Label = jour.ToString("dd/MM"),
                Count = count,
                Percentage = CalculerPourcentage(count, total)
            });
        }

        return evolution;
    }

    private static double CalculerPourcentage(int count, int total)
    {
        return total > 0 ? Math.Round((double)count * 100 / total, 1) : 0;
    }

    private static string? VerifierAccesLecture(Signalement signalement, UtilisateurConnecte acteur)
    {
        if (!acteur.UserId.HasValue)
        {
            return null;
        }

        if (acteur.Role == "User" && signalement.CreateurId.HasValue && signalement.CreateurId != acteur.UserId.Value)
        {
            return "Vous n'êtes pas autorisé à consulter le signalement d'un autre utilisateur.";
        }

        if (acteur.Role == "Technician" && signalement.TechnicienId != acteur.UserId.Value)
        {
            return "Vous n'êtes autorisé à consulter que les signalements qui vous sont attribués.";
        }

        return null;
    }

    private static ServiceResult<Signalement> VerifierDroitsModification(Signalement signalement, UtilisateurConnecte acteur)
    {
        if (acteur.Role != "User")
        {
            return ServiceResult<Signalement>.Ok(signalement);
        }

        if (signalement.CreateurId != acteur.UserId)
        {
            return ServiceResult<Signalement>.Interdit("Vous ne pouvez modifier que vos propres signalements.");
        }

        if (signalement.Statut != "En attente" && signalement.Statut != "En attente d'information")
        {
            return ServiceResult<Signalement>.RequeteInvalide("Ce signalement est déjà en cours de traitement ou clôturé et ne peut plus être modifié.");
        }

        return ServiceResult<Signalement>.Ok(signalement);
    }

    private static ServiceResult<string> AppliquerReglesRoleStatut(
        Signalement signalement,
        string statutNormalise,
        UtilisateurConnecte acteur)
    {
        if (acteur.Role == "User")
        {
            if (signalement.CreateurId != acteur.UserId)
            {
                return ServiceResult<string>.Interdit("Vous ne pouvez ajouter une note que sur vos propres signalements.");
            }

            return ServiceResult<string>.Ok(signalement.Statut);
        }

        if (acteur.Role == "Technician")
        {
            if (signalement.TechnicienId == null && acteur.UserId.HasValue)
            {
                signalement.TechnicienId = acteur.UserId.Value;
            }
            else if (signalement.TechnicienId != acteur.UserId)
            {
                return ServiceResult<string>.Interdit("Ce signalement est attribué à un autre technicien.");
            }
        }

        return ServiceResult<string>.Ok(statutNormalise);
    }

    private void AjouterCommentaireResolutionSiPresent(
        Signalement signalement,
        string statutFinal,
        string? commentaireResolution,
        int? acteurId)
    {
        if (string.IsNullOrWhiteSpace(commentaireResolution))
        {
            return;
        }

        string note = commentaireResolution.Trim();
        signalement.CommentaireResolution = note;

        if (acteurId.HasValue)
        {
            _context.Commentaires.Add(new Commentaire
            {
                SignalementId = signalement.Id,
                AuteurId = acteurId.Value,
                Contenu = $"[Statut → {statutFinal}] {note}",
                DateCreation = DateTime.Now
            });
        }
    }

    private async Task<ServiceResult<Signalement>> AppliquerAffectationAsync(
        Signalement signalement,
        int technicienId,
        int? acteurId)
    {
        var technicien = await _context.Utilisateurs
            .FirstOrDefaultAsync(u => u.Id == technicienId && (u.Role == "Technician" || u.Role == "Admin"));

        if (technicien == null)
        {
            return ServiceResult<Signalement>.RequeteInvalide("Le technicien sélectionné est introuvable.");
        }

        signalement.TechnicienId = technicien.Id;
        signalement.DateMiseAJour = DateTime.Now;

        if (signalement.Statut == "En attente")
        {
            signalement.Statut = "En cours";
        }

        _notificationService.NotifierAffectation(signalement, technicien, acteurId);

        return ServiceResult<Signalement>.Ok(signalement);
    }

    private static ServiceResult<string> VerifierDroitsSuppression(Signalement signalement, UtilisateurConnecte acteur)
    {
        if (acteur.Role == "Technician")
        {
            return ServiceResult<string>.Interdit("Les techniciens ne sont pas autorisés à supprimer des signalements.");
        }

        if (acteur.Role != "User")
        {
            return ServiceResult<string>.Ok(string.Empty);
        }

        if (signalement.CreateurId != acteur.UserId)
        {
            return ServiceResult<string>.Interdit("Vous ne pouvez annuler que vos propres signalements.");
        }

        if (signalement.Statut != "En attente")
        {
            return ServiceResult<string>.RequeteInvalide("Impossible d'annuler un signalement déjà pris en charge.");
        }

        return ServiceResult<string>.Ok(string.Empty);
    }
}
