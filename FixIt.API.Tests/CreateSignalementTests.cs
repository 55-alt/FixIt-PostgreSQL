using FixIt.API.DTOs;
using FixIt.API.Models;
using Microsoft.AspNetCore.Mvc;
using static FixIt.API.Tests.JeuDeDonnees;

namespace FixIt.API.Tests;

/// <summary>Tests de SignalementsController.CreateSignalement.</summary>
public class CreateSignalementTests
{
    [Fact]
    public async Task Technicien_NePeutPasDeclarer_Retourne403()
    {
        using var ctx = CreerContexte();
        AjouterUtilisateurs(ctx);
        var c = CreerControleur(ctx, IdTechnicien, "Technician");

        var resultat = await c.CreateSignalement(DtoCreation());

        Assert.Equal(403, Assert.IsType<ObjectResult>(resultat.Result).StatusCode);
        Assert.Empty(ctx.Signalements);
    }

    [Fact]
    public async Task Demandeur_CreeLeSignalement_NormaliseEtNotifieCreateurEtAdmins()
    {
        using var ctx = CreerContexte();
        AjouterUtilisateurs(ctx);
        var c = CreerControleur(ctx, IdDemandeur, "User", "Demandeur Test");

        var resultat = await c.CreateSignalement(DtoCreation(
            titre: "  Écran cassé  ", categorie: "materiel", priorite: "haute"));

        var cree = Assert.IsType<Signalement>(Assert.IsType<CreatedAtActionResult>(resultat.Result).Value);
        Assert.Equal("Écran cassé", cree.Titre);
        Assert.Equal("Matériel", cree.Categorie);
        Assert.Equal("Haute", cree.Priorite);
        Assert.Equal("En attente", cree.Statut);
        Assert.Equal(IdDemandeur, cree.CreateurId);

        // Une notif pour le créateur + une pour l'admin (4 est Admin, != demandeur)
        Assert.Equal(2, ctx.Notifications.Count());
        Assert.Contains(ctx.Notifications, n => n.UtilisateurId == IdDemandeur && n.Type == "Creation");
        Assert.Contains(ctx.Notifications, n => n.UtilisateurId == IdAdmin && n.Type == "Creation");
    }

    [Fact]
    public async Task SansToken_RattacheAuPremierDemandeurEtNotifie()
    {
        using var ctx = CreerContexte();
        AjouterUtilisateurs(ctx);
        var c = CreerControleur(ctx, userId: null, role: "User");

        var resultat = await c.CreateSignalement(DtoCreation());

        var cree = Assert.IsType<Signalement>(Assert.IsType<CreatedAtActionResult>(resultat.Result).Value);
        Assert.Equal(IdDemandeur, cree.CreateurId); // premier User trouvé
    }

    [Fact]
    public async Task SansTokenNiUtilisateurDeDemo_CreeSansCreateur()
    {
        using var ctx = CreerContexte(); // aucun utilisateur en base
        var c = CreerControleur(ctx, userId: null, role: "User");

        var resultat = await c.CreateSignalement(DtoCreation());

        var cree = Assert.IsType<Signalement>(Assert.IsType<CreatedAtActionResult>(resultat.Result).Value);
        Assert.Null(cree.CreateurId);
    }

    [Theory]
    [InlineData("reseau", "Réseau")]
    [InlineData("RÉSEAU", "Réseau")]
    [InlineData("logiciel", "Logiciel")]
    [InlineData("inconnue", "Autre")]
    public async Task NormalisationCategorie(string entree, string attendu)
    {
        using var ctx = CreerContexte();
        AjouterUtilisateurs(ctx);
        var c = CreerControleur(ctx, IdDemandeur, "User");

        var resultat = await c.CreateSignalement(DtoCreation(categorie: entree));

        var cree = Assert.IsType<Signalement>(Assert.IsType<CreatedAtActionResult>(resultat.Result).Value);
        Assert.Equal(attendu, cree.Categorie);
    }

    [Theory]
    [InlineData("CRITIQUE", "Critique")]
    [InlineData("moyenne", "Moyenne")]
    [InlineData("inconnue", "Basse")]
    public async Task NormalisationPriorite(string entree, string attendu)
    {
        using var ctx = CreerContexte();
        AjouterUtilisateurs(ctx);
        var c = CreerControleur(ctx, IdDemandeur, "User");

        var resultat = await c.CreateSignalement(DtoCreation(priorite: entree));

        var cree = Assert.IsType<Signalement>(Assert.IsType<CreatedAtActionResult>(resultat.Result).Value);
        Assert.Equal(attendu, cree.Priorite);
    }
}