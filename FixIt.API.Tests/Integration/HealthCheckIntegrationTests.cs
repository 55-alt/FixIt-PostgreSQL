using System.Net;
using Microsoft.AspNetCore.Mvc.Testing;

namespace FixIt.API.Tests.Integration;

/// <summary>
/// Test d'intégration I6 / Fiabilité — Disponibilité :
/// l'endpoint /health doit répondre 200 Healthy quand PostgreSQL est joignable,
/// à travers le pipeline HTTP complet (routage, DI, DbContext).
/// </summary>
public class HealthCheckIntegrationTests : IClassFixture<FixItApiFactory>
{
    private readonly FixItApiFactory _factory;

    public HealthCheckIntegrationTests(FixItApiFactory factory) => _factory = factory;

    [Fact]
    public async Task GET_Health_Retourne_200_Healthy()
    {
        var client = _factory.CreateClient();

        var response = await client.GetAsync("/health");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var contenu = await response.Content.ReadAsStringAsync();
        Assert.Equal("Healthy", contenu.Trim());
    }
}