# FixIt – Smart Problem Reporter

![Angular](https://img.shields.io/badge/Angular-20.3-DD0031?logo=angular&logoColor=white)
![.NET](https://img.shields.io/badge/.NET-10.0-512BD4?logo=dotnet&logoColor=white)
![PostgreSQL](https://img.shields.io/badge/PostgreSQL-17-4169E1?logo=postgresql&logoColor=white)
![EF Core](https://img.shields.io/badge/EF%20Core%20%2B%20Npgsql-10.0-2E8B57)
![JWT Auth](https://img.shields.io/badge/Security-JWT%20%2B%20PBKDF2-DB4B91)

**FixIt – Smart Problem Reporter** est une application web Full Stack de gestion et de suivi d'incidents techniques (*Helpdesk & Issue Tracker*), développée avec **Angular 20** (couche de présentation Web SPA), **ASP.NET Core .NET 10** (couche API REST), **Entity Framework Core (`Npgsql`)** et **PostgreSQL** (couche de persistance relationnelle).

---

## Fiche Technique & Métriques de l'Application

| Caractéristique | Détail |
| :--- | :--- |
| **Nom de l'application** | FixIt – Smart Problem Reporter |
| **Auteur** | Nour Khemissi |
| **Couche de présentation** | Angular 20.3 (TypeScript, Reactive Forms, Guards, HttpInterceptor) |
| **Couche métier & API** | ASP.NET Core Web API (.NET 10.0, C#) |
| **Couche de persistance** | PostgreSQL (`Npgsql.EntityFrameworkCore.PostgreSQL` 10.0) |
| **Outils de build standards** | `dotnet` (Backend .NET) & `npm` / Angular CLI (Frontend) |
| **Nombre de classes** | **40 classes** (28 classes C# Backend + 12 classes TypeScript Frontend) |
| **Nombre de fichiers sources** | **50 fichiers sources** (15 fichiers `.cs`, 21 fichiers `.ts`, 7 `.html`, 7 `.css`) |
| **Volumétrie du code** | **~4 375 lignes de code métier** (`1 778` lignes C#, `1 517` lignes TS, `1 081` lignes HTML) / **6 668 lignes** au total avec CSS |

---

## Architecture du Système

```mermaid
flowchart LR
    subgraph Client ["Couche de Présentation - Angular 20 (Port 4200)"]
        UI["Composants Angular 20\n(HTML / CSS / TypeScript)"]
        Services["Services & HttpInterceptor JWT"]
        UI --> Services
    end

    subgraph Serveur ["Couche Métier - API REST .NET 10 (Port 5012)"]
        Controllers["Controllers REST\n(Auth, Signalements, Utilisateurs, Notifications)"]
        Security["AuthService\n(JWT HS256 & PBKDF2-SHA256)"]
        EFCore["Entity Framework Core 10\n(FixItDbContext + Npgsql)"]
        Controllers --> Security
        Controllers --> EFCore
    end

    subgraph Database ["Couche de Persistance (Port 5432)"]
        PG[("PostgreSQL\nfixit_db")]
    end

    Services <-->|"HTTP / JSON\nAuthorization: Bearer <JWT>"| Controllers
    EFCore <-->|"Requêtes SQL\nparamétrées (Npgsql)"| PG
```

---

## Fonctionnalités Principales

1. **Authentification & Contrôle d'Accès par Rôles (RBAC)** :
   - Hachage cryptographique des mots de passe avec **PBKDF2-SHA256** (`100 000` itérations + sel aléatoire de 16 octets).
   - Authentification *Stateless* par **JWT (JSON Web Token)** signé en `HS256`.
   - 3 rôles distincts : **Demandeur (`User`)**, **Technicien (`Technician`)** et **Administrateur (`Admin`)**.
2. **Cycle de Vie Complet des Signalements (CRUD + Workflow Métier)** :
   - Déclaration d'incident guidée (`Matériel`, `Réseau`, `Logiciel`, `Autre` | Priorité `Basse`, `Moyenne`, `Haute`, `Critique`).
   - Affectation de technicien par l'Administrateur ou prise en charge directe par un Technicien.
   - Suivi des statuts réglementés : `En attente` → `En cours` → `En attente d'information` → `Résolu` → `Fermé` / `Rejeté`.
   - Note de résolution technique et fil de discussion (**Commentaires**) horodaté en temps réel.
3. **Dashboard Dynamique & Recherche Multicritères** :
   - Cartes statistiques calculées en temps réel depuis PostgreSQL et répartition par catégorie.
   - Recherche instantanée et filtres combinables (Catégorie, Priorité, Statut).
4. **Centre de Notifications Internes** :
   - Notifications automatiques à chaque événement clé (création, affectation, évolution du statut, nouveau commentaire, résolution).
5. **Administration des Utilisateurs & Techniciens** :
   - Création de techniciens avec spécialité technique, gestion des rôles et activation/désactivation des comptes.

---

## Structure du Projet

```text
FixIt/
├── FixIt.API/                      # Backend ASP.NET Core (.NET 10)
│   ├── Controllers/                # Endpoints REST (Auth, Signalements, Utilisateurs, Notifications)
│   ├── Data/                       # FixItDbContext & DbSeeder PostgreSQL
│   ├── DTOs/                       # Data Transfer Objects & Validations
│   ├── Models/                     # Entités relationnelles (Utilisateur, Signalement, Commentaire, Notification)
│   ├── Services/                   # AuthService (PBKDF2-SHA256 & JWT HS256)
│   ├── appsettings.json            # Configuration & ConnectionString PostgreSQL
│   └── Program.cs                  # Configuration Npgsql, CORS, Auth & Endpoints
├── fixit-frontend/                 # Frontend Angular 20 (SPA)
│   └── src/app/
│       ├── guards/                 # Protection des routes (authGuard, guestGuard, RBAC)
│       ├── interceptors/           # Injection automatique du header Authorization Bearer
│       ├── pages/                  # Login, Register, Dashboard, NouveauSignalement, DetailSignalement, Utilisateurs
│       └── services/               # AuthService, SignalementService, UtilisateurService, NotificationService
├── DOCUMENTATION_PROJET.md         # Documentation technique et architecturale complète
└── JOURNAL_DEVELOPPEMENT.md        # Journal de développement détaillé étape par étape
```

---

## Installation et Lancement en Local

### Prérequis
- **.NET SDK 10.0**
- **Node.js 22+** et **npm**
- **PostgreSQL 16/17** en écoute sur `localhost:5432`

### 1. Configuration de PostgreSQL (`fixit_db`)
Vérifiez la chaîne de connexion PostgreSQL dans `FixIt.API/appsettings.json` :
```json
"ConnectionStrings": {
  "DefaultConnection": "Host=localhost;Port=5432;Database=fixit_db;Username=postgres;Password=postgres"
}
```
> Au démarrage de l'API, `DbSeeder` crée automatiquement la base `fixit_db` (si l'utilisateur PostgreSQL en a le droit) ainsi que les tables `Utilisateurs`, `Signalements`, `Commentaires` et `Notifications`, puis insère les données initiales.

### 2. Lancer le Backend (.NET 10)
```bash
cd FixIt.API
dotnet restore
dotnet run
```
L'API REST démarre sur `http://localhost:5012`.

### 3. Lancer le Frontend (Angular 20)
```bash
cd fixit-frontend
npm install
npm start
```
L'application web est accessible sur `http://localhost:4200`.

---
---

## Base de données

Base PostgreSQL `fixit_db`, schéma géré par EF Core via `FixItDbContext`
(`FixIt.API/Data/FixItDbContext.cs`) et initialisé au démarrage de l'API par
`DbSeeder.InitialiserAsync` (`FixIt.API/Data/DbSeeder.cs`).

### Tables

#### `Utilisateurs`

| Colonne | Type | Contraintes | Description |
| :--- | :--- | :--- | :--- |
| `Id` | integer | PK, identity | Identifiant |
| `NomComplet` | text | NOT NULL | Nom affiché |
| `Email` | text | NOT NULL, UNIQUE | Identifiant de connexion (index unique `IX_Utilisateurs_Email`) |
| `MotDePasseHash` | text | NOT NULL | Hachage PBKDF2-SHA256 (jamais de mot de passe en clair) |
| `Role` | text | NOT NULL, défaut `User` | `User`, `Technician`, `Admin` |
| `Specialite` | text | NULL | Spécialité (techniciens) |
| `DateInscription` | timestamp | NOT NULL | Date de création du compte |
| `Actif` | boolean | NOT NULL, défaut `true` | Compte activé |

#### `Signalements`

| Colonne | Type | Contraintes | Description |
| :--- | :--- | :--- | :--- |
| `Id` | integer | PK, identity | Identifiant |
| `Titre` | text | NOT NULL | Titre court |
| `Categorie` | text | NOT NULL | `Matériel`, `Réseau`, `Logiciel`, `Autre` |
| `Priorite` | text | NOT NULL | `Critique`, `Haute`, `Moyenne`, `Basse` |
| `Description` | text | NOT NULL | Description détaillée |
| `Statut` | text | NOT NULL, défaut `En attente` | `En attente`, `En cours`, `En attente d'information`, `Résolu`, `Fermé`, `Rejeté` |
| `DateCreation` | timestamp | NOT NULL | Date de déclaration |
| `DateMiseAJour` | timestamp | NULL | Dernière modification |
| `CommentaireResolution` | text | NULL | Note de résolution |
| `CreateurId` | integer | FK → `Utilisateurs.Id`, ON DELETE SET NULL, nullable | Demandeur |
| `TechnicienId` | integer | FK → `Utilisateurs.Id`, ON DELETE SET NULL, nullable | Technicien affecté |

#### `Commentaires`

| Colonne | Type | Contraintes | Description |
| :--- | :--- | :--- | :--- |
| `Id` | integer | PK, identity | Identifiant |
| `Contenu` | text | NOT NULL | Texte du commentaire |
| `DateCreation` | timestamp | NOT NULL | Date |
| `SignalementId` | integer | FK → `Signalements.Id`, ON DELETE CASCADE | Ticket concerné |
| `AuteurId` | integer | FK → `Utilisateurs.Id`, ON DELETE CASCADE | Auteur |

#### `Notifications`

| Colonne | Type | Contraintes | Description |
| :--- | :--- | :--- | :--- |
| `Id` | integer | PK, identity | Identifiant |
| `Message` | text | NOT NULL | Texte de la notification |
| `Type` | text | NOT NULL, défaut `Info` | `Creation`, `Affectation`, `Statut`, `Resolution`, `Commentaire` |
| `EstLue` | boolean | NOT NULL, défaut `false` | État de lecture |
| `DateCreation` | timestamp | NOT NULL | Date d'émission |
| `UtilisateurId` | integer | FK → `Utilisateurs.Id`, ON DELETE CASCADE | Destinataire |
| `SignalementId` | integer | NULL (lien logique, sans FK déclarée dans `FixItDbContext`) | Ticket concerné |

### Relations

- Un **Utilisateur** peut créer plusieurs **Signalements** (`CreateurId`) et en traiter plusieurs (`TechnicienId`) — suppression d'un utilisateur → `SET NULL` sur les signalements.
- Un **Signalement** possède plusieurs **Commentaires** (suppression en cascade).
- Un **Commentaire** appartient à un **Signalement** et a un **Auteur** (suppression en cascade).
- Un **Utilisateur** reçoit plusieurs **Notifications** (suppression en cascade).
- Un **Signalement** est référencé par plusieurs **Notifications** via `SignalementId` (lien logique, sans contrainte FK déclarée dans le contexte).

### Initialisation

Au démarrage (`FixIt.API/Program.cs`, section « Initialisation automatique du schéma »), l'API appelle `DbSeeder.InitialiserAsync(dbContext, authService)` qui :
1. crée les tables si elles n'existent pas (`CREATE TABLE IF NOT EXISTS`),
2. insère les 4 comptes de démonstration (`admin@fixit.com`, `tech@fixit.com`, `sophie.tech@fixit.com`, `user@fixit.com`) et quelques signalements d'exemple.

### Supervision

L'API expose `GET /health` (I6) qui vérifie la connexion PostgreSQL via `AspNetCore.HealthChecks.NpgSql`. Cet endpoint est utilisé par le smoke test post-déploiement (I12).
## Comptes de Démonstration

| Rôle | Email | Mot de passe | Spécialité / Périmètre |
| :--- | :--- | :--- | :--- |
| **Administrateur** | `admin@fixit.com` | `Admin123!` | Supervision & Direction IT |
| **Technicien 1** | `tech@fixit.com` | `Tech123!` | Réseau & Infrastructure |
| **Technicien 2** | `sophie.tech@fixit.com` | `Tech123!` | Matériel & Postes de travail |
| **Demandeur (`User`)** | `user@fixit.com` | `User123!` | Utilisateur déclarant |
