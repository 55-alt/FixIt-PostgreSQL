using FixIt.API.DTOs;
using Microsoft.AspNetCore.Mvc;
using static FixIt.API.Tests.JeuDeDonnees;

namespace FixIt.API.Tests;

/// <summary>
/// Tests de non-régression de SignalementsController.ChangerStatut (CCN 16 à l'état zéro).
/// Ils figent le comportement actuel avant le refactoring de la complexité (action I5).
/// </summary>
public class ChangerStatutTests
{
    [Theory]
    [InlineData("Inexistant")]
    [InlineData("   ")]
    [InlineData("Clos")]
    public async Task StatutInvalide_RetourneBadRequestSansModifierLeSignalement(string statutDemande)
    {
        using var contexte = CreerContexte();
        AjouterUtilisateurs(contexte);
        AjouterSignalement(contexte, statut: "En attente", technicienId: IdTechnicien);
        var controleur = CreerControleur(contexte, IdAdmin, "Admin");

        var resultat = await controleur.ChangerStatut(IdSignalement, new SignalementStatutDto { Statut = statutDemande });

        Assert.IsType<BadRequestObjectResult>(resultat.Result);
        Assert.Equal("En attente", (await contexte.Signalements.FindAsync(IdSignalement))!.Statut);
        Assert.Empty(contexte.Notifications);
    }

    [Fact]
    public async Task SignalementInexistant_RetourneNotFound()
    {
        using var contexte = CreerContexte();
        AjouterUtilisateurs(contexte);
        var controleur = CreerControleur(contexte, IdAdmin, "Admin");

        var resultat = await controleur.ChangerStatut(999, new SignalementStatutDto { Statut = "En cours" });

        Assert.IsType<NotFoundObjectResult>(resultat.Result);
    }

    [Fact]
    public async Task ParLeDemandeur_ConserveLeStatutEtEnregistreLaNote()
    {
        using var contexte = CreerContexte();
        AjouterUtilisateurs(contexte);
        AjouterSignalement(contexte, statut: "En cours", technicienId: IdTechnicien);
        var controleur = CreerControleur(contexte, IdDemandeur, "User");

        var resultat = await controleur.ChangerStatut(IdSignalement, new SignalementStatutDto
        {
            Statut = "Fermé",
            CommentaireResolution = "  Merci, c'est réglé  "
        });

        Assert.NotNull(resultat.Value);
        var signalement = (await contexte.Signalements.FindAsync(IdSignalement))!;
        Assert.Equal("En cours", signalement.Statut);
        Assert.Equal("Merci, c'est réglé", signalement.CommentaireResolution);
        Assert.Empty(contexte.Notifications);
    }

    [Fact]
    public async Task ParUnDemandeurEtrangerAuSignalement_Retourne403()
    {
        using var contexte = CreerContexte();
        AjouterUtilisateurs(contexte);
        AjouterSignalement(contexte, createurId: 99);
        var controleur = CreerControleur(contexte, IdDemandeur, "User");

        var resultat = await controleur.ChangerStatut(IdSignalement, new SignalementStatutDto { Statut = "Fermé" });

        Assert.Equal(403, Assert.IsType<ObjectResult>(resultat.Result).StatusCode);
    }

    [Fact]
    public async Task TechnicienSurTicketNonAffecte_SeLeVoitAffecterEtNotifieLeDemandeur()
    {
        using var contexte = CreerContexte();
        AjouterUtilisateurs(contexte);
        AjouterSignalement(contexte, statut: "En attente", technicienId: null);
        var controleur = CreerControleur(contexte, IdTechnicien, "Technician", "Technicien Un");

        // La casse du statut demandé est normalisée vers la valeur officielle.
        var resultat = await controleur.ChangerStatut(IdSignalement, new SignalementStatutDto { Statut = "en cours" });

        Assert.NotNull(resultat.Value);
        var signalement = (await contexte.Signalements.FindAsync(IdSignalement))!;
        Assert.Equal("En cours", signalement.Statut);
        Assert.Equal(IdTechnicien, signalement.TechnicienId);

        var notification = Assert.Single(contexte.Notifications);
        Assert.Equal(IdDemandeur, notification.UtilisateurId);
        Assert.Equal("Statut", notification.Type);
        Assert.Contains("En attente", notification.Message);
        Assert.Contains("En cours", notification.Message);
    }

    [Fact]
    public async Task TechnicienSurTicketDUnAutreTechnicien_Retourne403SansModifierLeStatut()
    {
        using var contexte = CreerContexte();
        AjouterUtilisateurs(contexte);
        AjouterSignalement(contexte, statut: "En cours", technicienId: IdTechnicien);
        var controleur = CreerControleur(contexte, IdAutreTechnicien, "Technician");

        var resultat = await controleur.ChangerStatut(IdSignalement, new SignalementStatutDto { Statut = "Résolu" });

        Assert.Equal(403, Assert.IsType<ObjectResult>(resultat.Result).StatusCode);
        Assert.Equal("En cours", (await contexte.Signalements.FindAsync(IdSignalement))!.Statut);
    }

    [Theory]
    [InlineData("Résolu", "Resolution")]
    [InlineData("Fermé", "Resolution")]
    [InlineData("En cours", "Statut")]
    [InlineData("Rejeté", "Statut")]
    public async Task ParUnAdmin_CreeUneNotificationDuBonTypePourLeDemandeur(string nouveauStatut, string typeAttendu)
    {
        using var contexte = CreerContexte();
        AjouterUtilisateurs(contexte);
        AjouterSignalement(contexte, statut: "En attente", technicienId: IdTechnicien);
        var controleur = CreerControleur(contexte, IdAdmin, "Admin", "Admin Test");

        var resultat = await controleur.ChangerStatut(IdSignalement, new SignalementStatutDto { Statut = nouveauStatut });

        Assert.NotNull(resultat.Value);
        Assert.Equal(nouveauStatut, (await contexte.Signalements.FindAsync(IdSignalement))!.Statut);
        var notification = Assert.Single(contexte.Notifications);
        Assert.Equal(IdDemandeur, notification.UtilisateurId);
        Assert.Equal(typeAttendu, notification.Type);
    }
}
