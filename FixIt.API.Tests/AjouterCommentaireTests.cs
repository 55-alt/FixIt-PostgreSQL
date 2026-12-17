using FixIt.API.DTOs;
using FixIt.API.Models;
using Microsoft.AspNetCore.Mvc;
using static FixIt.API.Tests.JeuDeDonnees;

namespace FixIt.API.Tests;

/// <summary>
/// Tests de non-régression de SignalementsController.AjouterCommentaire (CCN 12 à l'état zéro).
/// Ils figent le comportement actuel avant le refactoring de la complexité (action I5).
/// </summary>
public class AjouterCommentaireTests
{
    [Fact]
    public async Task SansIdentite_RetourneUnauthorized()
    {
        using var contexte = CreerContexte();
        AjouterUtilisateurs(contexte);
        AjouterSignalement(contexte);
        var controleur = CreerControleur(contexte, userId: null, role: "User");

        var resultat = await controleur.AjouterCommentaire(IdSignalement, new CommentaireCreateDto { Contenu = "Bonjour" });

        Assert.IsType<UnauthorizedObjectResult>(resultat.Result);
        Assert.Empty(contexte.Commentaires);
    }

    [Fact]
    public async Task SignalementInexistant_RetourneNotFound()
    {
        using var contexte = CreerContexte();
        AjouterUtilisateurs(contexte);
        var controleur = CreerControleur(contexte, IdDemandeur, "User");

        var resultat = await controleur.AjouterCommentaire(999, new CommentaireCreateDto { Contenu = "Bonjour" });

        Assert.IsType<NotFoundObjectResult>(resultat.Result);
    }

    [Fact]
    public async Task DemandeurSurLeSignalementDUnAutre_Retourne403SansCommentaire()
    {
        using var contexte = CreerContexte();
        AjouterUtilisateurs(contexte);
        AjouterSignalement(contexte, createurId: 99);
        var controleur = CreerControleur(contexte, IdDemandeur, "User");

        var resultat = await controleur.AjouterCommentaire(IdSignalement, new CommentaireCreateDto { Contenu = "Bonjour" });

        Assert.Equal(403, Assert.IsType<ObjectResult>(resultat.Result).StatusCode);
        Assert.Empty(contexte.Commentaires);
    }

    [Fact]
    public async Task ReponseDuDemandeurSurAttenteDInformation_RepasseEnCoursEtNotifieLeTechnicien()
    {
        using var contexte = CreerContexte();
        AjouterUtilisateurs(contexte);
        AjouterSignalement(contexte, statut: "En attente d'information", technicienId: IdTechnicien);
        var controleur = CreerControleur(contexte, IdDemandeur, "User", "Demandeur Test");

        var resultat = await controleur.AjouterCommentaire(IdSignalement, new CommentaireCreateDto { Contenu = "  Voici la référence du poste  " });

        var ok = Assert.IsType<OkObjectResult>(resultat.Result);
        var commentaire = Assert.IsType<Commentaire>(ok.Value);
        Assert.Equal("Voici la référence du poste", commentaire.Contenu);
        Assert.Equal(IdDemandeur, commentaire.AuteurId);

        Assert.Equal("En cours", (await contexte.Signalements.FindAsync(IdSignalement))!.Statut);

        var notification = Assert.Single(contexte.Notifications);
        Assert.Equal(IdTechnicien, notification.UtilisateurId);
        Assert.Equal("Commentaire", notification.Type);
    }

    [Fact]
    public async Task CommentaireDuTechnicien_NotifieLeDemandeurSansChangerLeStatut()
    {
        using var contexte = CreerContexte();
        AjouterUtilisateurs(contexte);
        AjouterSignalement(contexte, statut: "En cours", technicienId: IdTechnicien);
        var controleur = CreerControleur(contexte, IdTechnicien, "Technician", "Technicien Un");

        var resultat = await controleur.AjouterCommentaire(IdSignalement, new CommentaireCreateDto { Contenu = "Je regarde cela" });

        Assert.IsType<OkObjectResult>(resultat.Result);
        Assert.Equal("En cours", (await contexte.Signalements.FindAsync(IdSignalement))!.Statut);

        var notification = Assert.Single(contexte.Notifications);
        Assert.Equal(IdDemandeur, notification.UtilisateurId);
        Assert.Equal("Commentaire", notification.Type);
    }
}
