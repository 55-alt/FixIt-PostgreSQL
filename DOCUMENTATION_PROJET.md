# DOCUMENTATION COMPLÃˆTE DU PROJET : FIXIT â€“ SMART PROBLEM REPORTER

> **Document pÃ©dagogique et technique de rÃ©fÃ©rence**  
> **Projet** : FixIt â€“ Smart Problem Reporter  
> **Architecture** : Full Stack (Angular 20 + ASP.NET Core .NET 10 + Entity Framework Core + PostgreSQL)  
> **Objectif de ce document** : Comprendre et savoir expliquer chaque aspect du projet de A Ã  Z devant un jury d'ingÃ©nierie logicielle.

---

## TABLE DES MATIÃˆRES

1. [PrÃ©sentation gÃ©nÃ©rale de FixIt](#1-prÃ©sentation-gÃ©nÃ©rale-de-fixit)
2. [Objectif de l'application](#2-objectif-de-lapplication)
3. [ProblÃ©matique rÃ©solue](#3-problÃ©matique-rÃ©solue)
4. [Les utilisateurs ciblÃ©s et leurs rÃ´les](#4-les-utilisateurs-ciblÃ©s-et-leurs-rÃ´les)
5. [Les fonctionnalitÃ©s dÃ©taillÃ©es](#5-les-fonctionnalitÃ©s-dÃ©taillÃ©es)
6. [Les technologies utilisÃ©es et leur rÃ´le](#6-les-technologies-utilisÃ©es-et-leur-rÃ´le)
7. [Architecture gÃ©nÃ©rale du systÃ¨me (Full Stack)](#7-architecture-gÃ©nÃ©rale-du-systÃ¨me-full-stack)
8. [Architecture Frontend (Angular 20)](#8-architecture-frontend-angular-20)
9. [Architecture Backend (ASP.NET Core .NET 10)](#9-architecture-backend-aspnet-core-net-10)
10. [Fonctionnement de l'API REST et parcours d'une donnÃ©e](#10-fonctionnement-de-lapi-rest-et-parcours-dune-donnÃ©e)
11. [Fonctionnement de la base de donnÃ©es PostgreSQL et d'EF Core](#11-fonctionnement-de-la-base-de-donnÃ©es-PostgreSQL-et-def-core)
12. [ModÃ¨le de donnÃ©es et relations entre les entitÃ©s](#12-modÃ¨le-de-donnÃ©es-et-relations-entre-les-entitÃ©s)
13. [Authentification, SÃ©curitÃ© des mots de passe et Autorisations (RBAC)](#13-authentification-sÃ©curitÃ©-des-mots-de-passe-et-autorisations-rbac)
14. [Fonctionnement dÃ©taillÃ© des fonctionnalitÃ©s principales](#14-fonctionnement-dÃ©taillÃ©-des-fonctionnalitÃ©s-principales)
15. [Installation et lancement du projet](#15-installation-et-lancement-du-projet)
16. [Tests rÃ©alisÃ©s et validation](#16-tests-rÃ©alisÃ©s-et-validation)
17. [SÃ©curitÃ© de l'application](#17-sÃ©curitÃ©-de-lapplication)
18. [Limites actuelles et perspectives d'Ã©volution](#18-limites-actuelles-et-perspectives-dÃ©volution)

---

## 1. PrÃ©sentation gÃ©nÃ©rale de FixIt

**FixIt â€“ Smart Problem Reporter** est une application web Full Stack moderne de gestion et de suivi d'incidents techniques (souvent appelÃ©e *Helpdesk* ou *Issue Tracker* en entreprise).

ConÃ§ue avec une identitÃ© visuelle claire, ergonomique et moderne (dominante rose poudrÃ© `#DB4B91` / `#FFF7FA`), elle permet de centraliser dans un seul outil toutes les pannes et demandes d'assistance informatique ou matÃ©rielle d'une organisation (Ã©cole d'ingÃ©nieurs, entreprise, campus, administration).

---

## 2. Objectif de l'application

L'objectif principal de FixIt est de **structurer le cycle de vie complet d'un problÃ¨me technique**, depuis sa dÃ©tection par un utilisateur jusqu'Ã  sa rÃ©solution finale par un technicien et sa clÃ´ture :

1. **DÃ©clarer facilement** un incident grÃ¢ce Ã  un formulaire intuitif et guidÃ©.
2. **Classifier et prioriser** les demandes (MatÃ©riel, RÃ©seau, Logiciel, Autre ; PrioritÃ© Basse, Moyenne, Haute, Critique).
3. **Attribuer** chaque problÃ¨me au bon technicien compÃ©tent.
4. **Suivre l'avancement** en temps rÃ©el grÃ¢ce Ã  un systÃ¨me de statuts rÃ©glementÃ©s et de notifications.
5. **Mesurer la performance** de la maintenance grÃ¢ce Ã  des tableaux de bord (Dashboards) alimentÃ©s par de vraies statistiques issues de la base de donnÃ©es.

---

## 3. ProblÃ©matique rÃ©solue

Dans beaucoup de structures, lorsqu'un Ã©quipement tombe en panne (ex. : *Â« Le vidÃ©oprojecteur de la salle B12 ne s'allume plus Â»* ou *Â« Le Wi-Fi coupe au 2Ã¨me Ã©tage Â»*) :
- Les signalements se font par e-mail, dans les couloirs ou sur papier.
- Les informations sont incomplÃ¨tes (pas de catÃ©gorie, pas de niveau d'urgence).
- Le demandeur ne sait jamais si sa demande a Ã©tÃ© vue ou quand elle sera traitÃ©e (*effet boÃ®te noire*).
- Les techniciens reÃ§oivent des demandes en doublon et ne savent pas qui s'occupe de quoi.
- La direction (Administrateur) n'a aucune statistique sur les pannes rÃ©currentes.

**FixIt rÃ©sout cette problÃ©matique** en instaurant un canal unique, traÃ§able, sÃ©curisÃ© par rÃ´les, oÃ¹ chaque action laisse une trace et notifie les personnes concernÃ©es.

---

## 4. Les utilisateurs ciblÃ©s et leurs rÃ´les

L'application repose sur un contrÃ´le d'accÃ¨s basÃ© sur les rÃ´les (**RBAC â€“ Role-Based Access Control**) avec **3 profils distincts** :

| RÃ´le | Code en base | ResponsabilitÃ©s principales dans FixIt |
| :--- | :--- | :--- |
| **Utilisateur / Demandeur** | `User` | CrÃ©e un compte, dÃ©clare un problÃ¨me, suit l'Ã©tat de ses propres signalements, consulte les dÃ©tails et commentaires des techniciens, modifie ou annule sa demande tant qu'elle est encore `"En attente"`, reÃ§oit des notifications. |
| **Technicien** | `Technician` | Consulte les signalements qui lui sont attribuÃ©s, examine les dÃ©tails techniques, fait Ã©voluer le statut (`"En cours"`, `"En attente d'information"`, `"RÃ©solu"`), rÃ©dige des commentaires de suivi ou de rÃ©solution. |
| **Administrateur** | `Admin` | Supervise l'ensemble du parc via un Dashboard global, consulte tous les signalements, affecte les tickets aux techniciens, modifie les prioritÃ©s et les statuts (`"FermÃ©"`, `"RejetÃ©"`), gÃ¨re les comptes utilisateurs et techniciens. |

---

## 5. Les fonctionnalitÃ©s dÃ©taillÃ©es

### A. Authentification et gestion de session
- Inscription d'un nouvel utilisateur avec validation des champs (nom complet, email, mot de passe).
- Connexion sÃ©curisÃ©e gÃ©nÃ©rant une session authentifiÃ©e par jeton (**JWT â€“ JSON Web Token**).
- DÃ©connexion propre et gestion automatique de l'expiration de session.
- Redirection intelligente vers l'espace correspondant au rÃ´le de la personne connectÃ©e.

### B. Gestion complÃ¨te des signalements (CRUD + Cycle de vie)
- **CREATE** : DÃ©claration d'un incident avec Titre, CatÃ©gorie, PrioritÃ©, Description.
- **READ** : Consultation filtrÃ©e selon le rÃ´le (l'utilisateur voit ses demandes, le technicien voit ses attributions, l'admin voit tout) + page de dÃ©tail complÃ¨te.
- **UPDATE** : Modification des informations (par le crÃ©ateur si `"En attente"`), affectation d'un technicien (par l'Admin), changement de statut et ajout de notes de rÃ©solution (par le Technicien ou l'Admin).
- **DELETE** : Suppression ou annulation sÃ©curisÃ©e selon les droits.

### C. Cycle de vie des statuts
Un signalement passe par des Ã©tats prÃ©cis :
- `En attente` : Ã‰tat initial Ã  la crÃ©ation.
- `En cours` : Un technicien a pris le problÃ¨me en charge.
- `En attente d'information` : Le technicien a besoin de prÃ©cisions de la part du demandeur.
- `RÃ©solu` : Le technicien a rÃ©parÃ© le problÃ¨me.
- `FermÃ©` : Le dossier est dÃ©finitivement clÃ´turÃ©.
- `RejetÃ©` : La demande est invalide ou hors pÃ©rimÃ¨tre.

### D. Dashboards et statistiques rÃ©elles
- Calcul en temps rÃ©el depuis PostgreSQL : total des signalements, en attente, en cours, rÃ©solus.
- RÃ©partition par catÃ©gorie (MatÃ©riel, RÃ©seau, Logiciel, Autre) et par prioritÃ© (Basse, Moyenne, Haute).
- Vue adaptÃ©e selon que l'on est Demandeur, Technicien ou Administrateur.

### E. Recherche, filtrage et gestion des utilisateurs
- Barre de recherche instantanÃ©e par titre/mot-clÃ©.
- Filtres combinables par CatÃ©gorie, PrioritÃ©, Statut et Date.
- Interface Administrateur pour lister les utilisateurs et techniciens, gÃ©rer leurs rÃ´les et leur attribuer des tickets.

### F. Notifications internes
- CrÃ©ation automatique d'une notification lors des Ã©vÃ©nements clÃ©s (crÃ©ation, affectation Ã  un technicien, prise en charge, changement de statut, rÃ©solution).
- Compteur de notifications non lues et marquage comme Â« lu Â».

---

## 6. Les technologies utilisÃ©es et leur rÃ´le

Pour comprendre pourquoi chaque outil a Ã©tÃ© choisi (question classique d'un jury) :

1. **Angular 20 (Frontend)** : Framework dÃ©veloppÃ© par Google utilisant le langage **TypeScript**. Il permet de crÃ©er une **SPA (Single Page Application)** : la page web ne se recharge jamais complÃ¨tement, seuls les composants nÃ©cessaires se mettent Ã  jour, offrant la fluiditÃ© d'une application de bureau.
2. **ASP.NET Core / .NET 10 (Backend)** : Framework de Microsoft utilisant le langage **C#**. Il sert Ã  construire notre **API REST**. C'est le Â« cerveau Â» sÃ©curisÃ© qui vÃ©rifie les droits, applique les rÃ¨gles mÃ©tier et parle Ã  la base de donnÃ©es.
3. **Entity Framework Core 10 (ORM)** : Un **ORM (Object-Relational Mapper)** est un traducteur automatique entre le monde Objet (nos classes C# comme `Signalement`) et le monde Relationnel (les tables SQL). GrÃ¢ce Ã  lui, nous Ã©crivons du code C# sÃ©curisÃ© (LINQ) au lieu d'Ã©crire manuellement des requÃªtes SQL risquÃ©es.
4. **PostgreSQL (Base de donnÃ©es)** : Moteur de base de donnÃ©es relationnelle SQL stockÃ© dans un unique fichier (`fixit_db (PostgreSQL)`). IdÃ©al pour le dÃ©veloppement, les dÃ©monstrations devant jury et les dÃ©ploiements lÃ©gers car il ne nÃ©cessite aucun serveur lourd externe tout en Ã©tant 100 % relationnel.
5. **API REST / HTTP & JSON** : Le langage commun entre Angular et .NET. Angular envoie des requÃªtes HTTP (`GET`, `POST`, `PUT`, `DELETE`) contenant des donnÃ©es au format texte universel **JSON**, et .NET rÃ©pond Ã©galement en JSON.

---

## 7. Architecture gÃ©nÃ©rale du systÃ¨me (Full Stack)

Voici comment les diffÃ©rentes couches de FixIt sont sÃ©parÃ©es et communiquent :

```mermaid
flowchart LR
    subgraph Client ["Navigateur Web (Port 4200)"]
        UI["Composants Angular 20\n(HTML / CSS / TS)"]
        Services["Services Angular\n(HttpClient + Interceptor)"]
        UI --> Services
    end

    subgraph Serveur ["Serveur Backend .NET 10 (Port 5012)"]
        Controllers["Controllers API\n(Points d'entrÃ©e HTTP)"]
        Business["Services MÃ©tier & Auth\n(Logique & SÃ©curitÃ©)"]
        EFCore["Entity Framework Core\n(FixItDbContext)"]
        Controllers --> Business
        Business --> EFCore
    end

    subgraph Stockage ["Base de donnÃ©es"]
        DB[("PostgreSQL\nfixit_db (PostgreSQL)")]
    end

    Services <-->|"RequÃªtes HTTP / JSON\n+ Token JWT (CORS)"| Controllers
    EFCore <-->|"RequÃªtes SQL\nparamÃ©trÃ©es"| DB
```

**Pourquoi cette sÃ©paration Frontend / Backend ?**
- **SÃ©curitÃ©** : Le navigateur de l'utilisateur n'a jamais accÃ¨s direct au fichier `fixit_db (PostgreSQL)`. Il est obligÃ© de passer par l'API .NET qui contrÃ´le son identitÃ©.
- **MaintenabilitÃ©** : On peut modifier le design rose dans Angular sans toucher une seule ligne de C#, ou optimiser la base de donnÃ©es sans casser l'Ã©cran de l'utilisateur.

---

## 8. Architecture Frontend (Angular 20)

Le dossier `fixit-frontend/src/app/` est organisÃ© selon les responsabilitÃ©s suivantes :

- **`models/` (Interfaces TypeScript)** : DÃ©finissent la forme exacte des objets JSON manipulÃ©s (ex. `Signalement`, `User`, `Notification`, `DashboardStats`). Cela permet Ã  TypeScript de dÃ©tecter immÃ©diatement les fautes de frappe.
- **`services/` (`@Injectable`)** : Contiennent la logique de communication HTTP (`HttpClient`) avec le Backend et le stockage de l'Ã©tat d'authentification (`AuthService`, `SignalementService`, `UserService`, `NotificationService`).
- **`guards/` (`CanActivateFn`)** : Les Â« vigiles Â» de la navigation Angular. Avant d'afficher une page (comme `/dashboard` ou `/admin/users`), le Guard vÃ©rifie si l'utilisateur est connectÃ© et possÃ¨de le bon rÃ´le. Sinon, il le redirige vers `/login`.
- **`interceptors/` (`HttpInterceptorFn`)** : Un intercepteur automatique qui s'intercale sur chaque requÃªte HTTP sortante pour ajouter automatiquement le badge de sÃ©curitÃ© (`Authorization: Bearer <token>`) sans avoir Ã  le recopier dans chaque service.
- **`pages/` & `components/`** : Chaque Ã©cran de l'application est composÃ© de 3 fichiers liÃ©s :
  - `.html` : la structure visuelle (template avec `@if`, `@for`).
  - `.css` : le style graphique (identitÃ© rose FixIt).
  - `.ts` : la logique de l'Ã©cran (rÃ©cupÃ©ration des donnÃ©es via les services, gestion des formulaires rÃ©actifs `FormGroup`).

---

## 9. Architecture Backend (ASP.NET Core .NET 10)

Le dossier `FixIt.API/` est structurÃ© de maniÃ¨re professionnelle :

- **`Program.cs`** : Le chef d'orchestre au dÃ©marrage. Il configure la connexion Ã  PostgreSQL (`FixItDbContext`), la politique **CORS** (qui autorise `http://localhost:4200` Ã  appeler `http://localhost:5012`), l'authentification JWT et les services.
- **`Models/` (EntitÃ©s)** : Les classes C# qui reprÃ©sentent les tables de la base de donnÃ©es (`Signalement.cs`, `Utilisateur.cs`, `Commentaire.cs`, `Notification.cs`).
- **`DTOs/` (Data Transfer Objects)** : Objets dÃ©diÃ©s aux Ã©changes entre Angular et l'API (ex. `LoginDto`, `RegisterDto`, `SignalementCreateDto`). **Pourquoi utiliser des DTOs ?** Pour ne jamais exposer d'informations sensibles (comme le mot de passe hachÃ© d'un utilisateur) lorsque l'API renvoie des donnÃ©es Ã  Angular.
- **`Data/FixItDbContext.cs`** : La classe qui hÃ©rite de `DbContext` d'EF Core. Elle dÃ©clare les tables (`DbSet<Signalement>`, `DbSet<Utilisateur>`, etc.) et configure les relations (clÃ©s Ã©trangÃ¨res).
- **`Services/`** : Contiennent la logique mÃ©tier (vÃ©rification des transitions de statuts, crÃ©ation automatique des notifications, gÃ©nÃ©ration des tokens JWT) afin de garder les Controllers propres et lisibles.
- **`Controllers/`** : ReÃ§oivent les requÃªtes HTTP (`[HttpGet]`, `[HttpPost]`, `[HttpPut]`, `[HttpDelete]`), vÃ©rifient les autorisations (`[Authorize(Roles = "Admin")]`) et appellent les services.

---

## 10. Fonctionnement de l'API REST et parcours d'une donnÃ©e

### Les 4 verbes HTTP fondamentaux dans FixIt
Une API REST utilise les mÃ©thodes standard du protocole HTTP pour indiquer l'action souhaitÃ©e :
- **`GET` (Lire)** : RÃ©cupÃ©rer des donnÃ©es sans rien modifier (ex. `GET /api/Signalements` pour afficher le tableau).
- **`POST` (CrÃ©er)** : Envoyer de nouvelles donnÃ©es Ã  enregistrer (ex. `POST /api/Signalements` quand on soumet le formulaire, ou `POST /api/Auth/login` pour se connecter).
- **`PUT` (Modifier)** : Mettre Ã  jour une ressource existante (ex. `PUT /api/Signalements/5/statut` quand un technicien passe le signalement nÂ°5 Ã  `"RÃ©solu"`).
- **`DELETE` (Supprimer)** : Supprimer une ressource (ex. `DELETE /api/Signalements/5` si l'utilisateur annule sa demande en attente).

### Exemple concret : Le voyage complet d'un nouveau signalement
Imaginons qu'une Ã©tudiante remplisse le formulaire Â« ProblÃ¨me Wi-Fi Â» et clique sur **Envoyer** :
1. **Validation Frontend** : Le `FormGroup` dans `nouveau-signalement.ts` vÃ©rifie que le titre, la catÃ©gorie, la prioritÃ© et la description ne sont pas vides.
2. **Appel du Service** : Le composant appelle `this.signalementService.ajouterSignalement(donnees)`.
3. **Intercepteur HTTP** : L'intercepteur Angular ajoute l'en-tÃªte `Authorization: Bearer eyJ...` contenant le token de l'Ã©tudiante.
4. **Transport HTTP** : Le navigateur envoie une requÃªte `POST http://localhost:5012/api/Signalements` avec le corps JSON.
5. **RÃ©ception Backend** : `SignalementsController.cs` reÃ§oit la requÃªte, vÃ©rifie que le token est valide, identifie l'Ã©tudiante connectÃ©e, et crÃ©e l'objet `Signalement` avec la date actuelle et le statut `"En attente"`.
6. **Traduction EF Core** : `_context.Signalements.Add(signalement)` suivi de `await _context.SaveChangesAsync()` traduit l'objet C# en commande SQL : `INSERT INTO Signalements (...) VALUES (...)`.
7. **Persistance PostgreSQL** : Le fichier `fixit_db (PostgreSQL)` Ã©crit physiquement la ligne sur le disque dur et attribue un `Id` auto-incrÃ©mentÃ©.
8. **RÃ©ponse HTTP 201 Created** : Le Backend renvoie le code `201` avec l'objet crÃ©Ã© en JSON. Angular affiche le message de succÃ¨s et met Ã  jour le Dashboard !

---

## 11. Fonctionnement de la base de donnÃ©es PostgreSQL et d'EF Core

- **Fichier `fixit_db (PostgreSQL)`** : SituÃ© dans `FixIt.API/fixit_db (PostgreSQL)`, il contient toutes les tables et les donnÃ©es.
- **SystÃ¨me de Migrations EF Core** : Lorsqu'on ajoute une propriÃ©tÃ© en C# (par exemple le technicien affectÃ© sur un signalement) ou une nouvelle table (`Utilisateurs`), la base PostgreSQL ne le sait pas automatiquement. On utilise les **Migrations** (`dotnet ef migrations add ...` puis `dotnet ef database update`) pour faire Ã©voluer la structure des tables **sans effacer les donnÃ©es dÃ©jÃ  enregistrÃ©es**.

---

## 12. ModÃ¨le de donnÃ©es et relations entre les entitÃ©s

Voici le schÃ©ma relationnel complet conÃ§u pour FixIt :

```mermaid
erDiagram
    UTILISATEUR ||--o{ SIGNALEMENT : "cree (CreateurId)"
    UTILISATEUR ||--o{ SIGNALEMENT : "traite (TechnicienId)"
    SIGNALEMENT ||--o{ COMMENTAIRE : "possede"
    UTILISATEUR ||--o{ COMMENTAIRE : "redige"
    UTILISATEUR ||--o{ NOTIFICATION : "recoit"
    SIGNALEMENT ||--o{ NOTIFICATION : "concerne"

    UTILISATEUR {
        int Id PK
        string NomComplet
        string Email
        string MotDePasseHash
        string Role "User | Technician | Admin"
        DateTime DateInscription
        bool Actif
    }

    SIGNALEMENT {
        int Id PK
        string Titre
        string Categorie
        string Priorite
        string Description
        string Statut
        string CommentaireResolution
        DateTime DateCreation
        DateTime DateMiseAJour
        int CreateurId FK
        int TechnicienId FK "Nullable"
    }

    COMMENTAIRE {
        int Id PK
        string Contenu
        DateTime DateCreation
        int SignalementId FK
        int AuteurId FK
    }

    NOTIFICATION {
        int Id PK
        string Message
        string Type
        bool EstLue
        DateTime DateCreation
        int UtilisateurId FK
        int SignalementId FK "Nullable"
    }
```

---

## 13. Authentification, SÃ©curitÃ© des mots de passe et Autorisations (RBAC)

1. **Hachage des mots de passe** : Un mot de passe n'est **jamais** stockÃ© en clair dans `fixit_db (PostgreSQL)`. Lors de l'inscription, nous utilisons un algorithme cryptographique Ã  sens unique avec sel (*Salt*) pour transformer le mot de passe en une empreinte illisible (`MotDePasseHash`). MÃªme si quelqu'un ouvre `fixit_db (PostgreSQL)`, il ne peut pas lire les mots de passe.
2. **Jeton JWT (JSON Web Token)** : Lors de la connexion, le serveur vÃ©rifie le mot de passe et remet Ã  Angular un jeton signÃ© cryptographiquement contenant l'identifiant (`NameIdentifier`), l'email et le rÃ´le (`Role`) de l'utilisateur, ainsi qu'une date d'expiration.
3. **Double protection (Frontend + Backend)** :
   - **CÃ´tÃ© Angular (UX)** : Les Guards empÃªchent d'accÃ©der aux pages non autorisÃ©es et l'interface masque les boutons rÃ©servÃ©s aux administrateurs.
   - **CÃ´tÃ© ASP.NET Core (SÃ©curitÃ© rÃ©elle)** : Cacher un bouton dans le navigateur ne suffit jamais en sÃ©curitÃ© informatique ! Chaque action du Controller vÃ©rifie le token JWT et le rÃ´le (`[Authorize]`, `[Authorize(Roles = "Admin")]`) avant d'autoriser une modification en base de donnÃ©es.

---

## 14. Fonctionnement dÃ©taillÃ© des fonctionnalitÃ©s principales

### 1. Authentification et Sessions (JWT & PBKDF2)
- **Endpoints Backend** : `POST /api/Auth/register`, `POST /api/Auth/login`, `GET /api/Auth/me`.
- **SÃ©curitÃ©** : Hachage PBKDF2-SHA256 (`100 000` itÃ©rations + sel alÃ©atoire de 16 octets) dans `AuthService.cs`. Le token JWT signÃ© en `HS256` est automatiquement injectÃ© par `authInterceptor` (`interceptors/auth.interceptor.ts`) sur chaque requÃªte HTTP d'Angular.

### 2. Cycle de vie complet d'un Signalement (CRUD + Workflow MÃ©tier)
- **Lecture filtrÃ©e (`GET /api/Signalements`)** : Renvoie les signalements avec leurs relations (`Createur`, `Technicien`, `Commentaires`). Le filtrage s'adapte au rÃ´le :
  - `User` : visualise ses propres signalements.
  - `Technician` : visualise les tickets qui lui sont affectÃ©s ainsi que les tickets en attente de prise en charge.
  - `Admin` : supervise l'intÃ©gralitÃ© des signalements du parc.
- **CrÃ©ation (`POST /api/Signalements`)** : Enregistre le ticket avec le statut `"En attente"`, rattache automatiquement `CreateurId` depuis le jeton JWT et crÃ©e une notification pour le demandeur et pour les administrateurs.
- **Affectation (`PUT /api/Signalements/{id}/affecter`)** : Permet Ã  l'Administrateur d'attribuer un technicien (ou au Technicien de prendre le ticket en charge), passe automatiquement le statut Ã  `"En cours"` et notifie les parties prenantes.
- **Ã‰volution du statut & RÃ©solution (`PUT /api/Signalements/{id}/statut`)** : Permet aux techniciens et administrateurs de faire Ã©voluer le statut (`En attente`, `En cours`, `En attente d'information`, `RÃ©solu`, `FermÃ©`, `RejetÃ©`), d'enregistrer une **note de rÃ©solution technique** (`CommentaireResolution`) et de notifier automatiquement le demandeur.
- **Suivi collaboratif (`POST /api/Signalements/{id}/commentaires`)** : Fil de discussion horodatÃ© entre le demandeur, le technicien et l'administrateur.
- **Modification & Suppression (`PUT /api/Signalements/{id}` & `DELETE /api/Signalements/{id}`)** : AutorisÃ©es pour l'Administrateur Ã  tout moment, et pour le Demandeur tant que son signalement est encore `"En attente"`.

### 3. Administration des Utilisateurs & Techniciens (`/utilisateurs`)
- **Endpoints Backend** : `GET /api/Utilisateurs/techniciens`, `GET /api/Utilisateurs`, `POST /api/Utilisateurs`, `PUT /api/Utilisateurs/{id}/role`, `PUT /api/Utilisateurs/{id}/statut`.
- **Interface Admin** : Permet de crÃ©er de nouveaux techniciens avec leur spÃ©cialitÃ© (`RÃ©seau & Infrastructure`, `MatÃ©riel & Postes de travail`, etc.), de modifier les rÃ´les et d'activer/dÃ©sactiver des comptes.

---

## 15. Installation, lancement du projet et comptes de dÃ©monstration

### PrÃ©requis
- **.NET SDK 10.0** (vÃ©rifiÃ© : `10.0.202`)
- **Node.js** (vÃ©rifiÃ© : `v22.19.0`) et **npm** (`10.9.3`)
- **Angular CLI 20**

### 1. Lancer le Backend (ASP.NET Core API)
```powershell
cd FixIt.API
dotnet run
```
L'API dÃ©marre sur `http://localhost:5012` et initialise automatiquement la base PostgreSQL `fixit_db (PostgreSQL)` (sans perte des donnÃ©es existantes).

### 2. Lancer le Frontend (Angular)
```powershell
cd fixit-frontend
npm start
```
L'application web est accessible sur `http://localhost:4200`.

### 3. Comptes par dÃ©faut prÃ©-configurÃ©s pour la dÃ©monstration (Jury)
| RÃ´le | Email | Mot de passe | SpÃ©cialitÃ© / PÃ©rimÃ¨tre |
| :--- | :--- | :--- | :--- |
| **Administrateur** | `admin@fixit.com` | `Admin123!` | Supervision & Direction IT |
| **Technicien 1** | `tech@fixit.com` | `Tech123!` | RÃ©seau & Infrastructure |
| **Technicien 2** | `sophie.tech@fixit.com` | `Tech123!` | MatÃ©riel & Postes de travail |
| **Demandeur (User)** | `user@fixit.com` | `User123!` | Ã‰tudiante / Utilisateur dÃ©clarant |

---

## 16. Tests rÃ©alisÃ©s et validation

### RÃ©capitulatif des validations (Phases 1 Ã  7)
- **Compilation Backend (`dotnet build`)** : RÃ©ussie (`0 Avertissement(s), 0 Erreur(s)`).
- **Compilation Frontend (`npm run build`)** : RÃ©ussie (`0 erreur`, gÃ©nÃ©ration complÃ¨te des bundles Angular 20).
- **Base de donnÃ©es PostgreSQL (`fixit_db (PostgreSQL)`)** : Conservation des enregistrements initiaux + crÃ©ation idempotente des tables `Utilisateurs`, `Commentaires` et `Notifications` via `DbSeeder`.
- **Tests d'intÃ©gration API REST** : Authentification JWT, contrÃ´le d'accÃ¨s par rÃ´les (`401`/`403`), cycle de vie complet d'un signalement (CrÃ©ation â†’ Affectation â†’ En cours â†’ Commentaire â†’ RÃ©solu), notifications automatiques et gestion des utilisateurs validÃ©s de bout en bout.

---

## 17. SÃ©curitÃ© de l'application

Mesures de sÃ©curitÃ© mises en Å“uvre et prÃ©vues dans l'architecture de FixIt :
- **Protection contre les injections SQL** : AssurÃ©e nativement par Entity Framework Core qui utilise exclusivement des requÃªtes SQL paramÃ©trÃ©es.
- **Politique CORS stricte** : ConfigurÃ©e dans `Program.cs` (`AngularPolicy`) pour n'autoriser que l'origine `http://localhost:4200`.
- **Hachage cryptographique des mots de passe** : Aucun mot de passe en clair.
- **Validation des entrÃ©es (Data Annotations & Reactive Forms)** : Double validation cÃ´tÃ© client (Angular) et cÃ´tÃ© serveur (DTOs .NET) pour rejeter toute donnÃ©e malformÃ©e.
- **VÃ©rification systÃ©matique des droits cÃ´tÃ© serveur** : Un utilisateur standard (`User`) ne peut modifier ou supprimer que ses propres signalements et uniquement s'ils sont `"En attente"`.

---

## 18. Bilan des corrections apportÃ©es et perspectives d'Ã©volution

### Anomalies initiales dÃ©sormais corrigÃ©es (Phases 2 Ã  7)
1. **Dashboard connectÃ© en temps rÃ©el Ã  PostgreSQL** : Remplacement des donnÃ©es fictives HTML par l'interrogation dynamique de `GET /api/Signalements`, calcul automatique des statistiques et de la rÃ©partition par catÃ©gorie.
2. **Ordre CORS et HTTP stabilisÃ©s** : Configuration propre dans `Program.cs` garantissant la fluiditÃ© des requÃªtes entre `localhost:4200` et `localhost:5012`.
3. **HomogÃ©nÃ©itÃ© des donnÃ©es** : Normalisation des catÃ©gories (`MatÃ©riel`, `RÃ©seau`, `Logiciel`, `Autre`) et prioritÃ©s (`Basse`, `Moyenne`, `Haute`, `Critique`).
4. **Navigation et architecture complÃ¨tes** : Authentification `/login` et `/register`, Dashboard filtrable avec notifications, page de dÃ©tail et de traitement `/signalements/:id`, et page d'administration `/utilisateurs`.

### Ã‰volutions futures possibles (au-delÃ  du pÃ©rimÃ¨tre actuel)
- Ajout de piÃ¨ces jointes (captures d'Ã©cran ou photos du matÃ©riel en panne).
- Envoi d'e-mails SMTP en complÃ©ment des notifications internes.
- Export des statistiques administrateur au format PDF ou CSV.

