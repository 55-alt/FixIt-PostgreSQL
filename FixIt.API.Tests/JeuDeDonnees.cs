using System.Security.Claims;
using FixIt.API.Controllers;
using FixIt.API.Data;
using FixIt.API.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FixIt.API.DTOs;
using FixIt.API.Services;

namespace FixIt.API.Tests;

/// <summary>
/// Utilitaires partagés par les tests de SignalementsController :
/// base de données en mémoire isolée par test, utilisateurs et signalement de départ,
/// contrôleur doté d'une identité (rôle et identifiant lus depuis les claims, comme avec un jeton JWT).
/// </summary>
public static class JeuDeDonnees
{
    public const int IdDemandeur = 1;
    public const int IdTechnicien = 2;
    public const int IdAutreTechnicien = 3;
    public const int IdAdmin = 4;
    public const int IdSignalement = 10;

    public static FixItDbContext CreerContexte()
    {
        var options = new DbContextOptionsBuilder<FixItDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new FixItDbContext(options);
    }

    public static void AjouterUtilisateurs(FixItDbContext contexte)
    {
        contexte.Utilisateurs.AddRange(
            new Utilisateur { Id = IdDemandeur, Email = "demandeur@test.local", NomComplet = "Demandeur Test", Role = "User", MotDePasseHash = "hash" },
            new Utilisateur { Id = IdTechnicien, Email = "tech1@test.local", NomComplet = "Technicien Un", Role = "Technician", MotDePasseHash = "hash" },
            new Utilisateur { Id = IdAutreTechnicien, Email = "tech2@test.local", NomComplet = "Technicien Deux", Role = "Technician", MotDePasseHash = "hash" },
            new Utilisateur { Id = IdAdmin, Email = "admin@test.local", NomComplet = "Admin Test", Role = "Admin", MotDePasseHash = "hash" });
        contexte.SaveChanges();
    }

    public static Signalement AjouterSignalement(
        FixItDbContext contexte,
        string statut = "En attente",
        int? createurId = IdDemandeur,
        int? technicienId = null)
    {
        var signalement = new Signalement
        {
            Id = IdSignalement,
            Titre = "Le PC ne démarre plus",
            Categorie = "Matériel",
            Priorite = "Haute",
            Description = "Écran noir au démarrage",
            Statut = statut,
            CreateurId = createurId,
            TechnicienId = technicienId
        };
        contexte.Signalements.Add(signalement);
        contexte.SaveChanges();
        return signalement;
    }

    /// <summary>Crée le contrôleur avec une identité ; userId null simule une requête sans jeton.</summary>
    public static SignalementsController CreerControleur(FixItDbContext contexte, int? userId, string role, string nom = "Testeur")
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.Role, role),
            new(ClaimTypes.Name, nom)
        };
        if (userId.HasValue)
        {
            claims.Add(new Claim(ClaimTypes.NameIdentifier, userId.Value.ToString()));
        }

        var utilisateur = new ClaimsPrincipal(new ClaimsIdentity(claims, "Test"));
        var service = new SignalementService(contexte, new NotificationService(contexte));
        return new SignalementsController(service)
        {
            ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext { User = utilisateur }
            }
        };
    }
    public static SignalementCreateDto DtoCreation(
    string titre = "Nouveau ticket",
    string categorie = "Matériel",
    string priorite = "Haute",
    string description = "Description du problème") =>
    new()
    {
        Titre = titre,
        Categorie = categorie,
        Priorite = priorite,
        Description = description
    };
}
