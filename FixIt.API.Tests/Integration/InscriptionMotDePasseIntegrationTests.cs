using System.Net;
using System.Net.Http.Json;
using FixIt.API.Data;
using FixIt.API.DTOs;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace FixIt.API.Tests.Integration;

/// <summary>
/// Test d'intégration I15 / Sécurité (action A1, tâche I8) :
/// la politique de mot de passe est appliquée de bout en bout, via HTTP et PostgreSQL réel.
/// - un mot de passe faible est refusé (400) et aucun compte n'est créé ;
/// - un mot de passe solide est accepté, le compte est enregistré et peut se connecter.
/// S'appuie sur FixItApiFactory (Testcontainers + clé JWT générée pour le test).
/// </summary>
public class InscriptionMotDePasseIntegrationTests : IClassFixture<FixItApiFactory>
{
    private readonly FixItApiFactory _factory;

    public InscriptionMotDePasseIntegrationTests(FixItApiFactory factory) => _factory = factory;

    private static string EmailUnique() => $"test-{Guid.NewGuid():N}@fixit.test";

    [Theory]
    [InlineData("123456")]    // ancien minimum accepté avant I8
    [InlineData("abc123")]    // trop court
    [InlineData("password")]  // pas de chiffre
    [InlineData("Password1")] // mot de passe très courant
    public async Task Inscription_avec_mot_de_passe_faible_est_refusee_et_aucun_compte_cree(string motDePasse)
    {
        var client = _factory.CreateClient();
        var email = EmailUnique();

        var reponse = await client.PostAsJsonAsync("/api/Auth/register", new RegisterDto
        {
            NomComplet = "Utilisateur Test",
            Email = email,
            MotDePasse = motDePasse
        });

        Assert.Equal(HttpStatusCode.BadRequest, reponse.StatusCode);

        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<FixItDbContext>();
        Assert.False(await db.Utilisateurs.AnyAsync(u => u.Email == email));
    }

    [Fact]
    public async Task Inscription_avec_mot_de_passe_solide_est_acceptee_puis_connexion_possible()
    {
        var client = _factory.CreateClient();
        var email = EmailUnique();
        const string motDePasseSolide = "Soleil2026x";

        // 1. Inscription
        var inscription = await client.PostAsJsonAsync("/api/Auth/register", new RegisterDto
        {
            NomComplet = "Utilisateur Test",
            Email = email,
            MotDePasse = motDePasseSolide
        });
        Assert.Equal(HttpStatusCode.OK, inscription.StatusCode);

        var auth = await inscription.Content.ReadFromJsonAsync<AuthResponseDto>();
        Assert.NotNull(auth);
        Assert.False(string.IsNullOrWhiteSpace(auth!.Token));
        Assert.Equal(email, auth.Utilisateur.Email);

        // 2. Le compte est bien enregistré en base
        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<FixItDbContext>();
            Assert.True(await db.Utilisateurs.AnyAsync(u => u.Email == email));
        }

        // 3. Le mot de passe est correctement haché et vérifié à la connexion
        var connexion = await client.PostAsJsonAsync("/api/Auth/login", new LoginDto
        {
            Email = email,
            MotDePasse = motDePasseSolide
        });
        Assert.Equal(HttpStatusCode.OK, connexion.StatusCode);
    }
}
