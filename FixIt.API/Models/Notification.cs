namespace FixIt.API.Models;

public class Notification
{
    public int Id { get; set; }

    public string Message { get; set; } = string.Empty;

    // Type : "Creation", "Affectation", "Statut", "Resolution", "Commentaire"
    public string Type { get; set; } = "Info";

    public bool EstLue { get; set; } = false;

    public DateTime DateCreation { get; set; } = DateTime.Now;

    // Destinataire de la notification
    public int UtilisateurId { get; set; }
    public Utilisateur? Utilisateur { get; set; }

    // Signalement concerné (pour pouvoir cliquer sur la notification et ouvrir le détail)
    public int? SignalementId { get; set; }
}
