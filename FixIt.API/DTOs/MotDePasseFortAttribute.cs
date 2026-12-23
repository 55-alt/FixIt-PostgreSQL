using System.ComponentModel.DataAnnotations;

namespace FixIt.API.DTOs;

/// <summary>
/// Politique de mot de passe (action A1, tâche I8) : 8 caractères minimum,
/// au moins une lettre et un chiffre, et pas un mot de passe très courant.
/// </summary>
[AttributeUsage(AttributeTargets.Property)]
public sealed class MotDePasseFortAttribute : ValidationAttribute
{
    private static readonly HashSet<string> MotsDePasseCourants = new(StringComparer.OrdinalIgnoreCase)
    {
        "password", "password1", "motdepasse", "azerty123", "qwerty123",
        "12345678", "123456789", "1234567890", "admin123", "welcome1"
    };

    public static bool EstValide(string? motDePasse, out string? erreur)
    {
        erreur = null;
        if (string.IsNullOrEmpty(motDePasse)) return true; // [Required] s'en charge

        if (motDePasse.Length < 8)
            erreur = "Le mot de passe doit contenir au moins 8 caractères.";
        else if (!motDePasse.Any(char.IsLetter) || !motDePasse.Any(char.IsDigit))
            erreur = "Le mot de passe doit contenir au moins une lettre et un chiffre.";
        else if (MotsDePasseCourants.Contains(motDePasse))
            erreur = "Ce mot de passe est trop courant.";

        return erreur is null;
    }

    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        => EstValide(value as string, out var erreur)
            ? ValidationResult.Success
            : new ValidationResult(erreur);
}