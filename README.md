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

La chaîne de connexion à PostgreSQL et la clé de signature des jetons ne sont pas dans le dépôt. Elles se définissent avec `dotnet user-secrets` (voir « Lancer l'API en local ») ou par variables d'environnement.

> Au démarrage de l'API, `DbSeeder` crée automatiquement la base `fixit_db` (si l'utilisateur PostgreSQL en a le droit) ainsi que les tables `Utilisateurs`, `Signalements`, `Commentaires` et `Notifications`, puis insère les données initiales.

### Lancer l'API en local (configuration des secrets)

L'API refuse de démarrer sans clé de signature des jetons (`Jwt:Key`, 32 caractères minimum) ni chaîne de connexion. Ces valeurs restent hors du dépôt. Une seule fois par poste, depuis la racine du dépôt :

1. Générer une clé aléatoire et l'enregistrer :

   ```powershell
   $b = New-Object byte[] 48
   [Security.Cryptography.RandomNumberGenerator]::Create().GetBytes($b)
   dotnet user-secrets set "Jwt:Key" ([Convert]::ToBase64String($b)) --project FixIt.API
   ```

2. Enregistrer la chaîne de connexion PostgreSQL (remplacer `<utilisateur>`, `<mot de passe>` et `<base>` par les vôtres) :

   ```powershell
   dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Port=5432;Database=<base>;Username=<utilisateur>;Password=<mot de passe>" --project FixIt.API
   ```

3. Vérifier les noms enregistrés (sans afficher les valeurs) :

   ```powershell
   dotnet user-secrets list --project FixIt.API | ForEach-Object { ($_ -split ' = ')[0] }
   ```

4. Lancer l'API :

   ```powershell
   dotnet run --project FixIt.API
   ```

Pour Docker, voir `.env.example` : copier en `.env` et renseigner les valeurs.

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
## Lancer avec Docker Compose

L'application complète (API + PostgreSQL) démarre avec Docker Compose, sans installation locale de .NET ni de PostgreSQL. Seul Docker Desktop est nécessaire.

### Prérequis

- Docker Desktop lancé (Docker 29+ avec Compose v2)

### Configuration

Copier le modèle `.env.example` en `.env` à la racine, puis renseigner les valeurs :

```powershell
Copy-Item .env.example .env
```

Variables attendues :

| Variable | Rôle | Obligatoire |
|---|---|---|
| `POSTGRES_DB` | Nom de la base créée par PostgreSQL (ex. `fixit_db`) | oui |
| `POSTGRES_USER` | Utilisateur PostgreSQL (ex. `fixit`) | oui |
| `POSTGRES_PASSWORD` | Mot de passe de cet utilisateur (mot de passe fort) | oui |
| `Jwt__Key` | Clé de signature des jetons JWT, 32 caractères minimum | oui |
| `ConnectionStrings__DefaultConnection` | Chaîne de connexion complète, avec `Host=db` (nom du service Compose, pas `localhost`) | oui |

Aucune valeur réelle n'est versionnée : `.env` est ignoré par Git (`.gitignore`).

### Démarrer

```powershell
docker compose up --build -d
```

- L'API écoute sur `http://localhost:8080` (port hôte 8080 → conteneur 5012).
- PostgreSQL écoute sur `localhost:5433` (port hôte 5433 → conteneur 5432 ; 5432 reste libre pour un PostgreSQL local).
- L'ordre de démarrage est géré : l'API attend que la base soit `healthy`.

Vérifier :

```powershell
docker compose ps
Invoke-WebRequest http://localhost:8080/health | Select-Object StatusCode
```

Attendu : les deux services `healthy`, `StatusCode` 200.

### Arrêter

```powershell
docker compose down
```

Le volume `pgdata` est conservé : les données de la base survivent. Pour repartir d'une base vierge :

```powershell
docker compose down -v
```

⚠️ `-v` supprime le volume, donc toutes les données. À réserver au développement.

### Verrou de configuration

L'API refuse de démarrer si `Jwt__Key` ou `ConnectionStrings__DefaultConnection` manquent. Le `compose.yaml` déclare chaque variable en `${VARIABLE:?message}` : si le `.env` est incomplet, `docker compose up` échoue avec un message clair avant même de créer un conteneur.

### Taille de l'image

