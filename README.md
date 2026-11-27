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

## Comptes de Démonstration

| Rôle | Email | Mot de passe | Spécialité / Périmètre |
| :--- | :--- | :--- | :--- |
| **Administrateur** | `admin@fixit.com` | `Admin123!` | Supervision & Direction IT |
| **Technicien 1** | `tech@fixit.com` | `Tech123!` | Réseau & Infrastructure |
| **Technicien 2** | `sophie.tech@fixit.com` | `Tech123!` | Matériel & Postes de travail |
| **Demandeur (`User`)** | `user@fixit.com` | `User123!` | Utilisateur déclarant |
