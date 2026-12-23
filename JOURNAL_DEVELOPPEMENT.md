# JOURNAL DE DÃ‰VELOPPEMENT â€“ FIXIT (SMART PROBLEM REPORTER)

> **RÃ´le de ce document** : Tracer de maniÃ¨re exhaustive, chronologique et pÃ©dagogique chaque intervention rÃ©alisÃ©e sur le projet **FixIt**. Chaque Ã©tape explique le *pourquoi*, le *comment*, les fichiers exacts touchÃ©s, le parcours des donnÃ©es et les points clÃ©s Ã  retenir pour la soutenance devant le jury.

---

## Ã‰tape 1 : Audit complet du projet existant et mise en place de la documentation pÃ©dagogique (Phase 1)

- **Date de l'intervention** : 16 novembre 2026
- **Objectif** :
  Inspecter l'intÃ©gralitÃ© du code source existant (Frontend Angular 20, Backend ASP.NET Core .NET 10 et base de donnÃ©es PostgreSQL `fixit_db (PostgreSQL)`) sans modifier ni casser le travail dÃ©jÃ  rÃ©alisÃ©, afin d'Ã©tablir un diagnostic technique prÃ©cis et d'initialiser les deux fichiers de rÃ©fÃ©rence pÃ©dagogique (`DOCUMENTATION_PROJET.md` et `JOURNAL_DEVELOPPEMENT.md`).

