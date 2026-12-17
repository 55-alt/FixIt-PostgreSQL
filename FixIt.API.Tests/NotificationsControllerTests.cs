using FixIt.API.Controllers;
using FixIt.API.Data;
using FixIt.API.Models;
using Microsoft.AspNetCore.Mvc;
using static FixIt.API.Tests.JeuDeDonnees;

namespace FixIt.API.Tests;

/// <summary>Tests de NotificationsController : chaque utilisateur ne voit et ne modifie que ses propres notifications.</summary>
public class NotificationsControllerTests
{
    private static NotificationsController CreerControleur(FixItDbContext contexte, int? userId, string role = "User") =>
        new NotificationsController(contexte).Avec(userId, role);

    private static void AjouterNotification(FixItDbContext contexte, int utilisateurId, string message, bool estLue = false, int minutesDansLePasse = 0)
    {
        contexte.Notifications.Add(new Notification
        {
            UtilisateurId = utilisateurId,
            Message = message,
            Type = "Info",
            EstLue = estLue,
            DateCreation = DateTime.Now.AddMinutes(-minutesDansLePasse)
        });
        contexte.SaveChanges();
    }

    // ---------- Sans identité ----------

    [Fact]
    public async Task GetMesNotifications_SansIdentite_RetourneUnauthorized()
    {
        using var contexte = CreerContexte();
        var controleur = CreerControleur(contexte, userId: null);

        var resultat = await controleur.GetMesNotifications();

        Assert.IsType<UnauthorizedResult>(resultat.Result);
    }

    [Fact]
    public async Task MarquerCommeLue_SansIdentite_RetourneUnauthorized()
    {
        using var contexte = CreerContexte();
        var controleur = CreerControleur(contexte, userId: null);

        Assert.IsType<UnauthorizedResult>(await controleur.MarquerCommeLue(1));
    }

    [Fact]
    public async Task ToutMarquerCommeLu_SansIdentite_RetourneUnauthorized()
    {
        using var contexte = CreerContexte();
        var controleur = CreerControleur(contexte, userId: null);

        Assert.IsType<UnauthorizedResult>(await controleur.ToutMarquerCommeLu());
    }

    // ---------- Liste ----------

    [Fact]
    public async Task GetMesNotifications_NeRetourneQueLesSiennes_LesPlusRecentesDAbord_Maximum30()
    {
        using var contexte = CreerContexte();
        AjouterUtilisateurs(contexte);
        for (int i = 0; i < 35; i++)
        {
            AjouterNotification(contexte, IdDemandeur, $"n{i}", minutesDansLePasse: i);
        }
        AjouterNotification(contexte, IdTechnicien, "autre utilisateur");
        var controleur = CreerControleur(contexte, IdDemandeur);

        var resultat = await controleur.GetMesNotifications();

        var liste = resultat.Value!.ToList();
        Assert.Equal(30, liste.Count);
        Assert.All(liste, n => Assert.Equal(IdDemandeur, n.UtilisateurId));
        Assert.Equal("n0", liste[0].Message);
    }

    // ---------- Marquer comme lue ----------

    [Fact]
    public async Task MarquerCommeLue_SurSaNotification_LaMarqueLue()
    {
        using var contexte = CreerContexte();
        AjouterUtilisateurs(contexte);
        AjouterNotification(contexte, IdDemandeur, "à lire");
        var id = contexte.Notifications.Single().Id;
        var controleur = CreerControleur(contexte, IdDemandeur);

        var resultat = await controleur.MarquerCommeLue(id);

        Assert.IsType<OkObjectResult>(resultat);
        Assert.True(contexte.Notifications.Single().EstLue);
    }

    [Fact]
    public async Task MarquerCommeLue_SurLaNotificationDUnAutre_RetourneNotFoundSansLaModifier()
    {
        using var contexte = CreerContexte();
        AjouterUtilisateurs(contexte);
        AjouterNotification(contexte, IdTechnicien, "pour le technicien");
        var id = contexte.Notifications.Single().Id;
        var controleur = CreerControleur(contexte, IdDemandeur);

        var resultat = await controleur.MarquerCommeLue(id);

        Assert.IsType<NotFoundObjectResult>(resultat);
        Assert.False(contexte.Notifications.Single().EstLue);
    }

    // ---------- Tout marquer comme lu ----------

    [Fact]
    public async Task ToutMarquerCommeLu_NeTouchePasLesNotificationsDesAutres()
    {
        using var contexte = CreerContexte();
        AjouterUtilisateurs(contexte);
        AjouterNotification(contexte, IdDemandeur, "a");
        AjouterNotification(contexte, IdDemandeur, "b");
        AjouterNotification(contexte, IdTechnicien, "autre");
        var controleur = CreerControleur(contexte, IdDemandeur);

        var resultat = await controleur.ToutMarquerCommeLu();

        Assert.IsType<OkObjectResult>(resultat);
        Assert.All(contexte.Notifications.Where(n => n.UtilisateurId == IdDemandeur), n => Assert.True(n.EstLue));
        Assert.False(contexte.Notifications.Single(n => n.UtilisateurId == IdTechnicien).EstLue);
    }
}
