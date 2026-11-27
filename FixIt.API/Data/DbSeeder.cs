using Microsoft.EntityFrameworkCore;
using FixIt.API.Models;
using FixIt.API.Services;

namespace FixIt.API.Data;

public static class DbSeeder
{
    public static async Task InitialiserAsync(FixItDbContext context, AuthService authService)
    {
        // 1. S'assurer que la base et les tables PostgreSQL existent (création automatique si absentes)
        await context.Database.EnsureCreatedAsync();
        await AssurerSchemaPostgresAsync(context);

        // 2. Création des comptes par défaut (Admin, Technicien, Utilisateur) s'ils n'existent pas
        Utilisateur? admin = await context.Utilisateurs.FirstOrDefaultAsync(u => u.Email == "admin@fixit.com");
        if (admin == null)
        {
            admin = new Utilisateur
            {
                NomComplet = "Nadia Benali (Admin)",
                Email = "admin@fixit.com",
                MotDePasseHash = authService.HacherMotDePasse("Admin123!"),
                Role = "Admin",
                Specialite = "Supervision & Direction IT",
                DateInscription = DateTime.Now.AddDays(-30),
                Actif = true
            };
            context.Utilisateurs.Add(admin);
        }

        Utilisateur? tech1 = await context.Utilisateurs.FirstOrDefaultAsync(u => u.Email == "tech@fixit.com");
        if (tech1 == null)
        {
            tech1 = new Utilisateur
            {
                NomComplet = "Karim Mansouri",
                Email = "tech@fixit.com",
                MotDePasseHash = authService.HacherMotDePasse("Tech123!"),
                Role = "Technician",
                Specialite = "Réseau & Infrastructure",
                DateInscription = DateTime.Now.AddDays(-25),
                Actif = true
            };
            context.Utilisateurs.Add(tech1);
        }

        Utilisateur? tech2 = await context.Utilisateurs.FirstOrDefaultAsync(u => u.Email == "sophie.tech@fixit.com");
        if (tech2 == null)
        {
            tech2 = new Utilisateur
            {
                NomComplet = "Sophie Laurent",
                Email = "sophie.tech@fixit.com",
                MotDePasseHash = authService.HacherMotDePasse("Tech123!"),
                Role = "Technician",
                Specialite = "Matériel & Postes de travail",
                DateInscription = DateTime.Now.AddDays(-20),
                Actif = true
            };
            context.Utilisateurs.Add(tech2);
        }

        Utilisateur? user = await context.Utilisateurs.FirstOrDefaultAsync(u => u.Email == "user@fixit.com");
        if (user == null)
        {
            user = new Utilisateur
            {
                NomComplet = "Sarah Etudiante",
                Email = "user@fixit.com",
                MotDePasseHash = authService.HacherMotDePasse("User123!"),
                Role = "User",
                DateInscription = DateTime.Now.AddDays(-15),
                Actif = true
            };
            context.Utilisateurs.Add(user);
        }

        await context.SaveChangesAsync();

        // 3. Rattachement des éventuels signalements sans créateur
        var signalementsOrphelins = await context.Signalements
            .Where(s => s.CreateurId == null)
            .ToListAsync();

        foreach (var sig in signalementsOrphelins)
        {
            sig.CreateurId = user.Id;

            if (sig.Categorie.Equals("reseau", StringComparison.OrdinalIgnoreCase)) sig.Categorie = "Réseau";
            if (sig.Categorie.Equals("materiel", StringComparison.OrdinalIgnoreCase)) sig.Categorie = "Matériel";
            if (sig.Categorie.Equals("logiciel", StringComparison.OrdinalIgnoreCase)) sig.Categorie = "Logiciel";
            if (sig.Categorie.Equals("autre", StringComparison.OrdinalIgnoreCase)) sig.Categorie = "Autre";

            if (sig.Priorite.Equals("haute", StringComparison.OrdinalIgnoreCase)) sig.Priorite = "Haute";
            if (sig.Priorite.Equals("moyenne", StringComparison.OrdinalIgnoreCase)) sig.Priorite = "Moyenne";
            if (sig.Priorite.Equals("basse", StringComparison.OrdinalIgnoreCase)) sig.Priorite = "Basse";
        }

        await context.SaveChangesAsync();

        // 4. Ajout de signalements réalistes de démonstration si la base PostgreSQL en contient moins de 4
        int totalSignalements = await context.Signalements.CountAsync();
        if (totalSignalements < 4)
        {
            var s1 = new Signalement
            {
                Titre = "Vidéoprojecteur salle B12 ne s'allume plus",
                Categorie = "Matériel",
                Priorite = "Haute",
                Description = "Le projecteur plafond clignote en orange et refuse d'afficher le signal HDMI lors des présentations.",
                Statut = "En cours",
                CreateurId = user.Id,
                TechnicienId = tech2.Id,
                DateCreation = DateTime.Now.AddDays(-3),
                DateMiseAJour = DateTime.Now.AddDays(-2)
            };

            var s2 = new Signalement
            {
                Titre = "Coupures fréquentes du Wi-Fi au 2ème étage",
                Categorie = "Réseau",
                Priorite = "Moyenne",
                Description = "Le réseau EduCampus déconnecte toutes les 10 minutes dans les salles de TP informatique.",
                Statut = "Résolu",
                CommentaireResolution = "Borne Wi-Fi n°4 redémarrée et canal radio optimisé.",
                CreateurId = user.Id,
                TechnicienId = tech1.Id,
                DateCreation = DateTime.Now.AddDays(-5),
                DateMiseAJour = DateTime.Now.AddDays(-1)
            };

            var s3 = new Signalement
            {
                Titre = "Licence MATLAB expirée sur les postes du labo C04",
                Categorie = "Logiciel",
                Priorite = "Haute",
                Description = "Impossible de lancer MATLAB pour le TP de traitement du signal : erreur de serveur de licences.",
                Statut = "En attente",
                CreateurId = user.Id,
                DateCreation = DateTime.Now.AddHours(-6)
            };

            var s4 = new Signalement
            {
                Titre = "Imprimante réseau Administration bloquée (bourrage papier)",
                Categorie = "Matériel",
                Priorite = "Basse",
                Description = "L'imprimante HP LaserJet du secrétariat affiche le code erreur E04 depuis ce matin.",
                Statut = "En attente",
                CreateurId = user.Id,
                DateCreation = DateTime.Now.AddHours(-2)
            };

            context.Signalements.AddRange(s1, s2, s3, s4);
            await context.SaveChangesAsync();

            context.Commentaires.Add(new Commentaire
            {
                SignalementId = s1.Id,
                AuteurId = tech2.Id,
                Contenu = "J'ai commandé une nouvelle lampe de rechange, intervention prévue demain matin.",
                DateCreation = DateTime.Now.AddDays(-1)
            });

            context.Notifications.AddRange(
                new Notification
                {
                    UtilisateurId = user.Id,
                    SignalementId = s1.Id,
                    Message = $"Votre signalement « {s1.Titre} » a été pris en charge par {tech2.NomComplet}.",
                    Type = "Statut",
                    DateCreation = DateTime.Now.AddDays(-2)
                },
                new Notification
                {
                    UtilisateurId = user.Id,
                    SignalementId = s2.Id,
                    Message = $"Votre signalement « {s2.Titre} » a été marqué comme Résolu.",
                    Type = "Resolution",
                    DateCreation = DateTime.Now.AddDays(-1)
                },
                new Notification
                {
                    UtilisateurId = tech2.Id,
                    SignalementId = s1.Id,
                    Message = $"Le signalement « {s1.Titre} » vous a été attribué.",
                    Type = "Affectation",
                    DateCreation = DateTime.Now.AddDays(-2)
                }
            );

            await context.SaveChangesAsync();
        }
    }

