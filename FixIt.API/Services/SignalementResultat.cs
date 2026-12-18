namespace FixIt.API.Services;

public enum TypeErreurService
{
    Aucune,
    Introuvable,
    Interdit,
    RequeteInvalide,
    NonAuthentifie
}

public sealed record UtilisateurConnecte(int? UserId, string Role, string Nom);

public sealed record SignalementFiltre(
    string? Search,
    string? Recherche,
    string? Categorie,
    string? Priorite,
    string? Statut,
    string? Date,
    bool MesSignalementsSeulement);

public sealed class ServiceResult<T>
{
    public T? Valeur { get; }
    public TypeErreurService Erreur { get; }
    public string? MessageErreur { get; }
    public bool EstSucces => Erreur == TypeErreurService.Aucune;

    private ServiceResult(T? valeur, TypeErreurService erreur, string? messageErreur)
    {
        Valeur = valeur;
        Erreur = erreur;
        MessageErreur = messageErreur;
    }

    public static ServiceResult<T> Ok(T valeur) => new(valeur, TypeErreurService.Aucune, null);
    public static ServiceResult<T> Introuvable(string message) => new(default, TypeErreurService.Introuvable, message);
    public static ServiceResult<T> Interdit(string message) => new(default, TypeErreurService.Interdit, message);
    public static ServiceResult<T> RequeteInvalide(string message) => new(default, TypeErreurService.RequeteInvalide, message);
    public static ServiceResult<T> NonAuthentifie(string message) => new(default, TypeErreurService.NonAuthentifie, message);
}
