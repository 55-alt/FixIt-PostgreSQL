using System.Text.Json.Serialization;

namespace FixIt.API.Models;

public class Commentaire
{
    public int Id { get; set; }

    public string Contenu { get; set; } = string.Empty;

    public DateTime DateCreation { get; set; } = DateTime.Now;

    public int SignalementId { get; set; }

    [JsonIgnore]
    public Signalement? Signalement { get; set; }

    public int AuteurId { get; set; }
    public Utilisateur? Auteur { get; set; }
}
