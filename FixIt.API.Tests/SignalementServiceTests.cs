using FixIt.API.Models;
using FixIt.API.Services;
using static FixIt.API.Tests.JeuDeDonnees;

namespace FixIt.API.Tests;

/// <summary>
/// Tests unitaires de Nour (I14) sur les services métier extraits lors du refactoring :
/// SignalementService, NotificationService et ServiceResult.
/// </summary>
public class SignalementServiceTests
{
    [Theory]
    [InlineData("materiel", "Matériel")]
    [InlineData("  Réseau ", "Réseau")]
    [InlineData("LOGICIEL", "Logiciel")]
    [InlineData("Climatisation", "Autre")]
    public void NormaliserCategorie_RetourneLaCategorieOfficielle(string entree, string attendu)
    {
        string resultat = SignalementService.NormaliserCategorie(entree);

        Assert.Equal(attendu, resultat);
    }

    [Theory]
    [InlineData("critique", "Critique")]
    [InlineData(" Haute ", "Haute")]
    [InlineData("MOYENNE", "Moyenne")]
    [InlineData("Inconnue", "Basse")]
    public void NormaliserPriorite_RetourneLaPrioriteOfficielle(string entree, string attendu)
    {
        string resultat = SignalementService.NormaliserPriorite(entree);

        Assert.Equal(attendu, resultat);
    }

    [Theory]
    [InlineData("en cours", "En cours")]
    [InlineData("  Résolu ", "Résolu")]
    [InlineData("StatutInexistant", null)]
    public void NormaliserStatut_ValideEtNormaliseLeStatut(string entree, string? attendu)
    {
        string? resultat = SignalementService.NormaliserStatut(entree);

        Assert.Equal(attendu, resultat);
    }

    [Fact]
    public void NotifierChangementStatut_CreeNotificationResolutionPourLeDemandeur()
    {
        using var contexte = CreerContexte();
        var notificationService = new NotificationService(contexte);
        var signalement = new Signalement
        {
            Id = IdSignalement,
            Titre = "Écran cassé",
            CreateurId = IdDemandeur
        };

        notificationService.NotifierChangementStatut(
            signalement,
            ancienStatut: "En cours",
            nouveauStatut: "Résolu",
            acteurId: IdTechnicien,
            nomActeur: "Technicien Un");
        contexte.SaveChanges();

        var notif = Assert.Single(contexte.Notifications);
        Assert.Equal(IdDemandeur, notif.UtilisateurId);
        Assert.Equal("Resolution", notif.Type);
        Assert.Contains("Résolu", notif.Message);
    }

    [Fact]
    public void ServiceResult_Introuvable_IndiqueEchecAvecMessage()
    {
        var resultat = ServiceResult<string>.Introuvable("Signalement introuvable.");

        Assert.False(resultat.EstSucces);
        Assert.Equal(TypeErreurService.Introuvable, resultat.Erreur);
        Assert.Equal("Signalement introuvable.", resultat.MessageErreur);
    }
}