L'image de l'API est construite en multi-stage : `sdk:10.0.404` pour compiler, `aspnet:10.0.15` pour exécuter, utilisateur `app` (non-root). Voir `docs/mesures/intermediaire/i10-taille-image.md` (mesure avant / après : 1,79 GB → 371 MB, soit −79 %).

### Environnements (I11)

Le `compose.yaml` est le socle commun (aucun port publié, aucune valeur propre à un environnement). Deux fichiers le spécialisent :

| Environnement | Fichier | Comment lancer |
|---|---|---|
| Développement | `compose.override.yaml` (chargé automatiquement) | `docker compose up --build -d` |
| Staging | `compose.staging.yaml` (à appeler explicitement) | `docker compose --env-file .env.staging -f compose.yaml -f compose.staging.yaml up -d --no-build` |

- **Développement** : construit l'image localement, publie `5433:5432` (base) et `8080:5012` (API) pour le travail local.
- **Staging** : tire l'image du registre (`IMAGE_NAME:IMAGE_TAG`), ne publie **pas** le port de la base, `ASPNETCORE_ENVIRONMENT=Staging`. Le fichier `.env.staging` (jamais commité) fournit les valeurs ; le modèle est `.env.staging.example`.

Le staging utilise l'image publiée sur GHCR par la CI (I12), tirée via la variable `API_IMAGE_TAG` (le nom du dépôt `ghcr.io/55-alt/fixit-api` est figé dans `compose.staging.yaml`). Pour un test local avant I12, construire l'image avec le tag attendu : `docker build -t ghcr.io/55-alt/fixit-api:staging-local .` puis lancer la commande de staging **sans** `--pull always`.

⚠️ **Volume partagé en local** : dev et staging utilisent le même nom de projet Compose (déduit du dossier), donc le même volume `pgdata`. Si tu changes `POSTGRES_PASSWORD` entre les deux, il faut `down -v` avant de relancer (PostgreSQL n'applique `POSTGRES_PASSWORD` qu'à la première initialisation). Pour séparer proprement les volumes : `docker compose -p fixit-staging --env-file .env.staging -f compose.yaml -f compose.staging.yaml up -d`.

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
## Fiabilité et Efficacité — Tests, Couverture, Supervision & CD

> Section maintenue par **Raja** — tâches `I2`, `I14`, `I15`, `I5`, `I6`, `I12`, `C2`, `C5`, `C7`, `C8`.

### Tests automatisés

Le projet de test `FixIt.API.Tests` (xUnit + Coverlet) couvre la logique métier des contrôleurs et des services, ainsi que le câblage HTTP avec une base PostgreSQL réelle (Testcontainers).

```powershell
dotnet test FixIt.API.Tests --settings FixIt.API.Tests/coverlet.runsettings --collect:"XPlat Code Coverage"
```

Résultats sur `v1-final` :
- **133 tests verts** (unitaires + intégration PostgreSQL)
- **98,15 %** de couverture lignes
- **92,99 %** de couverture branches
- Périmètre mesuré : `Controllers` + `Services` (défini dans `coverlet.runsettings` ; migrations, `DbSeeder` et `Program.cs` exclus)

Les 3 tests d'intégration (`FixIt.API.Tests/Integration/`) démarrent un conteneur PostgreSQL éphémère via Testcontainers et valident `/health` et le parcours métier complet (création → persistance → lecture → notification). Docker Desktop doit être lancé pour ces tests.

#### Couverture bloquante en CI

Le job `tests` du pipeline CI (`.github/workflows/ci.yml`) échoue si la couverture de lignes tombe sous **60 %** (seuil du contrat de qualité). Le contrôle parse le premier `<Summary>` du fichier `coverage.opencover.xml` produit par Coverlet.

### Supervision : endpoint `/health`

`GET /health` (implémenté en `I6`) vérifie la connexion PostgreSQL via `AspNetCore.HealthChecks.NpgSql` :
- `200 Healthy` si PostgreSQL est joignable
- `503 Unhealthy` sinon

L'endpoint est anonyme (pas d'authentification requise) et utilisé par :
- le healthcheck Docker Compose du service `api` (`compose.yaml`, toutes les 10 s)
- le smoke test post-déploiement du pipeline CD (voir ci-dessous)

Test rapide en local (Docker Compose) :

```powershell
docker compose up --build -d
Invoke-WebRequest http://localhost:8080/health | Select-Object StatusCode
```

### Déploiement continu (CD)

