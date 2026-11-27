using System.Text.Json.Serialization;

namespace FixIt.API.Models;

public class Utilisateur
{
    public int Id { get; set; }

    public string NomComplet { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    // Le hash du mot de passe ne doit jamais être renvoyé dans le JSON vers Angular
    [JsonIgnore]
    public string MotDePasseHash { get; set; } = string.Empty;

    // Rôles possibles : "User", "Technician", "Admin"
    public string Role { get; set; } = "User";

    // Spécialité optionnelle pour les techniciens (ex: "Réseau & Infrastructure", "Matériel & Postes")
    public string? Specialite { get; set; }

    public DateTime DateInscription { get; set; } = DateTime.Now;

    public bool Actif { get; set; } = true;
}
