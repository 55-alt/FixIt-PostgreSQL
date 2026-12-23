using Microsoft.AspNetCore.Authentication;
using Microsoft.EntityFrameworkCore;
using FixIt.API.Data;
using FixIt.API.Services;

// Compatibilité des horodatages DateTime locaux avec PostgreSQL (Npgsql)
AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);

var builder = WebApplication.CreateBuilder(args);
var jwtKey = builder.Configuration["Jwt:Key"];
if (string.IsNullOrWhiteSpace(jwtKey) || jwtKey.Length < 32)
    throw new InvalidOperationException(
        "Jwt__Key est absente ou trop courte (32 caractères minimum).");
        
// 1. Configuration de PostgreSQL via Npgsql Entity Framework Core
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException(
        "ConnectionStrings__DefaultConnection est absente.");

builder.Services.AddDbContext<FixItDbContext>(options =>
    options.UseNpgsql(connectionString));

// 2. Enregistrement des services métier, d'authentification et du schéma JWT
builder.Services.AddSingleton<AuthService>();
builder.Services.AddScoped<NotificationService>();
builder.Services.AddScoped<SignalementService>();

builder.Services.AddAuthentication("FixItJwt")
    .AddScheme<AuthenticationSchemeOptions, FixItJwtAuthenticationHandler>("FixItJwt", null);

builder.Services.AddAuthorization();

// 3. Configuration d'OpenAPI
builder.Services.AddOpenApi();

// 4. Activation des Controllers
builder.Services.AddControllers();

// 5. Configuration CORS pour Angular
builder.Services.AddCors(options =>
{
    options.AddPolicy("AngularPolicy", policy =>
    {
        policy
            .WithOrigins("http://localhost:4200")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

builder.Services.AddHealthChecks()
    .AddNpgSql(
        builder.Configuration.GetConnectionString("DefaultConnection")!,
        name: "postgresql",
        tags: new[] { "db", "ready" });
// 6. Construction de l'application
var app = builder.Build();
app.MapHealthChecks("/health");

// 7. Initialisation automatique du schéma PostgreSQL et des données de démonstration
using (var scope = app.Services.CreateScope())
{
    var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
    try
    {
        var dbContext = scope.ServiceProvider.GetRequiredService<FixItDbContext>();
        var authService = scope.ServiceProvider.GetRequiredService<AuthService>();
        await DbSeeder.InitialiserAsync(dbContext, authService);
        logger.LogInformation("Base de données PostgreSQL (fixit_db) initialisée avec succès.");
    }
    catch (Exception ex)
    {
        logger.LogWarning("Impossible de joindre PostgreSQL au démarrage ({Message}). Vérifiez que le service PostgreSQL local est démarré sur le port 5432.", ex.Message);
    }
}

// 8. Configuration d'OpenAPI
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// 9. Activation de CORS (placé avant l'authentification et les endpoints)
app.UseCors("AngularPolicy");

// 10. Redirection HTTPS uniquement en production
if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}

// 11. Activation de l'Authentification et des Autorisations (Rôles)
app.UseAuthentication();
app.UseAuthorization();

// 12. Activation des Controllers
app.MapControllers();

// 13. Démarrage du Backend
await app.RunAsync();
public partial class Program { }