Le pipeline `.github/workflows/cd.yml` s'exécute sur chaque push vers `develop` :
1. **Build et push de l'image** : image multi-stage (`Dockerfile`, `I10`) publiée sur GitHub Container Registry (`ghcr.io/55-alt/fixit-api`), taguée avec le SHA du commit et `latest`.
2. **Déploiement staging** : `scripts/deploy.sh` tire l'image publiée et déploie la pile via Docker Compose (`compose.yaml` + `compose.staging.yaml`).
3. **Smoke test bloquant** : le pipeline interroge `GET /health` (retry 15×3 s) et échoue si la réponse n'est pas `Healthy`.

### Métriques orientées objet et refactoring

Le refactoring `I5` a réduit la complexité cyclomatique de `SignalementsController` sans changer le comportement (couvert par les 133 tests) :

| Méthode | CCN v0 | CCN v1 | Seuil |
| :--- | :---: | :---: | :---: |
| `ChangerStatut` | 16 | 4 | < 10 |
| `GetSignalements` | 15 | 1 | < 10 |
| `AffecterTechnicien` | 13 | 7 | < 10 |
| `AjouterCommentaire` | 12 | 5 | < 10 |

Lizard sur `SignalementsController.cs` ne signale plus aucun avertissement (CCN < 10 sur toutes les méthodes). Deux avertissements Lizard C# résiduels subsistent, hors périmètre du contrat : `DbSeeder.InitialiserAsync` (CCN 17, initialisation exécutée une fois) et `AuthService.ValiderTokenJwt` (CCN 10, à la limite exacte).

## Comptes de Démonstration

| Rôle | Email | Mot de passe | Spécialité / Périmètre |
| :--- | :--- | :--- | :--- |
| **Administrateur** | `admin@fixit.com` | `Admin123!` | Supervision & Direction IT |
| **Technicien 1** | `tech@fixit.com` | `Tech123!` | Réseau & Infrastructure |
| **Technicien 2** | `sophie.tech@fixit.com` | `Tech123!` | Matériel & Postes de travail |
| **Demandeur (`User`)** | `user@fixit.com` | `User123!` | Utilisateur déclarant |


## Intégration Continue (CI) & Quality Gate

> Section maintenue par **Nour Khemissi** (Maintenabilité, Efficience, CI & Quality Gate — tâches `I3`, `M10`, `C1`, `C8`).

Le dépôt intègre un pipeline d'Intégration Continue GitHub Actions (`.github/workflows/ci.yml`) déclenché automatiquement sur chaque `push` et `pull_request` vers `develop` et `main` :

1. **Build :** compilation du backend (`FixIt.API`, .NET 10) et du frontend (`fixit-frontend`, Angular 20).
2. **Tests automatisés & Couverture :** exécution automatique de `FixIt.API.Tests` (xUnit) avec génération du rapport de couverture OpenCover (Coverlet).
3. **Analyse statique SonarCloud (ISO/IEC 5055) :** scan complet C# / TypeScript / HTML / CSS avec exclusions de couverture sur les fichiers techniques (`Program.cs`, `DbSeeder.cs`, `Migrations`) et attente du verdict (`sonar.qualitygate.wait=true`).
4. **Publication des artefacts :** génération des livrables compilés (`fixit-api-release` et `fixit-frontend-dist`).

### Quality Gate bloquant

Les branches **`develop`** et **`main`** sont protégées (GitHub *Branch protection rules*) : toute modification doit passer par une Pull Request et valider **4 contrôles obligatoires (`Required`)** avant le Merge :
- `1. Build (Backend .NET 10 & Frontend Angular 20)`
- `2. Tests automatisés & Couverture`
- `3. Analyse statique SonarCloud (ISO 5055)`
- `SonarCloud Code Analysis` (Quality Gate officiel **`Sonar way`** : Note A en Maintenabilité/Fiabilité/Sécurité, duplication < 3 %, couverture sur le nouveau code ≥ 80 %)

- **Tableau de bord SonarCloud :** https://sonarcloud.io/project/overview?id=55-alt_FixIt-PostgreSQL

### Commandes locales de vérification

```bash
# Lancer la suite de tests backend (.NET 10 / xUnit)
dotnet test FixIt.API.Tests/FixIt.API.Tests.csproj

# Rejouer l'analyse SonarCloud sur un tag donné (ex: v0-baseline ou v1-final)
SONAR_TOKEN=<votre_token> scripts/mesure-sonar.sh v0-baseline v0
```

