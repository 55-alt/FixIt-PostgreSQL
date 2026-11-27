using System.ComponentModel.DataAnnotations;

namespace FixIt.API.DTOs;

// DTO pour la création d'un signalement (POST /api/Signalements)
public class SignalementCreateDto
{
    [Required(ErrorMessage = "Le titre est obligatoire.")]
    [MinLength(3, ErrorMessage = "Le titre doit contenir au moins 3 caractères.")]
    public string Titre { get; set; } = string.Empty;

    [Required(ErrorMessage = "La catégorie est obligatoire.")]
    public string Categorie { get; set; } = string.Empty;

    [Required(ErrorMessage = "La priorité est obligatoire.")]
    public string Priorite { get; set; } = string.Empty;

    [Required(ErrorMessage = "La description est obligatoire.")]
    [MinLength(5, ErrorMessage = "La description doit contenir au moins 5 caractères.")]
    public string Description { get; set; } = string.Empty;
}

// DTO pour la modification d'un signalement (PUT /api/Signalements/{id})
public class SignalementUpdateDto
{
    [Required(ErrorMessage = "Le titre est obligatoire.")]
    public string Titre { get; set; } = string.Empty;

    [Required(ErrorMessage = "La catégorie est obligatoire.")]
    public string Categorie { get; set; } = string.Empty;

    [Required(ErrorMessage = "La priorité est obligatoire.")]
    public string Priorite { get; set; } = string.Empty;

    [Required(ErrorMessage = "La description est obligatoire.")]
    public string Description { get; set; } = string.Empty;
}

// DTO pour changer le statut et/ou ajouter un commentaire de résolution (PUT /api/Signalements/{id}/statut)
public class SignalementStatutDto
{
    [Required(ErrorMessage = "Le nouveau statut est obligatoire.")]
    public string Statut { get; set; } = string.Empty;

    public string? CommentaireResolution { get; set; }
}

// DTO pour affecter un technicien et/ou modifier la priorité (PUT /api/Signalements/{id}/assign)
public class SignalementAssignDto
{
    public int? TechnicienId { get; set; }

    public string? Priorite { get; set; }
}

// DTO pour ajouter un commentaire de suivi (POST /api/Signalements/{id}/commentaires)
public class CommentaireCreateDto
{
    [Required(ErrorMessage = "Le contenu du commentaire est obligatoire.")]
    [MinLength(2, ErrorMessage = "Le commentaire est trop court.")]
    public string Contenu { get; set; } = string.Empty;
}

// DTO pour modifier le rôle, la spécialité ou l'état actif d'un utilisateur (PUT /api/Users/{id}/role)
public class UserRoleUpdateDto
{
    [Required(ErrorMessage = "Le rôle est obligatoire.")]
    public string Role { get; set; } = "User";

    public string? Specialite { get; set; }

    public bool Actif { get; set; } = true;
}

// DTO pour les statistiques réelles du Dashboard (GET /api/Signalements/stats)
public class DashboardStatsDto
{
    public int Total { get; set; }
    public int EnAttente { get; set; }
    public int EnCours { get; set; }
    public int EnAttenteInfo { get; set; }
    public int Resolus { get; set; }
    public int Fermes { get; set; }
    public int Rejetes { get; set; }
    public int NonAffectes { get; set; }
    public List<RepartitionItemDto> ParCategorie { get; set; } = new();
    public List<RepartitionItemDto> ParPriorite { get; set; } = new();
    public List<RepartitionItemDto> EvolutionRecente { get; set; } = new();
}

public class RepartitionItemDto
{
    public string Label { get; set; } = string.Empty;
    public int Count { get; set; }
    public double Percentage { get; set; }
}

public class CreerUtilisateurAdminDto
{
    [Required(ErrorMessage = "Le nom complet est obligatoire.")]
    public string NomComplet { get; set; } = string.Empty;

    [Required(ErrorMessage = "L'adresse email est obligatoire.")]
    [EmailAddress(ErrorMessage = "Le format de l'adresse email est invalide.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Le mot de passe est obligatoire.")]
    [MinLength(6, ErrorMessage = "Le mot de passe doit contenir au moins 6 caractères.")]
    public string MotDePasse { get; set; } = string.Empty;

    [Required(ErrorMessage = "Le rôle est obligatoire.")]
    public string Role { get; set; } = "Technician";

    public string? Specialite { get; set; }
}

public class ModifierRoleUtilisateurDto
{
    [Required(ErrorMessage = "Le rôle est obligatoire.")]
    public string Role { get; set; } = "User";

    public string? Specialite { get; set; }
}

public class ModifierStatutUtilisateurDto
{
    public bool Actif { get; set; }
}
