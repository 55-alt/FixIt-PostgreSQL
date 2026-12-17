using FixIt.API.Controllers;
using FixIt.API.Data;
using FixIt.API.DTOs;
using FixIt.API.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using static FixIt.API.Tests.JeuDeDonnees;

namespace FixIt.API.Tests;

/// <summary>
/// Tests de UtilisateursController : administration des comptes (création, rôle, activation).
/// Les attributs [Authorize] ne sont pas exécutés dans un test unitaire : on vérifie les règles métier du contrôleur.
/// </summary>
public class UtilisateursControllerTests
{
    private static AuthService CreerAuthService() =>
        new(new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?> { ["Jwt:Key"] = "cle-de-test-uniquement-0123456789-ABCDEFGHIJKLMNOP" })
            .Build());

    private static UtilisateursController CreerControleur(FixItDbContext contexte, AuthService auth, int? userId = IdAdmin, string role = "Admin") =>
        new UtilisateursController(contexte, auth).Avec(userId, role);

    // ---------- Listes ----------

    [Fact]
    public async Task GetTechniciens_NeRetourneQueLesTechniciensActifs()
    {
        using var contexte = CreerContexte();
        AjouterUtilisateurs(contexte);
        var desactive = contexte.Utilisateurs.Single(u => u.Id == IdAutreTechnicien);
        desactive.Actif = false;
        contexte.SaveChanges();
        var controleur = CreerControleur(contexte, CreerAuthService());

        var resultat = await controleur.GetTechniciens();

        var liste = Assert.IsAssignableFrom<IEnumerable<UtilisateurResponseDto>>(
            Assert.IsType<OkObjectResult>(resultat.Result).Value);
        var technicien = Assert.Single(liste);
        Assert.Equal(IdTechnicien, technicien.Id);
    }

    [Fact]
    public async Task GetUtilisateurs_RetourneTousLesComptes()
    {
        using var contexte = CreerContexte();
        AjouterUtilisateurs(contexte);
        var controleur = CreerControleur(contexte, CreerAuthService());

        var resultat = await controleur.GetUtilisateurs();

        var liste = Assert.IsAssignableFrom<IEnumerable<UtilisateurResponseDto>>(
            Assert.IsType<OkObjectResult>(resultat.Result).Value);
        Assert.Equal(4, liste.Count());
    }

    // ---------- Création ----------

    [Fact]
    public async Task Creation_Valide_NormaliseLEmailHacheLeMotDePasseEtNotifie()
    {
        using var contexte = CreerContexte();
        AjouterUtilisateurs(contexte);
        var auth = CreerAuthService();
        var controleur = CreerControleur(contexte, auth);

        var resultat = await controleur.CreerUtilisateur(new CreerUtilisateurAdminDto
        {
            NomComplet = "  Yassine Trabelsi  ",
            Email = "  Yassine.Tech@FixIt.com ",
            MotDePasse = "Motdepasse1!",
            Role = "Technician",
            Specialite = "  Réseau  "
        });

        var cree = Assert.IsType<UtilisateurResponseDto>(Assert.IsType<OkObjectResult>(resultat.Result).Value);
        Assert.Equal("yassine.tech@fixit.com", cree.Email);
        Assert.Equal("Yassine Trabelsi", cree.NomComplet);
        Assert.Equal("Réseau", cree.Specialite);
        Assert.True(cree.Actif);

        var enBase = contexte.Utilisateurs.Single(u => u.Id == cree.Id);
        Assert.NotEqual("Motdepasse1!", enBase.MotDePasseHash);
        Assert.True(auth.VerifierMotDePasse("Motdepasse1!", enBase.MotDePasseHash));

        var notification = Assert.Single(contexte.Notifications);
        Assert.Equal(cree.Id, notification.UtilisateurId);
        Assert.Equal("Info", notification.Type);
    }

    [Fact]
    public async Task Creation_SansSpecialite_EnregistreNull()
    {
        using var contexte = CreerContexte();
        var controleur = CreerControleur(contexte, CreerAuthService());

        var resultat = await controleur.CreerUtilisateur(new CreerUtilisateurAdminDto
        {
            NomComplet = "Sans Specialite",
            Email = "sans@test.local",
            MotDePasse = "Motdepasse1!",
            Role = "User",
            Specialite = "   "
        });

        var cree = Assert.IsType<UtilisateurResponseDto>(Assert.IsType<OkObjectResult>(resultat.Result).Value);
        Assert.Null(cree.Specialite);
    }

    [Fact]
    public async Task Creation_EmailDejaUtilise_MemeAvecUneCasseDifferente_RetourneBadRequest()
    {
        using var contexte = CreerContexte();
        AjouterUtilisateurs(contexte);
        var controleur = CreerControleur(contexte, CreerAuthService());

        var resultat = await controleur.CreerUtilisateur(new CreerUtilisateurAdminDto
        {
            NomComplet = "Doublon",
            Email = "TECH1@TEST.LOCAL",
            MotDePasse = "Motdepasse1!",
            Role = "Technician"
        });

        Assert.IsType<BadRequestObjectResult>(resultat.Result);
        Assert.Equal(4, contexte.Utilisateurs.Count());
    }

    [Fact]
    public async Task Creation_RoleInvalide_RetourneBadRequestSansCreerDeCompte()
    {
        using var contexte = CreerContexte();
        AjouterUtilisateurs(contexte);
        var controleur = CreerControleur(contexte, CreerAuthService());

        var resultat = await controleur.CreerUtilisateur(new CreerUtilisateurAdminDto
        {
            NomComplet = "Pirate",
            Email = "pirate@test.local",
            MotDePasse = "Motdepasse1!",
            Role = "SuperAdmin"
        });

        Assert.IsType<BadRequestObjectResult>(resultat.Result);
        Assert.Equal(4, contexte.Utilisateurs.Count());
    }

    // ---------- Rôle ----------

    [Fact]
    public async Task ModifierRole_Valide_ChangeLeRoleLaSpecialiteEtNotifie()
    {
        using var contexte = CreerContexte();
        AjouterUtilisateurs(contexte);
        var controleur = CreerControleur(contexte, CreerAuthService());

        var resultat = await controleur.ModifierRole(IdDemandeur, new ModifierRoleUtilisateurDto
        {
            Role = "Technician",
            Specialite = "  Matériel  "
        });

        var dto = Assert.IsType<UtilisateurResponseDto>(Assert.IsType<OkObjectResult>(resultat.Result).Value);
        Assert.Equal("Technician", dto.Role);
        Assert.Equal("Matériel", dto.Specialite);

        var enBase = contexte.Utilisateurs.Single(u => u.Id == IdDemandeur);
        Assert.Equal("Technician", enBase.Role);
        var notification = Assert.Single(contexte.Notifications);
        Assert.Equal(IdDemandeur, notification.UtilisateurId);
    }

    [Fact]
    public async Task ModifierRole_RoleInvalide_RetourneBadRequestSansModifier()
    {
        using var contexte = CreerContexte();
        AjouterUtilisateurs(contexte);
        var controleur = CreerControleur(contexte, CreerAuthService());

        var resultat = await controleur.ModifierRole(IdDemandeur, new ModifierRoleUtilisateurDto { Role = "Root" });

        Assert.IsType<BadRequestObjectResult>(resultat.Result);
        Assert.Equal("User", contexte.Utilisateurs.Single(u => u.Id == IdDemandeur).Role);
    }

    [Fact]
    public async Task ModifierRole_UtilisateurInexistant_RetourneNotFound()
    {
        using var contexte = CreerContexte();
        AjouterUtilisateurs(contexte);
        var controleur = CreerControleur(contexte, CreerAuthService());

        var resultat = await controleur.ModifierRole(999, new ModifierRoleUtilisateurDto { Role = "User" });

        Assert.IsType<NotFoundObjectResult>(resultat.Result);
    }

    // ---------- Activation / désactivation ----------

    [Fact]
    public async Task ModifierStatut_AdminQuiSeDesactiveLuiMeme_RetourneBadRequest()
    {
        using var contexte = CreerContexte();
        AjouterUtilisateurs(contexte);
        var controleur = CreerControleur(contexte, CreerAuthService(), IdAdmin, "Admin");

        var resultat = await controleur.ModifierStatut(IdAdmin, new ModifierStatutUtilisateurDto { Actif = false });

        Assert.IsType<BadRequestObjectResult>(resultat.Result);
        Assert.True(contexte.Utilisateurs.Single(u => u.Id == IdAdmin).Actif);
    }

    [Fact]
    public async Task ModifierStatut_AdminDesactiveUnAutreCompte_PuisLeReactive()
    {
        using var contexte = CreerContexte();
        AjouterUtilisateurs(contexte);
        var controleur = CreerControleur(contexte, CreerAuthService(), IdAdmin, "Admin");

        var desactivation = await controleur.ModifierStatut(IdTechnicien, new ModifierStatutUtilisateurDto { Actif = false });
        Assert.IsType<OkObjectResult>(desactivation.Result);
        Assert.False(contexte.Utilisateurs.Single(u => u.Id == IdTechnicien).Actif);

        var reactivation = await controleur.ModifierStatut(IdTechnicien, new ModifierStatutUtilisateurDto { Actif = true });
        Assert.IsType<OkObjectResult>(reactivation.Result);
        Assert.True(contexte.Utilisateurs.Single(u => u.Id == IdTechnicien).Actif);
    }

    [Fact]
    public async Task ModifierStatut_UtilisateurInexistant_RetourneNotFound()
    {
        using var contexte = CreerContexte();
        AjouterUtilisateurs(contexte);
        var controleur = CreerControleur(contexte, CreerAuthService());

        var resultat = await controleur.ModifierStatut(999, new ModifierStatutUtilisateurDto { Actif = false });

        Assert.IsType<NotFoundObjectResult>(resultat.Result);
    }
}