## Performance Frontend, Accessibilité & IaC

> Section maintenue par Takoua — tâches `M7`, `M9`, `I7`, `I13`, `C5`, `C6`, `C7`.

### Optimisation et qualité frontend

Le frontend Angular a été optimisé selon les indicateurs Lighthouse et les critères d'accessibilité :

| Indicateur | Avant | Après | Cible |
|---|---:|---:|---:|
| Performance minimale | 77 | 96 | ≥ 80 |
| Accessibilité minimale | 81 | 93 | ≥ 90 |
| Total Blocking Time maximal | 1 076 ms | 222 ms | ≤ 400 ms |
| Bundle JavaScript initial | 440,53 kB | 297,77 kB | ≤ 445 kB |

Le chargement initial du JavaScript a été réduit d'environ 32,4 % grâce notamment au lazy loading. Les améliorations d'accessibilité comprennent la structuration sémantique, les libellés accessibles, les contrastes et la hiérarchie des titres.

Les mesures finales ont été réalisées sur six pages, avec trois exécutions par page et utilisation des médianes.

### Tests frontend

La suite de tests Angular a été exécutée avec succès : **14 tests réussis sur 14**, couvrant notamment les guards et les interceptors d'authentification.

Commande :

```powershell
cd fixit-frontend
npm test -- --watch=false
```

### Infrastructure as Code

L'environnement local repose sur Docker Compose et comprend une API ASP.NET Core, une base PostgreSQL avec volume persistant, des variables d'environnement et des healthchecks.

La configuration a été vérifiée avec `docker compose config -q`. Les conteneurs ont été démarrés et contrôlés : l'API et PostgreSQL étaient healthy et l'endpoint `/health` a retourné HTTP 200.

La reconstruction sur un poste vierge et le déploiement staging restent à valider.

### Limites du contrôle qualité

La nouvelle collecte SUS sur staging auprès d'au moins cinq répondants reste en attente. Les seuils Lighthouse sont documentés dans le script de mesure, mais ne sont pas encore appliqués comme contrôles bloquants dans la CI.

Documentation complémentaire : [Tableau de bord qualité](docs/tableau-de-bord.md), [Plan d'action Takoua](docs/analyse/plan-action-takoua.md) et [Rapport final](docs/rapport/rapport-final-fixit.md).

---

## Sécurité & DevSecOps

> Section maintenue par **Youssef** (Sécurité, Liberté vis-à-vis du risque : tâches `I8`, `I9`, `M9`, `C5`, `C8`). Docker (`I10`, `I11`) : voir [Lancer avec Docker Compose](#lancer-avec-docker-compose).

### Secrets et mots de passe

Aucune valeur de secret n'est versionnée : la clé JWT et la chaîne de connexion sont lues depuis la configuration externe, et l'API refuse de démarrer sans elles (voir [Lancer l'API en local](#lancer-lapi-en-local-configuration-des-secrets)). En CI/CD, les identifiants sont dans **GitHub Secrets**. Le backend impose 8 caractères minimum, une lettre et un chiffre, et refuse les mots de passe courants (9 tests xUnit).

### Contrôles de sécurité automatiques

`.github/workflows/security.yml` s'exécute sur chaque `push` et `pull_request` vers `develop` et `main` :

| Contrôle | Outil | Seuil |
|---|---|---|
| Secrets | Gitleaks (règles du projet, fichiers courants) | 0 détection |
| Dépendances .NET | `dotnet list package --vulnerable` | 0 vulnérabilité |
| Dépendances npm | `npm audit --audit-level=high --omit=dev` | 0 critique ou haute |
| Image Docker | Trivy (`CRITICAL,HIGH`, correctif disponible) | 0 vulnérabilité |

Le seuil du contrat (§3.3) porte sur le livrable ; les failles des outils de développement npm sont suivies à titre d'indicateur.

### Rejouer la mesure de sécurité

L'image `infra/analyse/Dockerfile` regroupe les outils à versions figées. Depuis la racine du dépôt :

```powershell
docker compose -f compose.analyse.yaml run --rm analyse scripts/mesure-securite/mesure-securite.sh v0-baseline test
```

Les rapports sont écrits dans `docs/mesures/<label>/securite/`. Résultats avant/après et alertes hors livrable : [Tableau de bord](docs/tableau-de-bord.md). Un résultat à 0 ne prouve pas l'absence de faille (aucun test d'intrusion).
