using FixIt.API.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Testcontainers.PostgreSql;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Configuration;
namespace FixIt.API.Tests.Integration;
using System.Security.Cryptography;

/// <summary>
/// Factory de test d'intégration : démarre l'API complète en mémoire (WebApplicationFactory)
/// et remplace la base PostgreSQL de production par un conteneur Testcontainers éphémère.
/// Objectif fiabilité : valider le pipeline HTTP complet et la disponibilité réelle (/health).
/// </summary>
public class FixItApiFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    private readonly PostgreSqlContainer _postgres = new PostgreSqlBuilder()
        .WithImage("postgres:16-alpine")
        .WithDatabase("fixit_tests")
        .WithUsername("test")
        .WithPassword("test")
        .Build();



protected override void ConfigureWebHost(IWebHostBuilder builder)
{
    builder.UseEnvironment("Testing");

        // I8 : l'API n'a plus de valeur de secours, le test fournit ses propres réglages.
    // UseSetting est lu avant Program.cs (ConfigureAppConfiguration arrive trop tard).
    builder.UseSetting("ConnectionStrings:DefaultConnection", _postgres.GetConnectionString());
    builder.UseSetting("Jwt:Key", Convert.ToBase64String(RandomNumberGenerator.GetBytes(48)));

    builder.ConfigureServices(services =>
    {
        // 1. Remplacer le DbContext
        var descriptor = services.SingleOrDefault(
            d => d.ServiceType == typeof(DbContextOptions<FixItDbContext>));
        if (descriptor != null)
            services.Remove(descriptor);

        services.AddDbContext<FixItDbContext>(options =>
            options.UseNpgsql(_postgres.GetConnectionString()));

        // 2. Vider les health checks enregistrés par Program.cs
        services.Configure<HealthCheckServiceOptions>(options =>
        {
            options.Registrations.Clear();
        });

        // 3. Ré-enregistrer le health check Npgsql avec la chaîne Testcontainers
        services.AddHealthChecks()
            .AddNpgSql(
                _postgres.GetConnectionString(),
                name: "postgresql",
                tags: new[] { "db", "ready" });
    });
}

    public async Task InitializeAsync()
    {
        await _postgres.StartAsync();

        using var scope = Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<FixItDbContext>();
        await db.Database.EnsureCreatedAsync();
    }

    public new async Task DisposeAsync()
    {
        await _postgres.DisposeAsync();
        await base.DisposeAsync();
    }
}