namespace FixIt.API.Models;

public class Signalement
{
    public int Id { get; set; }

    public string Titre { get; set; } = string.Empty;

    public string Categorie { get; set; } = string.Empty;

    public string Priorite { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    // Statuts : "En attente", "En cours", "En attente d'information", "Résolu", "Fermé", "Rejeté"
    public string Statut { get; set; } = "En attente";

    public DateTime DateCreation { get; set; } = DateTime.Now;

    public DateTime? DateMiseAJour { get; set; }

    public string? CommentaireResolution { get; set; }

    // Relation avec l'utilisateur qui a créé le signalement
    public int? CreateurId { get; set; }
    public Utilisateur? Createur { get; set; }

    // Relation avec le technicien affecté au signalement
    public int? TechnicienId { get; set; }
    public Utilisateur? Technicien { get; set; }

    // Liste des commentaires de suivi sur ce signalement
    public List<Commentaire> Commentaires { get; set; } = new();
}
