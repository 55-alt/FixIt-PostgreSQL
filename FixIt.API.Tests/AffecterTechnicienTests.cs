using FixIt.API.DTOs;
using Microsoft.AspNetCore.Mvc;
using static FixIt.API.Tests.JeuDeDonnees;

namespace FixIt.API.Tests;

/// <summary>
/// Tests de non-régression de SignalementsController.AffecterTechnicien (CCN 13 à l'état zéro).
/// Ils figent le comportement actuel avant le refactoring de la complexité (action I5).
/// </summary>
public class AffecterTechnicienTests
{
    [Fact]
    public async Task ParUnTechnicienPourUnAutre_Retourne403SansAffecter()
    {
        using var contexte = CreerContexte();
        AjouterUtilisateurs(contexte);
        AjouterSignalement(contexte);
        var controleur = CreerControleur(contexte, IdTechnicien, "Technician");

        var resultat = await controleur.AffecterTechnicien(IdSignalement, new SignalementAssignDto { TechnicienId = IdAutreTechnicien });

        Assert.Equal(403, Assert.IsType<ObjectResult>(resultat.Result).StatusCode);
        Assert.Null((await contexte.Signalements.FindAsync(IdSignalement))!.TechnicienId);
    }

    [Fact]
    public async Task ParLAdminSurTicketEnAttente_AffecteLeTechnicienPasseEnCoursEtNotifie()
    {
        using var contexte = CreerContexte();
        AjouterUtilisateurs(contexte);
        AjouterSignalement(contexte, statut: "En attente");
        var controleur = CreerControleur(contexte, IdAdmin, "Admin");

        var resultat = await controleur.AffecterTechnicien(IdSignalement, new SignalementAssignDto { TechnicienId = IdTechnicien });

        Assert.NotNull(resultat.Value);
        var signalement = (await contexte.Signalements.FindAsync(IdSignalement))!;
        Assert.Equal(IdTechnicien, signalement.TechnicienId);
        Assert.Equal("En cours", signalement.Statut);

        // Une notification pour le technicien affecté, une pour le demandeur.
        Assert.Equal(2, contexte.Notifications.Count());
        Assert.Contains(contexte.Notifications, n => n.UtilisateurId == IdTechnicien && n.Type == "Affectation");
        Assert.Contains(contexte.Notifications, n => n.UtilisateurId == IdDemandeur && n.Type == "Affectation");
    }

    [Theory]
    [InlineData(99)]             // identifiant inconnu
    [InlineData(IdDemandeur)]    // utilisateur existant mais qui n'est ni technicien ni admin
    public async Task TechnicienInvalide_RetourneBadRequestSansModifierLAffectation(int idTechnicienDemande)
    {
        using var contexte = CreerContexte();
        AjouterUtilisateurs(contexte);
        AjouterSignalement(contexte, statut: "En attente", technicienId: IdAutreTechnicien);
        var controleur = CreerControleur(contexte, IdAdmin, "Admin");

        var resultat = await controleur.AffecterTechnicien(IdSignalement, new SignalementAssignDto { TechnicienId = idTechnicienDemande });

        Assert.IsType<BadRequestObjectResult>(resultat.Result);
        Assert.Equal(IdAutreTechnicien, (await contexte.Signalements.FindAsync(IdSignalement))!.TechnicienId);
    }

    [Fact]
    public async Task SansTechnicienDansLaRequete_DesaffecteLeSignalement()
    {
        using var contexte = CreerContexte();
        AjouterUtilisateurs(contexte);
        AjouterSignalement(contexte, statut: "En cours", technicienId: IdTechnicien);
        var controleur = CreerControleur(contexte, IdAdmin, "Admin");

        var resultat = await controleur.AffecterTechnicien(IdSignalement, new SignalementAssignDto { TechnicienId = null });

        Assert.NotNull(resultat.Value);
        Assert.Null((await contexte.Signalements.FindAsync(IdSignalement))!.TechnicienId);
    }
}
