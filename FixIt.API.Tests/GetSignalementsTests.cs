using FixIt.API.Models;
using static FixIt.API.Tests.JeuDeDonnees;

namespace FixIt.API.Tests;

/// <summary>Tests de SignalementsController.GetSignalements : portée par rôle et filtres de recherche.</summary>
public class GetSignalementsTests
{
    private static void AjouterPlusieurs(FixIt.API.Data.FixItDbContext ctx)
    {
        ctx.Signalements.AddRange(
            new Signalement { Id = 10, Titre = "PC ne démarre plus", Description = "Écran noir",
                Categorie = "Matériel", Priorite = "Haute", Statut = "En attente",
                CreateurId = IdDemandeur, TechnicienId = null, DateCreation = new DateTime(2026, 1, 10) },
            new Signalement { Id = 11, Titre = "Imprimante bloquée", Description = "Bourrage papier",
                Categorie = "Matériel", Priorite = "Moyenne", Statut = "En cours",
                CreateurId = IdDemandeur, TechnicienId = IdTechnicien, DateCreation = new DateTime(2026, 1, 11) },
            new Signalement { Id = 12, Titre = "Wifi lent", Description = "Débit faible",
                Categorie = "Réseau", Priorite = "Basse", Statut = "Résolu",
                CreateurId = 99, TechnicienId = IdTechnicien, DateCreation = new DateTime(2026, 1, 12) });
        ctx.SaveChanges();
    }

    [Fact]
    public async Task Demandeur_NeVoitQueSesPropresSignalements()
    {
        using var ctx = CreerContexte();
        AjouterUtilisateurs(ctx);
        AjouterPlusieurs(ctx);
        var c = CreerControleur(ctx, IdDemandeur, "User");

        var resultat = await c.GetSignalements();

        var liste = resultat.Value!.ToList();
        Assert.Equal(2, liste.Count);
        Assert.All(liste, s => Assert.Equal(IdDemandeur, s.CreateurId));
    }

    [Fact]
    public async Task Technicien_NeVoitQueLesSignalementsQuiLuiSontAffectes()
    {
        using var ctx = CreerContexte();
        AjouterUtilisateurs(ctx);
        AjouterPlusieurs(ctx);
        var c = CreerControleur(ctx, IdTechnicien, "Technician");

        var resultat = await c.GetSignalements();

        var liste = resultat.Value!.ToList();
        Assert.Equal(2, liste.Count);
        Assert.All(liste, s => Assert.Equal(IdTechnicien, s.TechnicienId));
    }

    [Fact]
    public async Task Admin_VoitTousLesSignalements()
    {
        using var ctx = CreerContexte();
        AjouterUtilisateurs(ctx);
        AjouterPlusieurs(ctx);
        var c = CreerControleur(ctx, IdAdmin, "Admin");

        var resultat = await c.GetSignalements();

        Assert.Equal(3, resultat.Value!.Count());
    }

    [Fact]
    public async Task ParametreMesSignalementsSeulement_RestraintUnAdminASesPropresTickets()
    {
        using var ctx = CreerContexte();
        AjouterUtilisateurs(ctx);
        AjouterPlusieurs(ctx);
        // Admin (id 4) n'a créé aucun ticket -> liste vide
        var c = CreerControleur(ctx, IdAdmin, "Admin");

        var resultat = await c.GetSignalements(mesSignalementsSeulement: true);

        Assert.Empty(resultat.Value!);
    }

    [Theory]
    [InlineData("pc", 1)]          // recherche par titre (insensible à la casse)
    [InlineData("PAPIER", 1)]      // recherche par description
    [InlineData("  wifi ", 1)]     // trim + titre
    public async Task Recherche_FiltreSurTitreEtDescription(string terme, int attendu)
    {
        using var ctx = CreerContexte();
        AjouterUtilisateurs(ctx);
        AjouterPlusieurs(ctx);
        var c = CreerControleur(ctx, IdAdmin, "Admin");

        var resultat = await c.GetSignalements(search: terme);

        Assert.Equal(attendu, resultat.Value!.Count());
    }

    [Fact]
    public async Task ParametreRecherche_FonctionneCommeAliasDeSearch()
    {
        using var ctx = CreerContexte();
        AjouterUtilisateurs(ctx);
        AjouterPlusieurs(ctx);
        var c = CreerControleur(ctx, IdAdmin, "Admin");

        var resultat = await c.GetSignalements(recherche: "imprimante");

        Assert.Single(resultat.Value!);
    }

[Theory]
[InlineData("matériel", 2)]
[InlineData("réseau", 1)]     // accent required
[InlineData("RÉSEAU", 1)]     // casse ignorée, accent conservé
public async Task FiltreCategorie(string categorie, int attendu)
{
    using var ctx = CreerContexte();
    AjouterUtilisateurs(ctx);
    AjouterPlusieurs(ctx);
    var c = CreerControleur(ctx, IdAdmin, "Admin");

    var resultat = await c.GetSignalements(categorie: categorie);

    Assert.Equal(attendu, resultat.Value!.Count());
}

    [Theory]
    [InlineData("haute", 1)]
    [InlineData("MOYENNE", 1)]
    public async Task FiltrePriorite(string priorite, int attendu)
    {
        using var ctx = CreerContexte();
        AjouterUtilisateurs(ctx);
        AjouterPlusieurs(ctx);
        var c = CreerControleur(ctx, IdAdmin, "Admin");

        var resultat = await c.GetSignalements(priorite: priorite);

        Assert.Equal(attendu, resultat.Value!.Count());
    }

    [Theory]
    [InlineData("en attente", 1)]
    [InlineData("Résolu", 1)]
    public async Task FiltreStatut(string statut, int attendu)
    {
        using var ctx = CreerContexte();
        AjouterUtilisateurs(ctx);
        AjouterPlusieurs(ctx);
        var c = CreerControleur(ctx, IdAdmin, "Admin");

        var resultat = await c.GetSignalements(statut: statut);

        Assert.Equal(attendu, resultat.Value!.Count());
    }

    [Fact]
    public async Task FiltreDate_RetientUniquementCeJourLa()
    {
        using var ctx = CreerContexte();
        AjouterUtilisateurs(ctx);
        AjouterPlusieurs(ctx);
        var c = CreerControleur(ctx, IdAdmin, "Admin");

        var resultat = await c.GetSignalements(date: "2026-01-11");

        var unique = Assert.Single(resultat.Value!);
        Assert.Equal(11, unique.Id);
    }

    [Fact]
    public async Task FiltreDate_Invalide_EstIgnore()
    {
        using var ctx = CreerContexte();
        AjouterUtilisateurs(ctx);
        AjouterPlusieurs(ctx);
        var c = CreerControleur(ctx, IdAdmin, "Admin");

        var resultat = await c.GetSignalements(date: "pas-une-date");

        Assert.Equal(3, resultat.Value!.Count());
    }
}