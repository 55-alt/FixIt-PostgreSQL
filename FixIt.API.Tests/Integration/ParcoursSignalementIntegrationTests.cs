using System.Net;
using System.Net.Http.Json;
using FixIt.API.Data;
using FixIt.API.DTOs;
using FixIt.API.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace FixIt.API.Tests.Integration;

/// <summary>
/// Test d'intégration I15 / Fiabilité & Efficacité :
/// le parcours principal (déclarer un incident → retrouver son signalement → consulter ses notifications)
/// fonctionne de bout en bout via HTTP + PostgreSQL réel.
/// C'est le scénario T1/T3 du test guidé (74 % / 63 % de réussite à l'état zéro).
/// </summary>
public class ParcoursSignalementIntegrationTests : IClassFixture<FixItApiFactory>
{
    private readonly FixItApiFactory _factory;

    public ParcoursSignalementIntegrationTests(FixItApiFactory factory) => _factory = factory;

    [Fact]
    public async Task Parcours_complet_Declarer_Retrouver_Notifie()
    {
        // On utilise un client authentifié comme "User" existant en base
        // (le seed crée des utilisateurs au démarrage de l'application)
        var client = _factory.CreateClient();

        // 1. Créer un signalement via HTTP
        var dto = new SignalementCreateDto
        {
            Titre = "Test intégration : PC ne démarre plus",
            Categorie = "materiel",
            Priorite = "haute",
            Description = "Écran noir au démarrage (test d'intégration)"
        };

        var creation = await client.PostAsJsonAsync("/api/Signalements", dto);
        Assert.Equal(HttpStatusCode.Created, creation.StatusCode);

        var cree = await creation.Content.ReadFromJsonAsync<Signalement>();
        Assert.NotNull(cree);
        Assert.Equal("Matériel", cree!.Categorie);      // normalisation
        Assert.Equal("Haute", cree.Priorite);
        Assert.Equal("En attente", cree.Statut);

        // 2. Vérifier la persistance réelle en base PostgreSQL
        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<FixItDbContext>();
            var enBase = await db.Signalements.FirstOrDefaultAsync(s => s.Id == cree.Id);
            Assert.NotNull(enBase);
            Assert.Equal("Test intégration : PC ne démarre plus", enBase!.Titre);
        }

        // 3. Retrouver le signalement via GET
        var lecture = await client.GetAsync($"/api/Signalements/{cree.Id}");
        Assert.Equal(HttpStatusCode.OK, lecture.StatusCode);

        // 4. Vérifier qu'une notification a été créée (fiabilité du parcours)
        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<FixItDbContext>();
            var notif = await db.Notifications.FirstOrDefaultAsync(n => n.SignalementId == cree.Id);
            Assert.NotNull(notif);
            Assert.Equal("Creation", notif!.Type);
        }
    }
}