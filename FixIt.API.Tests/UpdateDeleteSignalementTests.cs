using FixIt.API.DTOs;
using Microsoft.AspNetCore.Mvc;
using static FixIt.API.Tests.JeuDeDonnees;

namespace FixIt.API.Tests;

/// <summary>Tests de SignalementsController.UpdateSignalement et DeleteSignalement.</summary>
public class UpdateDeleteSignalementTests
{
    private static SignalementUpdateDto DtoMaj(
        string titre = "Titre maj", string categorie = "Réseau",
        string priorite = "Moyenne", string description = "Desc maj") =>
        new() { Titre = titre, Categorie = categorie, Priorite = priorite, Description = description };

    // ---------- UpdateSignalement ----------

    [Fact]
    public async Task Update_SignalementInexistant_RetourneNotFound()
    {
        using var ctx = CreerContexte();
        AjouterUtilisateurs(ctx);
        var c = CreerControleur(ctx, IdDemandeur, "User");

        var resultat = await c.UpdateSignalement(999, DtoMaj());

        Assert.IsType<NotFoundObjectResult>(resultat.Result);
    }

    [Fact]
    public async Task Update_ParDemandeurSurSonTicketEnAttente_MetAJour()
    {
        using var ctx = CreerContexte();
        AjouterUtilisateurs(ctx);
        AjouterSignalement(ctx, statut: "En attente");
        var c = CreerControleur(ctx, IdDemandeur, "User");

        var resultat = await c.UpdateSignalement(IdSignalement, DtoMaj(
            titre: "  Nouveau titre  ", categorie: "reseau", priorite: "critique"));

        Assert.NotNull(resultat.Value);
        var s = (await ctx.Signalements.FindAsync(IdSignalement))!;
        Assert.Equal("Nouveau titre", s.Titre);
        Assert.Equal("Réseau", s.Categorie);
        Assert.Equal("Critique", s.Priorite);
        Assert.NotNull(s.DateMiseAJour);
    }

    [Fact]
    public async Task Update_ParDemandeurSurTicketDUnAutre_Retourne403()
    {
        using var ctx = CreerContexte();
        AjouterUtilisateurs(ctx);
        AjouterSignalement(ctx, createurId: 99);
        var c = CreerControleur(ctx, IdDemandeur, "User");

        var resultat = await c.UpdateSignalement(IdSignalement, DtoMaj());

        Assert.Equal(403, Assert.IsType<ObjectResult>(resultat.Result).StatusCode);
    }

    [Theory]
    [InlineData("En cours")]
    [InlineData("Résolu")]
    [InlineData("Fermé")]
    [InlineData("Rejeté")]
    public async Task Update_ParDemandeurSurTicketDejaTraite_RetourneBadRequest(string statut)
    {
        using var ctx = CreerContexte();
        AjouterUtilisateurs(ctx);
        AjouterSignalement(ctx, statut: statut);
        var c = CreerControleur(ctx, IdDemandeur, "User");

        var resultat = await c.UpdateSignalement(IdSignalement, DtoMaj());

        Assert.IsType<BadRequestObjectResult>(resultat.Result);
    }

    [Fact]
    public async Task Update_ParDemandeurSurAttenteDInformation_EstAutorise()
    {
        using var ctx = CreerContexte();
        AjouterUtilisateurs(ctx);
        AjouterSignalement(ctx, statut: "En attente d'information");
        var c = CreerControleur(ctx, IdDemandeur, "User");

        var resultat = await c.UpdateSignalement(IdSignalement, DtoMaj());

        Assert.NotNull(resultat.Value);
    }

    [Fact]
    public async Task Update_ParAdminSurNimporteQuelTicket_EstAutorise()
    {
        using var ctx = CreerContexte();
        AjouterUtilisateurs(ctx);
        AjouterSignalement(ctx, statut: "Fermé", createurId: 99);
        var c = CreerControleur(ctx, IdAdmin, "Admin");

        var resultat = await c.UpdateSignalement(IdSignalement, DtoMaj());

        Assert.NotNull(resultat.Value);
    }

    // ---------- DeleteSignalement ----------

    [Fact]
    public async Task Delete_SignalementInexistant_RetourneNotFound()
    {
        using var ctx = CreerContexte();
        AjouterUtilisateurs(ctx);
        var c = CreerControleur(ctx, IdAdmin, "Admin");

        var resultat = await c.DeleteSignalement(999);

        Assert.IsType<NotFoundObjectResult>(resultat);
    }

    [Fact]
    public async Task Delete_ParTechnicien_Retourne403()
    {
        using var ctx = CreerContexte();
        AjouterUtilisateurs(ctx);
        AjouterSignalement(ctx);
        var c = CreerControleur(ctx, IdTechnicien, "Technician");

        var resultat = await c.DeleteSignalement(IdSignalement);

        Assert.Equal(403, Assert.IsType<ObjectResult>(resultat).StatusCode);
        Assert.NotNull(await ctx.Signalements.FindAsync(IdSignalement));
    }

    [Fact]
    public async Task Delete_ParDemandeurSurTicketDUnAutre_Retourne403()
    {
        using var ctx = CreerContexte();
        AjouterUtilisateurs(ctx);
        AjouterSignalement(ctx, createurId: 99);
        var c = CreerControleur(ctx, IdDemandeur, "User");

        var resultat = await c.DeleteSignalement(IdSignalement);

        Assert.Equal(403, Assert.IsType<ObjectResult>(resultat).StatusCode);
    }

    [Fact]
    public async Task Delete_ParDemandeurSurTicketDejaEnCours_RetourneBadRequest()
    {
        using var ctx = CreerContexte();
        AjouterUtilisateurs(ctx);
        AjouterSignalement(ctx, statut: "En cours");
        var c = CreerControleur(ctx, IdDemandeur, "User");

        var resultat = await c.DeleteSignalement(IdSignalement);

        Assert.IsType<BadRequestObjectResult>(resultat);
        Assert.NotNull(await ctx.Signalements.FindAsync(IdSignalement));
    }

    [Fact]
    public async Task Delete_ParDemandeurSurSonTicketEnAttente_Supprime()
    {
        using var ctx = CreerContexte();
        AjouterUtilisateurs(ctx);
        AjouterSignalement(ctx, statut: "En attente");
        var c = CreerControleur(ctx, IdDemandeur, "User");

        var resultat = await c.DeleteSignalement(IdSignalement);

        Assert.IsType<OkObjectResult>(resultat);
        Assert.Null(await ctx.Signalements.FindAsync(IdSignalement));
    }

    [Fact]
    public async Task Delete_ParAdmin_SupprimeNimporteQuelTicket()
    {
        using var ctx = CreerContexte();
        AjouterUtilisateurs(ctx);
        AjouterSignalement(ctx, statut: "Fermé", createurId: 99);
        var c = CreerControleur(ctx, IdAdmin, "Admin");

        var resultat = await c.DeleteSignalement(IdSignalement);

        Assert.IsType<OkObjectResult>(resultat);
        Assert.Null(await ctx.Signalements.FindAsync(IdSignalement));
    }
}