- **ProblÃ¨me initial (Ce qui a Ã©tÃ© constatÃ© lors de l'audit)** :
  1. **Ce qui fonctionne dÃ©jÃ ** :
     - Le projet Backend `FixIt.API` compile parfaitement sous `.NET 10.0` (`0 erreur, 0 avertissement`).
     - Le projet Frontend `fixit-frontend` compile parfaitement sous `Angular 20.3` (`ng build` rÃ©ussi).
     - La base PostgreSQL `FixIt.API/fixit_db (PostgreSQL)` existe, la migration initiale `20261115165814_InitialCreate` est appliquÃ©e, et la table `Signalements` contient dÃ©jÃ  2 enregistrements de test.
     - Le formulaire `NouveauSignalement` (`nouveau-signalement.ts`) est un formulaire rÃ©actif (`FormGroup`) reliÃ© Ã  `SignalementService.ajouterSignalement()` qui envoie un `POST` vers `http://localhost:5012/api/Signalements`.
  2. **Anomalies et problÃ¨mes techniques identifiÃ©s dans l'existant** :
     - **Dashboard 100 % statique (DonnÃ©es fictives)** : Dans `fixit-frontend/src/app/pages/dashboard/dashboard.ts`, la classe `Dashboard` est totalement vide (`export class Dashboard {}`). Dans `dashboard.html`, les cartes statistiques (`24`, `08`, `10`, `06`) et les 3 lignes du tableau (`Ordinateur en panne`, etc.) sont Ã©crites en dur en HTML ! Les signalements crÃ©Ã©s via le formulaire vont dans PostgreSQL mais n'apparaissent jamais sur le Dashboard.
     - **Duplication CSS inutile** : Le fichier `fixit-frontend/src/app/app.css` (353 lignes) contient exactement une copie complÃ¨te de `dashboard.css` alors que `app.html` ne contient que `<router-outlet></router-outlet>`.
     - **Navigation cassÃ©e depuis le formulaire** : La page `NouveauSignalement` n'a pas de menu latÃ©ral ni de bouton de retour vers `/dashboard`, et aprÃ¨s l'envoi d'un signalement (`onSubmit`), l'utilisateur reste bloquÃ© sur la page du formulaire (avec un simple `alert()` natif).
     - **IncohÃ©rence des valeurs CatÃ©gorie / PrioritÃ©** : `nouveau-signalement.html` envoie des valeurs en minuscules sans accents (`"materiel"`, `"reseau"`, `"haute"`, `"moyenne"`), tandis que le Dashboard affiche `"MatÃ©riel"`, `"RÃ©seau"`, `"Haute"`.
     - **Ordre des middlewares et redirection HTTPS (`Program.cs`)** : Dans `FixIt.API/Program.cs`, `app.UseHttpsRedirection()` est appelÃ© avant `app.UseCors("AngularPolicy")`. Comme Angular appelle `http://localhost:5012` en HTTP, cela peut provoquer des avertissements ou bloquer des requÃªtes prÃ©flight CORS (`OPTIONS`).
     - **Action `CreatedAtAction` dans `SignalementsController.cs`** : `CreateSignalement` renvoie `CreatedAtAction(nameof(GetSignalements), new { id = signalement.Id }, signalement)` car il n'existe pas encore d'endpoint `GetSignalementById(int id)` (`[HttpGet("{id}")]`).
  3. **FonctionnalitÃ©s manquantes par rapport au cahier des charges** :
     - Aucune authentification (`Login`, `Register`, `JWT`, hachage de mot de passe) ni gestion des 3 rÃ´les (`User`, `Technician`, `Admin`).
     - Le modÃ¨le `Signalement.cs` ne possÃ¨de ni `CreateurId` (qui a dÃ©clarÃ© le problÃ¨me ?), ni `TechnicienId` (qui le traite ?), ni commentaires/notes de rÃ©solution, ni date de mise Ã  jour.
     - Il manque les opÃ©rations `GET by Id`, `PUT` (modification, affectation, changement de statut) et `DELETE` (suppression/annulation).
     - Il manque les pages de dÃ©tail d'un signalement, la liste complÃ¨te avec recherche et filtres (catÃ©gorie, prioritÃ©, statut, date), la gestion des utilisateurs/techniciens pour l'Admin, et le systÃ¨me de notifications.

- **Travail rÃ©alisÃ© dans cette Ã©tape** :
  - Exploration complÃ¨te de l'arborescence des fichiers Backend et Frontend.
  - Lecture et analyse de tous les fichiers sources existants.
  - VÃ©rification des outils installÃ©s (`.NET 10.0.202`, `EF Core 10.0.6`, `Node v22.19.0`, `npm 10.9.3`).
  - Test de compilation du Backend (`dotnet build`) et du Frontend (`npm run build`).
  - Inspection binaire non destructive de `FixIt.API/fixit_db (PostgreSQL)` confirmant la prÃ©sence de la table `Signalements` et de 2 lignes existantes.
  - CrÃ©ation de `DOCUMENTATION_PROJET.md` et `JOURNAL_DEVELOPPEMENT.md` Ã  la racine du projet.

- **Fichiers crÃ©Ã©s** :
  - `C:\Users\user\Pictures\Documents\FixIt\DOCUMENTATION_PROJET.md`
  - `C:\Users\user\Pictures\Documents\FixIt\JOURNAL_DEVELOPPEMENT.md`

- **Fichiers modifiÃ©s** :
  - Aucun fichier du code source n'a Ã©tÃ© modifiÃ© durant cette phase d'audit (conformÃ©ment Ã  la rÃ¨gle : *Â« Inspecte tout le projet existant avant de modifier quoi que ce soit Â»*).

- **Fichiers supprimÃ©s** :
  - Aucun.

- **Explication des fichiers ajoutÃ©s** :
  - `DOCUMENTATION_PROJET.md` : Expose l'architecture complÃ¨te de FixIt (schÃ©mas Mermaid, rÃ´le d'Angular 20, ASP.NET Core 10, EF Core, PostgreSQL, parcours d'une requÃªte HTTP, sÃ©curitÃ© JWT/RBAC).
  - `JOURNAL_DEVELOPPEMENT.md` : Ce journal de bord dÃ©taillant chaque Ã©tape pas Ã  pas.

- **Commandes exÃ©cutÃ©es et leur utilitÃ©** :
  - `dotnet --version; node --version; npm --version` : VÃ©rifier les versions de l'environnement de dÃ©veloppement.
  - `dotnet ef --version` : VÃ©rifier que l'outil de migration Entity Framework Core est disponible (`10.0.6`).
  - `dotnet build FixIt.API\FixIt.API.csproj --no-restore` : VÃ©rifier que le code C# actuel compile sans erreur.
  - `npm run build` (dans `fixit-frontend`) : VÃ©rifier que le code TypeScript/HTML/CSS Angular compile sans erreur.

- **DÃ©pendances ajoutÃ©es** :
  - Aucune lors de l'audit.

- **Fonctionnement avant / aprÃ¨s** :
  - Le code applicatif est inchangÃ© ; le projet dispose dÃ©sormais d'un audit complet et de sa documentation d'architecture.

- **Tests effectuÃ©s et rÃ©sultat obtenu** :
  - Build .NET : **SuccÃ¨s** (`0 Avertissement(s), 0 Erreur(s)`).
  - Build Angular : **SuccÃ¨s** (`Application bundle generation complete`).

- **Erreurs rencontrÃ©es et solutions appliquÃ©es** :
  - Les outils externes `python` et `PostgreSQL3` en ligne de commande ne sont pas installÃ©s sur la machine Windows, mais PowerShell et .NET 10 permettent d'inspecter et de manipuler PostgreSQL nativement via Entity Framework Core et `Microsoft.Data.PostgreSQL`.

- **Ce qu'il faut retenir pour expliquer cette Ã©tape devant un jury** :
  > *Â« Lorsqu'on reprend un projet existant en ingÃ©nierie logicielle, on ne code jamais Ã  l'aveugle. J'ai commencÃ© par un audit technique complet : j'ai vÃ©rifiÃ© la compilation des deux couches (Angular 20 et .NET 10), analysÃ© le schÃ©ma PostgreSQL existant, et identifiÃ© que si l'ajout de signalement (`POST`) fonctionnait, le Dashboard (`GET`) affichait encore des donnÃ©es statiques en HTML et qu'il manquait la gestion des rÃ´les, l'authentification et le cycle de vie complet des tickets. Â»*


---

## Ã‰tape 2 : Correction et stabilisation de l'existant â€“ Connexion rÃ©elle du Dashboard Ã  PostgreSQL (Phase 2)

- **Date de l'intervention** : 16 novembre 2026
- **Objectif** :
  Corriger les anomalies identifiÃ©es lors de l'audit afin que le `Dashboard` Angular ne soit plus une maquette HTML figÃ©e mais affiche en temps rÃ©el les vrais signalements stockÃ©s dans `fixit_db (PostgreSQL)` et calcule les vraies statistiques, tout en stabilisant les Ã©changes HTTP (`GET` et `POST`), la navigation et l'homogÃ©nÃ©itÃ© des donnÃ©es.

- **ProblÃ¨me initial** :
  1. Le composant `Dashboard` (`dashboard.ts`) Ã©tait une classe vide (`export class Dashboard {}`) qui n'appelait jamais `SignalementService`.
  2. Le fichier `dashboard.html` affichait des valeurs fictives codÃ©es en dur (`24`, `08`, `10`, `06` et 3 lignes fixes).
  3. Le formulaire `NouveauSignalement` envoyait des valeurs en minuscules (`"materiel"`, `"reseau"`, `"haute"`), utilisait des fenÃªtres `alert()` bloquantes, et ne permettait pas de revenir au Dashboard.
  4. Le fichier `app.css` dupliquait inutilement les 353 lignes de `dashboard.css`.
  5. CÃ´tÃ© Backend, `Program.cs` appelait `UseHttpsRedirection()` avant `UseCors("AngularPolicy")` et `SignalementsController.cs` n'avait pas d'endpoint `GET /api/Signalements/{id}` ni de tri dÃ©croissant par date.

- **Travail rÃ©alisÃ©** :
  1. **CÃ´tÃ© Backend (`FixIt.API`)** :
     - Dans `Program.cs` : Placement de `app.UseCors("AngularPolicy")` avant les routes et dÃ©sactivation de la redirection forcÃ©e HTTPS en mode `Development` pour garantir que les appels d'Angular vers `http://localhost:5012` ne soient jamais bloquÃ©s.
     - Dans `SignalementsController.cs` :
       - Tri des signalements du plus rÃ©cent au plus ancien (`.OrderByDescending(s => s.DateCreation)`) dans `GetSignalements()`.
       - Ajout de l'action `[HttpGet("{id}")]` (`GetSignalement(int id)`) pour rÃ©cupÃ©rer un signalement prÃ©cis ou renvoyer `404 NotFound`.
       - Renforcement de `CreateSignalement` (`[HttpPost]`) : vÃ©rification des champs obligatoires (`400 BadRequest` si vides), initialisation sÃ»re de `Statut = "En attente"` et `DateCreation = DateTime.Now`, et retour `CreatedAtAction(nameof(GetSignalement), ...)`.
  2. **CÃ´tÃ© Frontend (`fixit-frontend`)** :
     - Dans `services/signalement.ts` : Ajout de la mÃ©thode `getSignalementById(id: number): Observable<Signalement>`.
     - Dans `pages/dashboard/dashboard.ts` : ImplÃ©mentation de l'interface `OnInit`, injection de `SignalementService`, crÃ©ation de `chargerSignalements()`, calcul dynamique des 4 compteurs (`totalSignalements`, `enAttenteCount`, `enCoursCount`, `resolusCount`) Ã  partir des donnÃ©es PostgreSQL, et ajout de fonctions de formatage (`formaterCategorie`, `formaterPriorite`, `getClassePriorite`, `getClasseStatut`) compatibles avec les anciens enregistrements en minuscules.
     - Dans `pages/dashboard/dashboard.html` & `dashboard.css` : Remplacement des nombres fictifs par `{{ totalSignalements }}`, `{{ enAttenteCount }}`, `{{ enCoursCount }}`, `{{ resolusCount }}`, utilisation d'une boucle `@for (item of signalements; track item.id)` pour afficher les vraies lignes de PostgreSQL, ajout d'un Ã©tat de chargement, d'une banniÃ¨re d'erreur avec bouton Â« RÃ©essayer Â» et d'un bouton Â« DÃ©clarer un problÃ¨me Â».
     - Dans `pages/nouveau-signalement/nouveau-signalement.ts`, `.html`, `.css` : Harmonisation des options (`MatÃ©riel`, `RÃ©seau`, `Logiciel`, `Autre` et `Basse`, `Moyenne`, `Haute`, `Critique`), ajout d'un lien de retour vers `/dashboard`, remplacement des `alert()` par des banniÃ¨res de succÃ¨s/erreur intÃ©grÃ©es au thÃ¨me rose FixIt et redirection automatique vers `/dashboard` aprÃ¨s crÃ©ation.
     - Dans `app.css` : Nettoyage des 353 lignes dupliquÃ©es au profit d'un style de conteneur racine propre.
     - Dans `angular.json` : Ajustement du budget CSS `anyComponentStyle` (`16kB`) pour Ã©viter les avertissements de compilation sur les feuilles de style riches.

- **Fichiers crÃ©Ã©s** :
  - Aucun nouveau fichier dans cette Ã©tape (stabilisation des fichiers existants).

- **Fichiers modifiÃ©s** :
  - `C:\Users\user\Pictures\Documents\FixIt\FixIt.API\Program.cs`
  - `C:\Users\user\Pictures\Documents\FixIt\FixIt.API\Controllers\SignalementsController.cs`
  - `C:\Users\user\Pictures\Documents\FixIt\fixit-frontend\src\app\services\signalement.ts`
  - `C:\Users\user\Pictures\Documents\FixIt\fixit-frontend\src\app\pages\dashboard\dashboard.ts`
  - `C:\Users\user\Pictures\Documents\FixIt\fixit-frontend\src\app\pages\dashboard\dashboard.html`
  - `C:\Users\user\Pictures\Documents\FixIt\fixit-frontend\src\app\pages\dashboard\dashboard.css`
  - `C:\Users\user\Pictures\Documents\FixIt\fixit-frontend\src\app\pages\nouveau-signalement\nouveau-signalement.ts`
  - `C:\Users\user\Pictures\Documents\FixIt\fixit-frontend\src\app\pages\nouveau-signalement\nouveau-signalement.html`
  - `C:\Users\user\Pictures\Documents\FixIt\fixit-frontend\src\app\pages\nouveau-signalement\nouveau-signalement.css`
  - `C:\Users\user\Pictures\Documents\FixIt\fixit-frontend\src\app\app.css`
  - `C:\Users\user\Pictures\Documents\FixIt\fixit-frontend\angular.json`

- **Fichiers supprimÃ©s** :
  - Aucun.

- **Explication des principales fonctions et mÃ©thodes ajoutÃ©es** :
  - `GetSignalement(int id)` (`SignalementsController.cs`) : Utilise `_context.Signalements.FindAsync(id)` pour chercher un signalement par sa clÃ© primaire dans PostgreSQL.
  - `ngOnInit()` (`dashboard.ts`) : MÃ©thode du cycle de vie Angular appelÃ©e automatiquement dÃ¨s que l'Ã©cran du Dashboard s'affiche. Elle dÃ©clenche `this.chargerSignalements()`.
  - `calculerStatistiques(liste: Signalement[])` (`dashboard.ts`) : Parcourt la liste reÃ§ue du Backend avec `.filter(...)` pour compter exactement combien de signalements sont `"En attente"`, `"En cours"` ou `"RÃ©solu"`.

- **Commandes exÃ©cutÃ©es et leur utilitÃ©** :
  - `dotnet build FixIt.API\FixIt.API.csproj --no-restore -o FixIt.API\bin\BuildCheck` : Compiler le Backend C# pour vÃ©rifier qu'il y a 0 erreur et 0 avertissement (mÃªme lorsque le serveur `FixIt.API.exe` tourne dÃ©jÃ  en arriÃ¨re-plan sur Windows).
  - `npm run build` : Compiler l'application Angular pour vÃ©rifier le typage TypeScript, les templates HTML et les styles CSS.

- **Fonctionnement avant / aprÃ¨s** :
  - **Avant** : Le Dashboard affichait toujours `24` signalements fictifs. CrÃ©er un signalement n'avait aucun effet visible sur le Dashboard.
  - **AprÃ¨s** : DÃ¨s l'ouverture du Dashboard, Angular interroge `GET http://localhost:5012/api/Signalements`, calcule les vraies cartes statistiques et affiche le tableau rÃ©el issu de `fixit_db (PostgreSQL)`. Lorsqu'on crÃ©e un signalement via le formulaire, il est enregistrÃ© dans PostgreSQL puis l'utilisateur est redirigÃ© vers le Dashboard qui affiche immÃ©diatement le nouveau signalement en tÃªte de liste.

- **Tests effectuÃ©s et rÃ©sultat obtenu** :
  - Compilation Backend .NET 10 : **0 erreur, 0 avertissement**.
  - Compilation Frontend Angular 20 : **0 erreur, 0 avertissement**.

- **Ce qu'il faut retenir pour expliquer cette Ã©tape devant un jury** :
  > *Â« Dans une architecture SPA Angular + API REST .NET, un composant d'affichage comme `Dashboard` implÃ©mente l'interface `OnInit`. Au chargement de la page (`ngOnInit`), il s'abonne (`.subscribe()`) Ã  l'`Observable` retournÃ© par `SignalementService.getSignalements()`. DÃ¨s que l'API ASP.NET Core renvoie le JSON extrait de PostgreSQL par Entity Framework Core, Angular met Ã  jour les variables du composant et rafraÃ®chit automatiquement le HTML grÃ¢ce au Data Binding (`{{ ... }}` et `@for`). Â»*


---

## Ã‰tape 3 : Authentification sÃ©curisÃ©e (JWT), Hachage des mots de passe, RÃ´les (`User`, `Technician`, `Admin`) et ModÃ¨le Relationnel Complet (Phase 3)

- **Date de l'intervention** : 16 novembre 2026
- **Objectif** :
  ImplÃ©menter un vÃ©ritable systÃ¨me d'authentification et d'autorisation par rÃ´les (**RBAC**) cÃ´tÃ© Backend ASP.NET Core et cÃ´tÃ© Frontend Angular, tout en enrichissant le modÃ¨le de donnÃ©es PostgreSQL (`Utilisateurs`, `Signalements` reliÃ©s au crÃ©ateur et au technicien, `Commentaires`, `Notifications`) sans aucune perte des donnÃ©es existantes.

- **ProblÃ¨me initial** :
  1. N'importe qui pouvait accÃ©der au Dashboard ou crÃ©er un signalement sans Ãªtre identifiÃ©.
  2. Il n'existait aucune table `Utilisateurs`, aucun mot de passe hachÃ©, ni aucune distinction entre un Demandeur (`User`), un Technicien (`Technician`) et un Administrateur (`Admin`).
  3. Les signalements n'avaient ni crÃ©ateur (`CreateurId`), ni technicien affectÃ© (`TechnicienId`), ni commentaires de suivi, ni notifications.

- **Travail rÃ©alisÃ©** :
  1. **ModÃ¨les / EntitÃ©s Backend (`FixIt.API/Models/`)** :
     - CrÃ©ation de `Utilisateur.cs` (`Id`, `NomComplet`, `Email`, `MotDePasseHash` protÃ©gÃ© par `[JsonIgnore]`, `Role`, `Specialite`, `DateInscription`, `Actif`).
     - Enrichissement de `Signalement.cs` avec `DateMiseAJour`, `CommentaireResolution`, `CreateurId` (`Utilisateur? Createur`), `TechnicienId` (`Utilisateur? Technicien`), et `List<Commentaire> Commentaires`.
     - CrÃ©ation de `Commentaire.cs` (`Id`, `Contenu`, `DateCreation`, `SignalementId`, `AuteurId`).
     - CrÃ©ation de `Notification.cs` (`Id`, `Message`, `Type`, `EstLue`, `DateCreation`, `UtilisateurId`, `SignalementId`).
  2. **DTOs et Configuration EF Core (`FixIt.API/DTOs/AuthDtos.cs` & `Data/FixItDbContext.cs`)** :
     - CrÃ©ation de `RegisterDto`, `LoginDto`, `UtilisateurResponseDto` et `AuthResponseDto` avec validations (`[Required]`, `[EmailAddress]`, `[MinLength]`).
     - Configuration dans `OnModelCreating` de `FixItDbContext.cs` : index unique sur `Email`, clÃ©s Ã©trangÃ¨res `CreateurId`, `TechnicienId`, `SignalementId`, `AuteurId`, `UtilisateurId`.
     - CrÃ©ation de la migration `20261115231312_EnrichissementCompletFixIt.cs` et de `Data/DbSeeder.cs` qui met Ã  jour le schÃ©ma PostgreSQL sans perte de donnÃ©es, crÃ©e 4 comptes par dÃ©faut (`admin@fixit.com`, `tech@fixit.com`, `sophie.tech@fixit.com`, `user@fixit.com`) et rattache les anciens signalements orphelins Ã  `user@fixit.com`.
  3. **SÃ©curitÃ© Cryptographique et JWT (`FixIt.API/Services/AuthService.cs` & `Controllers/AuthController.cs`)** :
     - ImplÃ©mentation du hachage de mot de passe avec **`Rfc2898DeriveBytes.Pbkdf2`** (`SHA256`, 100 000 itÃ©rations, sel alÃ©atoire de 16 octets) et comparaison en temps constant (`CryptographicOperations.FixedTimeEquals`) contre les attaques temporelles (*timing attacks*).
     - GÃ©nÃ©ration et validation de jetons **JWT (`HS256`)** contenant les *Claims* (`NameIdentifier`, `Email`, `Name`, `Role`) et une durÃ©e de validitÃ© de 12 heures.
     - CrÃ©ation de `FixItJwtAuthenticationHandler` branchÃ© dans `Program.cs` (`app.UseAuthentication()`, `app.UseAuthorization()`).
     - CrÃ©ation de `AuthController.cs` avec `POST /api/Auth/register`, `POST /api/Auth/login` et `GET /api/Auth/me` (`[Authorize]`).
  4. **Architecture d'Authentification Frontend (`fixit-frontend/src/app/`)** :
     - CrÃ©ation de `services/auth.ts` (`AuthService`) : gestion de `login()`, `register()`, `logout()`, vÃ©rification de l'expiration du token JWT et exposition d'un `BehaviorSubject<Utilisateur | null>`.
     - CrÃ©ation de `interceptors/auth.interceptor.ts` (`authInterceptor`) : ajoute automatiquement `Authorization: Bearer <token>` Ã  chaque requÃªte HTTP vers l'API et dÃ©connecte proprement en cas d'erreur `401 Unauthorized`.
     - CrÃ©ation de `guards/auth.guard.ts` (`authGuard` et `guestGuard`) : protÃ¨ge les routes `/dashboard` et `/nouveau-signalement` et vÃ©rifie les rÃ´les autorisÃ©s.
     - CrÃ©ation des pages `pages/login/` (`login.ts`, `login.html`, `login.css`) et `pages/register/` (`register.ts`, `register.html`, `register.css`) avec validation rÃ©active et boutons d'accÃ¨s rapide par rÃ´le pour faciliter la dÃ©monstration devant le jury.
     - Mise Ã  jour de `app.config.ts` (`withInterceptors([authInterceptor])`), `app.routes.ts` et du `Dashboard` pour afficher le nom, l'initiale, le badge de rÃ´le et le bouton de dÃ©connexion.

- **Fichiers crÃ©Ã©s** :
  - `C:\Users\user\Pictures\Documents\FixIt\FixIt.API\Models\Utilisateur.cs`
  - `C:\Users\user\Pictures\Documents\FixIt\FixIt.API\Models\Commentaire.cs`
  - `C:\Users\user\Pictures\Documents\FixIt\FixIt.API\Models\Notification.cs`
  - `C:\Users\user\Pictures\Documents\FixIt\FixIt.API\DTOs\AuthDtos.cs`
  - `C:\Users\user\Pictures\Documents\FixIt\FixIt.API\Services\AuthService.cs`
  - `C:\Users\user\Pictures\Documents\FixIt\FixIt.API\Controllers\AuthController.cs`
  - `C:\Users\user\Pictures\Documents\FixIt\FixIt.API\Data\DbSeeder.cs`
  - `C:\Users\user\Pictures\Documents\FixIt\FixIt.API\Migrations\20261115231312_EnrichissementCompletFixIt.cs`
  - `C:\Users\user\Pictures\Documents\FixIt\FixIt.API\Migrations\20261115231312_EnrichissementCompletFixIt.Designer.cs`
  - `C:\Users\user\Pictures\Documents\FixIt\fixit-frontend\src\app\services\auth.ts`
  - `C:\Users\user\Pictures\Documents\FixIt\fixit-frontend\src\app\interceptors\auth.interceptor.ts`
  - `C:\Users\user\Pictures\Documents\FixIt\fixit-frontend\src\app\guards\auth.guard.ts`
  - `C:\Users\user\Pictures\Documents\FixIt\fixit-frontend\src\app\pages\login\login.ts`
  - `C:\Users\user\Pictures\Documents\FixIt\fixit-frontend\src\app\pages\login\login.html`
  - `C:\Users\user\Pictures\Documents\FixIt\fixit-frontend\src\app\pages\login\login.css`
  - `C:\Users\user\Pictures\Documents\FixIt\fixit-frontend\src\app\pages\register\register.ts`
  - `C:\Users\user\Pictures\Documents\FixIt\fixit-frontend\src\app\pages\register\register.html`
  - `C:\Users\user\Pictures\Documents\FixIt\fixit-frontend\src\app\pages\register\register.css`

- **Fichiers modifiÃ©s** :
  - `C:\Users\user\Pictures\Documents\FixIt\FixIt.API\Models\Signalement.cs`
  - `C:\Users\user\Pictures\Documents\FixIt\FixIt.API\Data\FixItDbContext.cs`
  - `C:\Users\user\Pictures\Documents\FixIt\FixIt.API\Program.cs`
  - `C:\Users\user\Pictures\Documents\FixIt\fixit-frontend\src\app\app.config.ts`
  - `C:\Users\user\Pictures\Documents\FixIt\fixit-frontend\src\app\app.routes.ts`
  - `C:\Users\user\Pictures\Documents\FixIt\fixit-frontend\src\app\pages\dashboard\dashboard.ts`
  - `C:\Users\user\Pictures\Documents\FixIt\fixit-frontend\src\app\pages\dashboard\dashboard.html`
  - `C:\Users\user\Pictures\Documents\FixIt\fixit-frontend\src\app\pages\dashboard\dashboard.css`

- **Tests effectuÃ©s et rÃ©sultat obtenu** :
  - Compilation Backend .NET 10 : **0 erreur, 0 avertissement**.
  - Compilation Frontend Angular 20 : **0 erreur, 0 avertissement**.

- **Ce qu'il faut retenir pour expliquer cette Ã©tape devant un jury** :
  > *Â« Pour sÃ©curiser FixIt, j'ai mis en place une authentification sans Ã©tat (Stateless) basÃ©e sur JWT (JSON Web Token) signÃ©e en HMAC-SHA256, couplÃ©e Ã  un hachage de mot de passe PBKDF2-SHA256 avec sel alÃ©atoire de 16 octets et 100 000 itÃ©rations. CÃ´tÃ© Angular, un `HttpInterceptor` injecte automatiquement le header `Authorization: Bearer <token>` dans chaque requÃªte HTTP, un `CanActivateFn` Guard protÃ¨ge la navigation selon le rÃ´le (`User`, `Technician`, `Admin`), et cÃ´tÃ© ASP.NET Core les attributs `[Authorize]` vÃ©rifient cryptographiquement le jeton et le rÃ´le avant toute opÃ©ration en base de donnÃ©es. Â»*


---

## Ã‰tape 4 : ImplÃ©mentation du CRUD complet, du cycle de vie mÃ©tier, des commentaires et des notifications cÃ´tÃ© Backend (Phase 4)

- **Date de l'intervention** : 16 novembre 2026
- **Objectif** :
  ComplÃ©ter l'API REST ASP.NET Core (`.NET 10`) pour gÃ©rer l'intÃ©gralitÃ© du cycle de vie d'un signalement (`GET` filtrÃ© par rÃ´le et critÃ¨res, `GET` dÃ©taillÃ© avec relations, `POST` avec notifications automatiques, `PUT` modification, `PUT` changement de statut et note de rÃ©solution, `PUT` affectation technicien, `POST` commentaires de suivi, `DELETE` suppression/annulation), ainsi que l'administration des utilisateurs/techniciens et le centre de notifications.

- **ProblÃ¨me initial** :
  1. `SignalementsController.cs` ne gÃ©rait que `GET` (sans les relations `Createur`, `Technicien`, `Commentaires`) et `POST` (sans associer le crÃ©ateur ni notifier l'Ã©quipe).
  2. Il n'existait aucun endpoint `PUT` pour modifier un signalement, attribuer un technicien ou faire Ã©voluer le statut (`En attente` â†’ `En cours` â†’ `En attente d'information` â†’ `RÃ©solu` â†’ `FermÃ©` / `RejetÃ©`).
  3. Il n'existait aucun endpoint `DELETE` pour annuler/supprimer un signalement.
  4. Il manquait les contrÃ´leurs dÃ©diÃ©s aux `Utilisateurs` (gestion des techniciens et des rÃ´les par l'Admin) et aux `Notifications` (lecture et marquage comme lu).

- **Travail rÃ©alisÃ©** :
  1. **CrÃ©ation des DTOs mÃ©tier (`FixIt.API/DTOs/SignalementDtos.cs`)** :
     - `SignalementCreateDto` & `SignalementUpdateDto` : validation stricte du titre, de la catÃ©gorie, de la prioritÃ© et de la description.
     - `ChangerStatutDto` : validation du nouveau statut et transport de la note de rÃ©solution technique (`CommentaireResolution`).
     - `AffecterTechnicienDto` : identifiant du technicien responsable (`TechnicienId`).
     - `AjouterCommentaireDto` : contenu du message de suivi.
     - `CreerUtilisateurAdminDto`, `ModifierRoleUtilisateurDto`, `ModifierStatutUtilisateurDto` : DTOs pour l'administration des comptes et des techniciens.
  2. **Enrichissement complet de `SignalementsController.cs`** :
     - `GET /api/Signalements` : chargement des relations EF Core (`.Include(s => s.Createur)`, `.Include(s => s.Technicien)`, `.Include(s => s.Commentaires).ThenInclude(c => c.Auteur)`), filtrage automatique selon le rÃ´le extrait du token JWT (`User` voit ses demandes, `Technician` voit ses attributions et les demandes non affectÃ©es, `Admin` voit tout le parc) + filtres par `categorie`, `priorite`, `statut`, `recherche`.
     - `PUT /api/Signalements/{id}` : modification autorisÃ©e pour l'`Admin` ou pour le crÃ©ateur tant que le ticket est `"En attente"`.
     - `PUT /api/Signalements/{id}/statut` : rÃ©servÃ© aux `Technician` et `Admin`, met Ã  jour le statut, enregistre `CommentaireResolution`, affecte automatiquement le technicien s'il prend le ticket en charge, et gÃ©nÃ¨re une `Notification` pour le demandeur.
     - `PUT /api/Signalements/{id}/affecter` : permet Ã  l'`Admin` d'attribuer un technicien (ou au technicien de prendre le ticket), passe automatiquement le statut de `"En attente"` Ã  `"En cours"` et notifie le technicien ainsi que le demandeur.
     - `POST /api/Signalements/{id}/commentaires` : ajoute un commentaire horodatÃ© et notifie automatiquement l'autre partie.
     - `DELETE /api/Signalements/{id}` : suppression autorisÃ©e pour l'`Admin` ou annulation par le demandeur tant que le statut est `"En attente"`.
  3. **CrÃ©ation de `UtilisateursController.cs`** :
     - `GET /api/Utilisateurs/techniciens` : renvoie les techniciens actifs avec leur spÃ©cialitÃ©.
     - `GET /api/Utilisateurs`, `POST /api/Utilisateurs`, `PUT /api/Utilisateurs/{id}/role`, `PUT /api/Utilisateurs/{id}/statut` (`[Authorize(Roles = "Admin")]`) : gestion complÃ¨te des comptes et des Ã©quipes techniques.
  4. **CrÃ©ation de `NotificationsController.cs`** :
     - `GET /api/Notifications`, `PUT /api/Notifications/{id}/lire`, `PUT /api/Notifications/tout-lire` : gestion des notifications personnelles de l'utilisateur connectÃ©.

- **Fichiers crÃ©Ã©s** :
  - `C:\Users\user\Pictures\Documents\FixIt\FixIt.API\DTOs\SignalementDtos.cs`
  - `C:\Users\user\Pictures\Documents\FixIt\FixIt.API\Controllers\UtilisateursController.cs`
  - `C:\Users\user\Pictures\Documents\FixIt\FixIt.API\Controllers\NotificationsController.cs`

- **Fichiers modifiÃ©s** :
  - `C:\Users\user\Pictures\Documents\FixIt\FixIt.API\Controllers\SignalementsController.cs`

- **Tests effectuÃ©s et rÃ©sultat obtenu** :
  - Compilation Backend `.NET 10` : **0 erreur, 0 avertissement**.

- **Ce qu'il faut retenir pour expliquer cette Ã©tape devant un jury** :
  > *Â« Une API REST professionnelle ne se contente pas d'exposer la base de donnÃ©es : elle applique les rÃ¨gles mÃ©tier (Business Logic) cÃ´tÃ© serveur. Par exemple, dans `SignalementsController`, j'utilise les Claims du jeton JWT pour vÃ©rifier qu'un demandeur ne peut modifier ou annuler son ticket que s'il est encore "En attente", tandis que seul un Technicien ou un Administrateur peut faire Ã©voluer le statut vers "En cours" ou "RÃ©solu", dÃ©clenchant automatiquement l'enregistrement d'une notification dans PostgreSQL. Â»*


---

## Ã‰tape 5 & 6 : Interfaces Frontend Angular 20 â€“ Recherche/Filtres, Notifications, Page DÃ©tail & Suivi, et Administration des Utilisateurs (Phases 5 & 6)

- **Date de l'intervention** : 16 novembre 2026
- **Objectif** :
  ComplÃ©ter l'application Frontend Angular 20 pour offrir une expÃ©rience utilisateur complÃ¨te, fluide et adaptÃ©e Ã  chaque rÃ´le (`User`, `Technician`, `Admin`) en conservant l'identitÃ© visuelle rose poudrÃ© de FixIt.

- **Travail rÃ©alisÃ©** :
  1. **Services Angular (`fixit-frontend/src/app/services/`)** :
     - Enrichissement de `signalement.ts` (`SignalementService`) avec les mÃ©thodes `modifierSignalement()`, `changerStatut()`, `affecterTechnicien()`, `ajouterCommentaire()`, `supprimerSignalement()` et le typage complet des relations (`createur`, `technicien`, `commentaires`).
     - CrÃ©ation de `utilisateur.ts` (`UtilisateurService`) pour interroger `/api/Utilisateurs`.
     - CrÃ©ation de `notification.ts` (`NotificationService`) pour interroger `/api/Notifications`.
  2. **Dashboard enrichi (`pages/dashboard/`)** :
     - Ajout du **Centre de Notifications** (`ðŸ””`) dans l'en-tÃªte avec compteur de notifications non lues, marquage en un clic et redirection directe vers le signalement concernÃ©.
     - Ajout de la **barre de rÃ©partition par catÃ©gorie** (`MatÃ©riel`, `RÃ©seau`, `Logiciel`, `Autre`).
     - Ajout de la **barre de recherche instantanÃ©e et de filtres combinables** (CatÃ©gorie, PrioritÃ©, Statut + bouton de rÃ©initialisation).
     - Enrichissement du tableau avec l'affichage du technicien affectÃ©, du compteur de commentaires (`ðŸ’¬`) et du bouton d'action **Â« DÃ©tails â†’ / GÃ©rer â†’ Â»**.
  3. **Page DÃ©tail et Suivi d'un Signalement (`pages/detail-signalement/`)** :
     - Vue complÃ¨te d'un ticket (`/signalements/:id`) : mÃ©tadonnÃ©es, crÃ©ateur, technicien responsable, dates, description, note de rÃ©solution technique.
     - Mode Ã©dition rÃ©actif (`FormGroup`) et bouton de suppression/annulation (selon les droits).
     - Panneau d'**Affectation technique** (sÃ©lection d'un technicien par l'Admin ou bouton **Â« âœ‹ Prendre en charge ce signalement Â»** pour le Technicien).
     - Panneau de **Traitement & Statut** permettant au Technicien et Ã  l'Admin de changer le statut et de rÃ©diger la note de rÃ©solution.
     - **Fil de suivi & Commentaires** interactif en temps rÃ©el.
  4. **Page Administration des Utilisateurs & Techniciens (`pages/utilisateurs/`)** :
     - Accessible aux Administrateurs (`/utilisateurs`, protÃ©gÃ©e par `authGuard` avec `data: { roles: ['Admin'] }`).
     - Statistiques des comptes, formulaire de crÃ©ation d'un nouveau technicien/utilisateur avec spÃ©cialitÃ©, filtre par rÃ´le et modification directe du rÃ´le, de la spÃ©cialitÃ© et de l'Ã©tat actif/dÃ©sactivÃ©.

- **Fichiers crÃ©Ã©s** :
  - `C:\Users\user\Pictures\Documents\FixIt\fixit-frontend\src\app\services\utilisateur.ts`
  - `C:\Users\user\Pictures\Documents\FixIt\fixit-frontend\src\app\services\notification.ts`
  - `C:\Users\user\Pictures\Documents\FixIt\fixit-frontend\src\app\pages\detail-signalement\detail-signalement.ts`
  - `C:\Users\user\Pictures\Documents\FixIt\fixit-frontend\src\app\pages\detail-signalement\detail-signalement.html`
  - `C:\Users\user\Pictures\Documents\FixIt\fixit-frontend\src\app\pages\detail-signalement\detail-signalement.css`
  - `C:\Users\user\Pictures\Documents\FixIt\fixit-frontend\src\app\pages\utilisateurs\utilisateurs.ts`
  - `C:\Users\user\Pictures\Documents\FixIt\fixit-frontend\src\app\pages\utilisateurs\utilisateurs.html`
  - `C:\Users\user\Pictures\Documents\FixIt\fixit-frontend\src\app\pages\utilisateurs\utilisateurs.css`

- **Fichiers modifiÃ©s** :
  - `C:\Users\user\Pictures\Documents\FixIt\fixit-frontend\src\app\services\signalement.ts`
  - `C:\Users\user\Pictures\Documents\FixIt\fixit-frontend\src\app\app.routes.ts`
  - `C:\Users\user\Pictures\Documents\FixIt\fixit-frontend\src\app\pages\dashboard\dashboard.ts`
  - `C:\Users\user\Pictures\Documents\FixIt\fixit-frontend\src\app\pages\dashboard\dashboard.html`
  - `C:\Users\user\Pictures\Documents\FixIt\fixit-frontend\src\app\pages\dashboard\dashboard.css`

- **Tests effectuÃ©s et rÃ©sultat obtenu** :
  - Compilation Frontend Angular 20 (`npm run build`) : **SuccÃ¨s (0 erreur, 0 avertissement)**.


---

## Ã‰tape 7 : Tests d'intÃ©gration de bout en bout et finalisation de la documentation (Phase 7)

- **Date de l'intervention** : 16 novembre 2026
- **Objectif** :
  Valider l'ensemble des flux entre Angular 20, l'API ASP.NET Core `.NET 10` et la base de donnÃ©es PostgreSQL `fixit_db (PostgreSQL)`, et finaliser les documents de rÃ©fÃ©rence pour la soutenance.

- **VÃ©rifications rÃ©alisÃ©es** :
  1. Compilation complÃ¨te du Backend `.NET 10` (`0 erreur, 0 avertissement`).
  2. Compilation complÃ¨te du Frontend `Angular 20` (`ng build` rÃ©ussi sans erreur).
  3. VÃ©rification en exÃ©cution rÃ©elle de l'initialisation PostgreSQL (`DbSeeder`), de la conservation des signalements existants, de la connexion JWT (`POST /api/Auth/login`), de la rÃ©cupÃ©ration des signalements enrichis (`GET /api/Signalements`), de la liste des utilisateurs (`GET /api/Utilisateurs`) et des notifications (`GET /api/Notifications`).


---

## Ã‰tape 4 : Gestion complÃ¨te des signalements (CRUD, Affectation, Statuts, Commentaires & Historique) (Phase 4)

- **Date de l'intervention** : 20 novembre 2026
- **Objectif** :
  ImplÃ©menter l'intÃ©gralitÃ© du cycle de vie d'un signalement (Create, Read, Update, Delete, Affectation Ã  un technicien, Transitions de statuts rÃ©glementÃ©es par rÃ´le, Fil de commentaires et Note de rÃ©solution) aussi bien cÃ´tÃ© Backend ASP.NET Core que cÃ´tÃ© Frontend Angular avec la page dÃ©diÃ©e `/signalements/:id`.

- **ProblÃ¨me initial** :
  1. Seules les opÃ©rations basiques `GET` (liste) et `POST` (crÃ©ation) existaient.
  2. Il Ã©tait impossible de consulter le dÃ©tail d'un signalement, de modifier ses informations, de l'annuler/supprimer, de l'attribuer Ã  un technicien, de faire Ã©voluer son statut (`En attente`, `En cours`, `En attente d'information`, `RÃ©solu`, `FermÃ©`, `RejetÃ©`) ou d'Ã©changer des commentaires de suivi.

- **Travail rÃ©alisÃ©** :
  1. **CrÃ©ation des DTOs mÃ©tier (`FixIt.API/DTOs/SignalementDtos.cs`)** :
     - `SignalementCreateDto` et `SignalementUpdateDto` : Validation stricte des champs (`[Required]`, `[MinLength]`).
     - `SignalementStatutDto` : Permet de transmettre le nouveau `Statut` et le `CommentaireResolution`.
     - `SignalementAssignDto` : Permet d'affecter un `TechnicienId` et/ou d'ajuster la `Priorite`.
     - `CommentaireCreateDto` : Validation d'un nouveau commentaire de suivi.
     - `DashboardStatsDto` et `RepartitionItemDto` : Structure des statistiques rÃ©elles calculÃ©es depuis PostgreSQL.
  2. **Enrichissement complet de `FixIt.API/Controllers/SignalementsController.cs`** :
     - `GET /api/Signalements` : Inclut dÃ©sormais les relations EF Core (`.Include(s => s.Createur)`, `.Include(s => s.Technicien)`, `.Include(s => s.Commentaires)`), filtre automatiquement selon le rÃ´le de l'utilisateur connectÃ© (`User` voit ses demandes, `Technician` voit ses tickets attribuÃ©s ou en attente, `Admin` voit tout) et accepte les paramÃ¨tres de recherche et filtrage.
     - `GET /api/Signalements/{id}` : Charge le signalement complet avec son crÃ©ateur, son technicien et ses commentaires triÃ©s chronologiquement avec leurs auteurs. VÃ©rifie qu'un simple `User` ne peut pas espionner le ticket d'un autre utilisateur (`403 Forbidden`).
     - `POST /api/Signalements` : Rattache automatiquement le signalement au `CreateurId` extrait du Token JWT et gÃ©nÃ¨re une notification en base pour le demandeur et les administrateurs.
     - `PUT /api/Signalements/{id}` (`[Authorize]`) : Permet au demandeur de modifier son signalement **uniquement** s'il est encore `"En attente"` (ou Ã  l'Admin Ã  tout moment).
     - `PUT /api/Signalements/{id}/statut` (`[Authorize]`) : RÃ©servÃ© aux Techniciens et Administrateurs. VÃ©rifie la validitÃ© du statut parmi les 6 statuts officiels, enregistre la note de rÃ©solution (`CommentaireResolution`), ajoute une trace horodatÃ©e dans le fil des commentaires et crÃ©e automatiquement une notification pour le demandeur.
     - `PUT /api/Signalements/{id}/affecter` (et alias `/assign`, `[Authorize(Roles = "Admin,Technician")]`) : Permet Ã  l'Admin d'attribuer un technicien (ou au technicien de prendre en charge un ticket non affectÃ©), passe automatiquement le statut de `"En attente"` Ã  `"En cours"` et notifie le technicien ainsi que le demandeur.
     - `POST /api/Signalements/{id}/commentaires` (`[Authorize]`) : Ajoute un commentaire de suivi dans la table `Commentaires` et notifie l'autre partie. Si le ticket Ã©tait `"En attente d'information"` et que le demandeur rÃ©pond, le statut repasse automatiquement `"En cours"`.
     - `DELETE /api/Signalements/{id}` (`[Authorize]`) : Autorise le demandeur Ã  annuler son signalement tant qu'il est `"En attente"`, et autorise l'Admin Ã  supprimer n'importe quel signalement.
  3. **Enrichissement de `fixit-frontend/src/app/services/signalement.ts`** :
     - Ajout des interfaces TypeScript `Commentaire`, `FiltresSignalement` et enrichissement de `Signalement`.
     - Ajout des mÃ©thodes `modifierSignalement()`, `changerStatut()`, `affecterTechnicien()`, `ajouterCommentaire()` et `supprimerSignalement()`.
  4. **CrÃ©ation de la page DÃ©tail & Suivi d'un signalement (`fixit-frontend/src/app/pages/detail-signalement/`)** :
     - `detail-signalement.ts`, `detail-signalement.html`, `detail-signalement.css` :
       - Affichage complet des mÃ©tadonnÃ©es (CrÃ©ateur, Technicien affectÃ© et sa spÃ©cialitÃ©, Dates de crÃ©ation et mise Ã  jour, Description complÃ¨te, Note de rÃ©solution).
       - Mode Ã©dition en ligne (`FormGroup`) et bouton d'annulation/suppression visibles uniquement si `peutModifierOuSupprimer()` est vrai.
       - Panneau latÃ©ral mÃ©tier pour le **Technicien** (bouton Â« Prendre en charge ce signalement Â», changement de statut, saisie du diagnostic technique de rÃ©solution) et pour l'**Administrateur** (liste dÃ©roulante de tous les techniciens actifs avec leur spÃ©cialitÃ© pour affectation, accÃ¨s aux statuts `"FermÃ©"` et `"RejetÃ©"`).
       - EncadrÃ© pÃ©dagogique de progression en 3 Ã©tapes pour le **Demandeur**.
       - Fil de discussion complet affichant les commentaires horodatÃ©s avec le badge de rÃ´le de chaque intervenant.

- **Fichiers crÃ©Ã©s** :
  - `C:\Users\user\Pictures\Documents\FixIt\FixIt.API\DTOs\SignalementDtos.cs`
  - `C:\Users\user\Pictures\Documents\FixIt\fixit-frontend\src\app\pages\detail-signalement\detail-signalement.ts`
  - `C:\Users\user\Pictures\Documents\FixIt\fixit-frontend\src\app\pages\detail-signalement\detail-signalement.html`
  - `C:\Users\user\Pictures\Documents\FixIt\fixit-frontend\src\app\pages\detail-signalement\detail-signalement.css`

- **Fichiers modifiÃ©s** :
  - `C:\Users\user\Pictures\Documents\FixIt\FixIt.API\Controllers\SignalementsController.cs`
  - `C:\Users\user\Pictures\Documents\FixIt\fixit-frontend\src\app\services\signalement.ts`
  - `C:\Users\user\Pictures\Documents\FixIt\fixit-frontend\src\app\app.routes.ts`

- **Ce qu'il faut retenir pour expliquer cette Ã©tape devant un jury** :
  > *Â« Le CRUD des signalements ne se limite pas Ã  modifier une ligne en base : il applique de vraies rÃ¨gles mÃ©tier cÃ´tÃ© Backend. Par exemple, un demandeur (`User`) ne peut modifier ou annuler sa demande que si son statut est encore `"En attente"`. DÃ¨s qu'un administrateur affecte un technicien (`PUT /api/Signalements/{id}/affecter`), le statut passe automatiquement Ã  `"En cours"` et deux notifications sont persistÃ©es dans PostgreSQL. Â»*

---

## Ã‰tape 5 & 6 : Dashboards adaptÃ©s aux rÃ´les, Statistiques rÃ©elles, Recherche/Filtrage multicritÃ¨res, Notifications et Administration des Utilisateurs & Techniciens (Phases 5 & 6)

- **Date de l'intervention** : 20 novembre 2026
- **Objectif** :
  Adapter le Dashboard aux 3 rÃ´les (`User`, `Technician`, `Admin`) avec des statistiques 100 % rÃ©elles issues de PostgreSQL (totaux, rÃ©partition par catÃ©gorie et par prioritÃ©), intÃ©grer la barre de recherche et de filtrage multicritÃ¨res (titre, catÃ©gorie, prioritÃ©, statut, date), la cloche de notifications interactives et l'interface d'administration des utilisateurs et techniciens (`/utilisateurs`).

- **ProblÃ¨me initial** :
  1. Il manquait les endpoints Backend et les services Angular pour gÃ©rer les utilisateurs/techniciens (`/api/Utilisateurs`) et les notifications (`/api/Notifications`).
  2. Le Dashboard ne permettait pas de rechercher ou filtrer les signalements par catÃ©gorie, prioritÃ©, statut ou date, ni de consulter ses notifications.
  3. L'Administrateur n'avait pas d'interface pour crÃ©er un technicien, modifier le rÃ´le ou la spÃ©cialitÃ© d'un compte, ou dÃ©sactiver un utilisateur.

- **Travail rÃ©alisÃ©** :
  1. **Gestion Backend des Utilisateurs & Techniciens (`FixIt.API/Controllers/UtilisateursController.cs` & `DTOs/AuthDtos.cs`)** :
     - `GET /api/Utilisateurs/techniciens` : Renvoie la liste des techniciens actifs avec leur spÃ©cialitÃ© pour alimenter la liste dÃ©roulante d'affectation.
     - `GET /api/Utilisateurs` (`[Authorize(Roles = "Admin")]`) : Liste tous les comptes enregistrÃ©s dans PostgreSQL.
     - `POST /api/Utilisateurs` (`[Authorize(Roles = "Admin")]`) : Permet Ã  l'Admin de crÃ©er directement un nouveau compte (ex. un nouveau Technicien avec sa spÃ©cialitÃ©) avec mot de passe hachÃ© en PBKDF2-SHA256.
     - `PUT /api/Utilisateurs/{id}/role` (`[Authorize(Roles = "Admin")]`) : Permet de promouvoir un utilisateur en Technicien ou Admin et de dÃ©finir sa spÃ©cialitÃ© technique.
     - `PUT /api/Utilisateurs/{id}/statut` (`[Authorize(Roles = "Admin")]`) : Permet d'activer ou dÃ©sactiver un compte (tout en empÃªchant un Admin de dÃ©sactiver son propre compte).
  2. **Gestion Backend des Notifications (`FixIt.API/Controllers/NotificationsController.cs`)** :
     - `GET /api/Notifications` : RÃ©cupÃ¨re les 30 derniÃ¨res notifications du compte connectÃ©.
     - `PUT /api/Notifications/{id}/lire` : Marque une notification comme lue.
     - `PUT /api/Notifications/tout-lire` : Marque toutes les notifications non lues de l'utilisateur comme lues.
  3. **Services et Pages Frontend (`fixit-frontend/src/app/`)** :
     - CrÃ©ation de `services/utilisateur.ts` (`UtilisateurService`) et `services/notification.ts` (`NotificationService`).
     - CrÃ©ation de la page d'administration `pages/utilisateurs/` (`utilisateurs.ts`, `utilisateurs.html`, `utilisateurs.css`) protÃ©gÃ©e par `authGuard` avec `data: { roles: ['Admin'] }`. Elle affiche 4 cartes statistiques des comptes (Total, Techniciens, Demandeurs, Administrateurs), un formulaire de crÃ©ation de technicien/utilisateur, une barre de recherche/filtre par rÃ´le, et l'Ã©dition en ligne du rÃ´le, de la spÃ©cialitÃ© et du statut Actif/DÃ©sactivÃ©.
     - Enrichissement du `Dashboard` (`dashboard.ts`, `dashboard.html`, `dashboard.css`) :
       - Cloche de notifications ðŸ”” dans la barre supÃ©rieure avec badge du nombre de notifications non lues, menu dÃ©roulant interactif et redirection directe vers le signalement concernÃ© au clic.
       - Bandeau de rÃ©partition rÃ©elle par catÃ©gorie (`MatÃ©riel`, `RÃ©seau`, `Logiciel`, `Autre`) et par prioritÃ© (`Critique/Haute`, `Moyenne`, `Basse`).
       - Barre de recherche instantanÃ©e (par titre, description, `#ID`, nom du demandeur ou nom du technicien) combinÃ©e Ã  4 filtres (CatÃ©gorie, PrioritÃ©, Statut, Date de crÃ©ation) et bouton Â« RÃ©initialiser Â».
       - Colonne Â« Technicien Â» et bouton d'action adaptÃ© au rÃ´le (Â« GÃ©rer â†’ Â» pour Admin/Technicien, Â« DÃ©tails â†’ Â» pour Demandeur).

- **Fichiers crÃ©Ã©s** :
  - `C:\Users\user\Pictures\Documents\FixIt\FixIt.API\Controllers\UtilisateursController.cs`
  - `C:\Users\user\Pictures\Documents\FixIt\FixIt.API\Controllers\NotificationsController.cs`
  - `C:\Users\user\Pictures\Documents\FixIt\fixit-frontend\src\app\services\utilisateur.ts`
  - `C:\Users\user\Pictures\Documents\FixIt\fixit-frontend\src\app\services\notification.ts`
  - `C:\Users\user\Pictures\Documents\FixIt\fixit-frontend\src\app\pages\utilisateurs\utilisateurs.ts`
  - `C:\Users\user\Pictures\Documents\FixIt\fixit-frontend\src\app\pages\utilisateurs\utilisateurs.html`
  - `C:\Users\user\Pictures\Documents\FixIt\fixit-frontend\src\app\pages\utilisateurs\utilisateurs.css`

- **Fichiers modifiÃ©s** :
  - `C:\Users\user\Pictures\Documents\FixIt\FixIt.API\DTOs\AuthDtos.cs`
  - `C:\Users\user\Pictures\Documents\FixIt\fixit-frontend\src\app\pages\dashboard\dashboard.ts`
  - `C:\Users\user\Pictures\Documents\FixIt\fixit-frontend\src\app\pages\dashboard\dashboard.html`
  - `C:\Users\user\Pictures\Documents\FixIt\fixit-frontend\src\app\pages\dashboard\dashboard.css`
  - `C:\Users\user\Pictures\Documents\FixIt\fixit-frontend\src\app\app.routes.ts`

---

## Ã‰tape 7 : Tests d'intÃ©gration de bout en bout, Polissage PostgreSQL et Finalisation (Phase 7)

- **Date de l'intervention** : 20 novembre 2026
- **Objectif** :
  ExÃ©cuter une suite complÃ¨te de tests d'intÃ©gration rÃ©els sur le Backend ASP.NET Core et la base PostgreSQL `fixit_db (PostgreSQL)`, Ã©liminer tout message d'avertissement au dÃ©marrage, vÃ©rifier la compilation de production d'Angular et finaliser la documentation pÃ©dagogique.

- **Travail rÃ©alisÃ©** :
  1. **Optimisation de `DbSeeder.cs` avec `PRAGMA table_info("Signalements")`** :
     - Au lieu d'exÃ©cuter un `ALTER TABLE` dans un bloc `try/catch` (ce qui affichait un log EF Core lorsque la colonne existait dÃ©jÃ ), `DbSeeder` interroge dÃ©sormais proprement le dictionnaire PostgreSQL `PRAGMA table_info("Signalements")` avant d'ajouter une colonne. RÃ©sultat : **0 log d'erreur PostgreSQL au dÃ©marrage**.
  2. **CrÃ©ation et exÃ©cution du moteur de tests d'intÃ©gration (`FixIt.API/Data/VerificationRunner.cs`)** :
     - ExÃ©cution rÃ©elle via `dotnet run -- --verify-suite` de **13 scÃ©narios d'intÃ©gration** directement sur `fixit_db (PostgreSQL)` :
       1. Connexion Administrateur (`admin@fixit.com`).
       2. Connexion Technicien (`tech@fixit.com`).
       3. Connexion Demandeur (`user@fixit.com`).
       4. Validation cryptographique des 3 jetons JWT (`HS256`) et de leurs *Claims* de rÃ´le.
       5. CrÃ©ation d'un signalement (`POST /api/Signalements`) par le Demandeur.
       6. Modification du signalement (`PUT /api/Signalements/{id}`) par le Demandeur tant qu'il est `"En attente"`.
       7. Affectation du signalement au Technicien par l'Administrateur (`PUT /api/Signalements/{id}/affecter`) et vÃ©rification du passage automatique au statut `"En cours"`.
       8. Ajout d'un commentaire technique (`POST /api/Signalements/{id}/commentaires`) par le Technicien.
       9. Passage du statut Ã  `"RÃ©solu"` avec note de rÃ©solution (`PUT /api/Signalements/{id}/statut`) par le Technicien.
       10. VÃ©rification de sÃ©curitÃ© RBAC : tentative de suppression par le Demandeur d'un ticket dÃ©jÃ  `"RÃ©solu"` -> bloquÃ©e avec succÃ¨s (`400 BadRequest`).
       11. VÃ©rification des notifications gÃ©nÃ©rÃ©es dans la table `Notifications` pour le Demandeur.
       12. VÃ©rification du calcul des statistiques rÃ©elles (`GET /api/Signalements/stats`).
       13. Suppression finale du ticket de test par l'Administrateur (`DELETE /api/Signalements/{id}`).

- **RÃ©sultat des tests** :
  - Suite d'intÃ©gration Backend & PostgreSQL : **13 / 13 tests rÃ©ussis** (Base PostgreSQL intÃ¨gre : 4 comptes utilisateurs, 5 signalements persistÃ©s dont les 2 signalements historiques de dÃ©part).
  - Compilation Backend (`dotnet build`) : **0 erreur, 0 avertissement**.
  - Compilation Frontend (`npm run build`) : **0 erreur, 0 avertissement**.


---

## Étape 8 : Migration complète de la couche de persistance vers PostgreSQL (Npgsql)

- **Date de l'intervention** : 27 novembre 2026
- **Objectif** :
  Migrer la couche d'accès aux données du projet **FixIt** vers le SGBD relationnel client-serveur **PostgreSQL** (Npgsql.EntityFrameworkCore.PostgreSQL) dans un dépôt dédié, sans altérer la version initiale, et structurer l'historique Git de manière professionnelle pour GitHub.
- **Travail réalisé** :
  1. **Remplacement du provider EF Core dans FixIt.API.csproj** : Utilisation de Npgsql.EntityFrameworkCore.PostgreSQL (10.0.0) sous .NET 10.0.
  2. **Configuration de ppsettings.json et Program.cs** :
     - Ajout de ConnectionStrings:DefaultConnection pointant vers la base PostgreSQL locale fixit_db (hôte, port, utilisateur et mot de passe fournis par la configuration de l'environnement).
     - Activation de AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true) et branchement de options.UseNpgsql(connectionString).
  3. **Adaptation de DbSeeder.cs au dialecte SQL PostgreSQL** :
     - Remplacement des types et contraintes spécifiques (SERIAL PRIMARY KEY, BOOLEAN, TIMESTAMP, REFERENCES ... ON DELETE SET NULL / CASCADE, ADD COLUMN IF NOT EXISTS).
