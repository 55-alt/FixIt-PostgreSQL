using Microsoft.EntityFrameworkCore;
using FixIt.API.Models;

namespace FixIt.API.Data;

public class FixItDbContext : DbContext
{
    public FixItDbContext(DbContextOptions<FixItDbContext> options)
        : base(options)
    {
    }

    public DbSet<Signalement> Signalements { get; set; } = null!;
    public DbSet<Utilisateur> Utilisateurs { get; set; } = null!;
    public DbSet<Commentaire> Commentaires { get; set; } = null!;
    public DbSet<Notification> Notifications { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Unicité de l'adresse email d'un utilisateur
        modelBuilder.Entity<Utilisateur>()
            .HasIndex(u => u.Email)
            .IsUnique();

        // Relation Signalement -> Créateur (Utilisateur)
        modelBuilder.Entity<Signalement>()
            .HasOne(s => s.Createur)
            .WithMany()
            .HasForeignKey(s => s.CreateurId)
            .OnDelete(DeleteBehavior.SetNull);

        // Relation Signalement -> Technicien affecté (Utilisateur)
        modelBuilder.Entity<Signalement>()
            .HasOne(s => s.Technicien)
            .WithMany()
            .HasForeignKey(s => s.TechnicienId)
            .OnDelete(DeleteBehavior.SetNull);

        // Relation Commentaire -> Signalement
        modelBuilder.Entity<Commentaire>()
            .HasOne(c => c.Signalement)
            .WithMany(s => s.Commentaires)
            .HasForeignKey(c => c.SignalementId)
            .OnDelete(DeleteBehavior.Cascade);

        // Relation Commentaire -> Auteur (Utilisateur)
        modelBuilder.Entity<Commentaire>()
            .HasOne(c => c.Auteur)
            .WithMany()
            .HasForeignKey(c => c.AuteurId)
            .OnDelete(DeleteBehavior.Cascade);

        // Relation Notification -> Destinataire (Utilisateur)
        modelBuilder.Entity<Notification>()
            .HasOne(n => n.Utilisateur)
            .WithMany()
            .HasForeignKey(n => n.UtilisateurId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
