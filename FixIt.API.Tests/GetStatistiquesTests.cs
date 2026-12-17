using FixIt.API.Models;
using static FixIt.API.Tests.JeuDeDonnees;

namespace FixIt.API.Tests;

/// <summary>Tests de SignalementsController.GetStatistiques : agrégats et portée par rôle.</summary>
public class GetStatistiquesTests
{
    private static void AjouterStatistiques(FixIt.API.Data.FixItDbContext ctx)
    {
        var aujourdhui = DateTime.Now.Date;
        ctx.Signalements.AddRange(
            new Signalement { Id = 10, Titre = "a", Description = "a", Categorie = "Matériel", Priorite = "Critique",
                Statut = "En attente", CreateurId = IdDemandeur, TechnicienId = null, DateCreation = aujourdhui },
            new Signalement { Id = 11, Titre = "b", Description = "b", Categorie = "Réseau", Priorite = "Haute",
                Statut = "En cours", CreateurId = IdDemandeur, TechnicienId = IdTechnicien, DateCreation = aujourdhui.AddDays(-1) },
            new Signalement { Id = 12, Titre = "c", Description = "c", Categorie = "Logiciel", Priorite = "Moyenne",
                Statut = "En attente d'information", CreateurId = 99, TechnicienId = IdTechnicien, DateCreation = aujourdhui.AddDays(-2) },
            new Signalement { Id = 13, Titre = "d", Description = "d", Categorie = "Autre", Priorite = "Basse",
                Statut = "Résolu", CreateurId = 99, TechnicienId = IdTechnicien, DateCreation = aujourdhui.AddDays(-3) },
            new Signalement { Id = 14, Titre = "e", Description = "e", Categorie = "Matériel", Priorite = "Critique",
                Statut = "Fermé", CreateurId = IdDemandeur, TechnicienId = IdAdmin, DateCreation = aujourdhui.AddDays(-4) },
            new Signalement { Id = 15, Titre = "f", Description = "f", Categorie = "Réseau", Priorite = "Basse",
                Statut = "Rejeté", CreateurId = 99, TechnicienId = null, DateCreation = aujourdhui.AddDays(-5) });
        ctx.SaveChanges();
    }

    [Fact]
    public async Task Admin_AggregeTousLesSignalements()
    {
        using var ctx = CreerContexte();
        AjouterUtilisateurs(ctx);
        AjouterStatistiques(ctx);
        var c = CreerControleur(ctx, IdAdmin, "Admin");

        var resultat = await c.GetStatistiques();

        var stats = Assert.IsType<FixIt.API.DTOs.DashboardStatsDto>(
            Assert.IsType<Microsoft.AspNetCore.Mvc.OkObjectResult>(resultat.Result).Value);
        Assert.Equal(6, stats.Total);
        Assert.Equal(1, stats.EnAttente);
        Assert.Equal(1, stats.EnCours);
        Assert.Equal(1, stats.EnAttenteInfo);
        Assert.Equal(1, stats.Resolus);
        Assert.Equal(1, stats.Fermes);
        Assert.Equal(1, stats.Rejetes);
        Assert.Equal(2, stats.NonAffectes);
    }

    [Fact]
    public async Task RepartitionParCategorie_CouvreLesQuatreCategories()
    {
        using var ctx = CreerContexte();
        AjouterUtilisateurs(ctx);
        AjouterStatistiques(ctx);
        var c = CreerControleur(ctx, IdAdmin, "Admin");

        var stats = Assert.IsType<FixIt.API.DTOs.DashboardStatsDto>(
            Assert.IsType<Microsoft.AspNetCore.Mvc.OkObjectResult>((await c.GetStatistiques()).Result).Value);

        Assert.Equal(4, stats.ParCategorie.Count);
        Assert.Equal(2, stats.ParCategorie.Single(x => x.Label == "Matériel").Count);
        Assert.Equal(2, stats.ParCategorie.Single(x => x.Label == "Réseau").Count);
        Assert.Equal(1, stats.ParCategorie.Single(x => x.Label == "Logiciel").Count);
        Assert.Equal(1, stats.ParCategorie.Single(x => x.Label == "Autre").Count);
    }

    [Fact]
    public async Task RepartitionParPriorite_CouvreLesQuatrePriorites()
    {
        using var ctx = CreerContexte();
        AjouterUtilisateurs(ctx);
        AjouterStatistiques(ctx);
        var c = CreerControleur(ctx, IdAdmin, "Admin");

        var stats = Assert.IsType<FixIt.API.DTOs.DashboardStatsDto>(
            Assert.IsType<Microsoft.AspNetCore.Mvc.OkObjectResult>((await c.GetStatistiques()).Result).Value);

        Assert.Equal(4, stats.ParPriorite.Count);
        Assert.Equal(2, stats.ParPriorite.Single(x => x.Label == "Critique").Count);
        Assert.Equal(1, stats.ParPriorite.Single(x => x.Label == "Haute").Count);
    }

    [Fact]
    public async Task EvolutionRecente_ContientSeptJours()
    {
        using var ctx = CreerContexte();
        AjouterUtilisateurs(ctx);
        AjouterStatistiques(ctx);
        var c = CreerControleur(ctx, IdAdmin, "Admin");

        var stats = Assert.IsType<FixIt.API.DTOs.DashboardStatsDto>(
            Assert.IsType<Microsoft.AspNetCore.Mvc.OkObjectResult>((await c.GetStatistiques()).Result).Value);

        Assert.Equal(7, stats.EvolutionRecente.Count);
        Assert.Equal(1, stats.EvolutionRecente.Last().Count); // aujourd'hui = 1
    }

    [Fact]
    public async Task Demandeur_StatistiquesLimiteesASesTickets()
    {
        using var ctx = CreerContexte();
        AjouterUtilisateurs(ctx);
        AjouterStatistiques(ctx);
        var c = CreerControleur(ctx, IdDemandeur, "User");

        var stats = Assert.IsType<FixIt.API.DTOs.DashboardStatsDto>(
            Assert.IsType<Microsoft.AspNetCore.Mvc.OkObjectResult>((await c.GetStatistiques()).Result).Value);

        Assert.Equal(3, stats.Total); // ids 10, 11, 14
    }

    [Fact]
    public async Task Technicien_StatistiquesLimiteesAuxTicketsAffectes()
    {
        using var ctx = CreerContexte();
        AjouterUtilisateurs(ctx);
        AjouterStatistiques(ctx);
        var c = CreerControleur(ctx, IdTechnicien, "Technician");

        var stats = Assert.IsType<FixIt.API.DTOs.DashboardStatsDto>(
            Assert.IsType<Microsoft.AspNetCore.Mvc.OkObjectResult>((await c.GetStatistiques()).Result).Value);

        Assert.Equal(3, stats.Total); // ids 11, 12, 13
    }

    [Fact]
    public async Task BaseVide_RetourneDesZerosEtDesPourcentagesNuls()
    {
        using var ctx = CreerContexte();
        AjouterUtilisateurs(ctx);
        var c = CreerControleur(ctx, IdAdmin, "Admin");

        var stats = Assert.IsType<FixIt.API.DTOs.DashboardStatsDto>(
            Assert.IsType<Microsoft.AspNetCore.Mvc.OkObjectResult>((await c.GetStatistiques()).Result).Value);

        Assert.Equal(0, stats.Total);
        Assert.All(stats.ParCategorie, x => Assert.Equal(0, x.Percentage));
        Assert.All(stats.ParPriorite, x => Assert.Equal(0, x.Percentage));
    }
}