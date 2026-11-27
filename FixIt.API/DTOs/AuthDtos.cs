using System.ComponentModel.DataAnnotations;

namespace FixIt.API.DTOs;

public class RegisterDto
{
    [Required(ErrorMessage = "Le nom complet est obligatoire.")]
    [MinLength(2, ErrorMessage = "Le nom doit contenir au moins 2 caractères.")]
    public string NomComplet { get; set; } = string.Empty;

    [Required(ErrorMessage = "L'adresse email est obligatoire.")]
    [EmailAddress(ErrorMessage = "Le format de l'adresse email est invalide.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Le mot de passe est obligatoire.")]
    [MinLength(6, ErrorMessage = "Le mot de passe doit contenir au moins 6 caractères.")]
    public string MotDePasse { get; set; } = string.Empty;

    public string? Specialite { get; set; }
}

public class LoginDto
{
    [Required(ErrorMessage = "L'adresse email est obligatoire.")]
    [EmailAddress(ErrorMessage = "Le format de l'adresse email est invalide.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Le mot de passe est obligatoire.")]
    public string MotDePasse { get; set; } = string.Empty;
}

public class UtilisateurResponseDto
{
    public int Id { get; set; }
    public string NomComplet { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public string? Specialite { get; set; }
    public DateTime DateInscription { get; set; }
    public bool Actif { get; set; }
}

public class AuthResponseDto
{
    public string Token { get; set; } = string.Empty;
    public DateTime Expiration { get; set; }
    public UtilisateurResponseDto Utilisateur { get; set; } = new();
}


// DTOs utilisés par UtilisateursController pour l'administration des comptes
public class CreerUtilisateurAdminDto
{
    [Required(ErrorMessage = "Le nom complet est obligatoire.")]
    [MinLength(2, ErrorMessage = "Le nom doit contenir au moins 2 caractères.")]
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
    public bool Actif { get; set; } = true;
}
