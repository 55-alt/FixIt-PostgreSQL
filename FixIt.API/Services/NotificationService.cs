using Microsoft.EntityFrameworkCore;
using FixIt.API.Data;
using FixIt.API.Models;

namespace FixIt.API.Services;

public class NotificationService
{
    private readonly FixItDbContext _context;

    public NotificationService(FixItDbContext context)
    {
        _context = context;
    }

    public async Task NotifierCreationAsync(Signalement signalement, int? createurId, string nomCreateur)
    {
        if (createurId.HasValue)
        {
            Ajouter(
                createurId.Value,
                signalement.Id,
                $"Votre signalement « {signalement.Titre} » (#{signalement.Id}) a bien été créé.",
                "Creation");
        }

        var admins = await _context.Utilisateurs
            .Where(u => u.Role == "Admin")
            .ToListAsync();

        foreach (var admin in admins.Where(a => a.Id != createurId))
        {
            Ajouter(
                admin.Id,
                signalement.Id,
                $"Nouveau signalement #{signalement.Id} (« {signalement.Titre} ») déclaré par {nomCreateur}.",
                "Creation");
        }
    }

    public void NotifierChangementStatut(
        Signalement signalement,
        string ancienStatut,
        string nouveauStatut,
        int? acteurId,
        string nomActeur)
    {
        if (!signalement.CreateurId.HasValue || signalement.CreateurId == acteurId)
        {
            return;
        }

        string typeNotif = (nouveauStatut == "Résolu" || nouveauStatut == "Fermé")
            ? "Resolution"
            : "Statut";

        Ajouter(
            signalement.CreateurId.Value,
            signalement.Id,
            $"Le statut de votre signalement « {signalement.Titre} » est passé de « {ancienStatut} » à « {nouveauStatut} » (par {nomActeur}).",
            typeNotif);
    }

    public void NotifierAffectation(Signalement signalement, Utilisateur technicien, int? acteurId)
    {
        if (technicien.Id != acteurId)
        {
            Ajouter(
                technicien.Id,
                signalement.Id,
                $"Le signalement #{signalement.Id} (« {signalement.Titre} ») vous a été affecté par l'administrateur.",
                "Affectation");
        }

        if (signalement.CreateurId.HasValue && signalement.CreateurId != acteurId)
        {
            Ajouter(
                signalement.CreateurId.Value,
                signalement.Id,
                $"Votre signalement « {signalement.Titre} » a été pris en charge par le technicien {technicien.NomComplet}.",
                "Affectation");
        }
    }

    public void NotifierCommentaire(Signalement signalement, int auteurId, string roleAuteur, string nomAuteur)
    {
        if (roleAuteur == "User" && signalement.TechnicienId.HasValue)
        {
            Ajouter(
                signalement.TechnicienId.Value,
                signalement.Id,
                $"{nomAuteur} a répondu sur le signalement #{signalement.Id} (« {signalement.Titre} »).",
                "Commentaire");
        }
        else if (roleAuteur != "User" && signalement.CreateurId.HasValue && signalement.CreateurId.Value != auteurId)
        {
            Ajouter(
                signalement.CreateurId.Value,
                signalement.Id,
                $"Nouveau commentaire de {nomAuteur} sur votre signalement « {signalement.Titre} ».",
                "Commentaire");
        }
    }

    private void Ajouter(int utilisateurId, int signalementId, string message, string type)
    {
        _context.Notifications.Add(new Notification
        {
            UtilisateurId = utilisateurId,
            SignalementId = signalementId,
            Message = message,
            Type = type,
            DateCreation = DateTime.Now
        });
    }
}