    private static async Task AssurerSchemaPostgresAsync(FixItDbContext context)
    {
        // Création idempotente en syntaxe PostgreSQL native (SERIAL, BOOLEAN, TIMESTAMP)
        await context.Database.ExecuteSqlRawAsync(@"
            CREATE TABLE IF NOT EXISTS ""Utilisateurs"" (
                ""Id"" SERIAL PRIMARY KEY,
                ""NomComplet"" TEXT NOT NULL,
                ""Email"" TEXT NOT NULL,
                ""MotDePasseHash"" TEXT NOT NULL,
                ""Role"" TEXT NOT NULL,
                ""Specialite"" TEXT NULL,
                ""DateInscription"" TIMESTAMP NOT NULL,
                ""Actif"" BOOLEAN NOT NULL DEFAULT TRUE
            );
            CREATE UNIQUE INDEX IF NOT EXISTS ""IX_Utilisateurs_Email"" ON ""Utilisateurs"" (""Email"");

            CREATE TABLE IF NOT EXISTS ""Signalements"" (
                ""Id"" SERIAL PRIMARY KEY,
                ""Titre"" TEXT NOT NULL,
                ""Categorie"" TEXT NOT NULL,
                ""Priorite"" TEXT NOT NULL,
                ""Description"" TEXT NOT NULL,
                ""Statut"" TEXT NOT NULL,
                ""DateCreation"" TIMESTAMP NOT NULL,
                ""DateMiseAJour"" TIMESTAMP NULL,
                ""CommentaireResolution"" TEXT NULL,
                ""CreateurId"" INTEGER NULL REFERENCES ""Utilisateurs"" (""Id"") ON DELETE SET NULL,
                ""TechnicienId"" INTEGER NULL REFERENCES ""Utilisateurs"" (""Id"") ON DELETE SET NULL
            );

            CREATE TABLE IF NOT EXISTS ""Commentaires"" (
                ""Id"" SERIAL PRIMARY KEY,
                ""Contenu"" TEXT NOT NULL,
                ""DateCreation"" TIMESTAMP NOT NULL,
                ""SignalementId"" INTEGER NOT NULL REFERENCES ""Signalements"" (""Id"") ON DELETE CASCADE,
                ""AuteurId"" INTEGER NOT NULL REFERENCES ""Utilisateurs"" (""Id"") ON DELETE CASCADE
            );

            CREATE TABLE IF NOT EXISTS ""Notifications"" (
                ""Id"" SERIAL PRIMARY KEY,
                ""Message"" TEXT NOT NULL,
                ""Type"" TEXT NOT NULL,
                ""EstLue"" BOOLEAN NOT NULL DEFAULT FALSE,
                ""DateCreation"" TIMESTAMP NOT NULL,
                ""UtilisateurId"" INTEGER NOT NULL REFERENCES ""Utilisateurs"" (""Id"") ON DELETE CASCADE,
                ""SignalementId"" INTEGER NULL
            );

            ALTER TABLE ""Signalements"" ADD COLUMN IF NOT EXISTS ""DateMiseAJour"" TIMESTAMP NULL;
            ALTER TABLE ""Signalements"" ADD COLUMN IF NOT EXISTS ""CommentaireResolution"" TEXT NULL;
            ALTER TABLE ""Signalements"" ADD COLUMN IF NOT EXISTS ""CreateurId"" INTEGER NULL;
            ALTER TABLE ""Signalements"" ADD COLUMN IF NOT EXISTS ""TechnicienId"" INTEGER NULL;
        ");
    }
}
