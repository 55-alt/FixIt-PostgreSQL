# Déclaration d'usage de l'IA

Conformément à `CONTRIBUTING.md` §5, chaque membre déclare les outils d'IA utilisés, les tâches concernées, ce qui a été conservé, modifié ou rejeté, et une analyse critique.

## Raja — I2, I14, I5, I6

### Outils utilisés
- **DeepSeek** (assistant de code)
- **Claude AI** (assistant de code et de rédaction technique)

### Tâches réalisées avec l'IA
- **I2** : mise en place du projet `FixIt.API.Tests` (xUnit, Coverlet, EF Core InMemory) et configuration du périmètre dans `coverlet.runsettings`.
- **I14** : conception et écriture des tests unitaires (`AuthServiceTests`, tests `SignalementsController`, `NotificationsControllerTests`, `UtilisateursControllerTests`) et des utilitaires partagés (`JeuDeDonnees`, `IdentiteDeTest`).
- **I5** : plan de refactoring de `SignalementsController` (extraction de méthodes privées pour ramener `ChangerStatut`, `GetSignalements`, `AffecterTechnicien`, `AjouterCommentaire` sous CCN 10).
- **I6** : ajout de l'endpoint `/health` (package `AspNetCore.HealthChecks.NpgSql`, `AddHealthChecks`, `MapHealthChecks`).

### Ce qui a été conservé
- La structure des tests (une classe par action, nommage explicite en français).
- Les helpers `JeuDeDonnees` / `IdentiteDeTest` (contexte InMemory isolé par test, identité depuis les claims).
- Les cas limites : rôles (`User`, `Technician`, `Admin`), codes 401/403/404/400, notifications automatiques, normalisation catégorie/priorité.
- Les tests de sécurité `AuthService` (jeton modifié sans re-signature, jeton expiré, clé différente, payload incomplet).
- Le découpage en méthodes privées nommées (I5), sans changement de comportement.

### Ce qui a été modifié
- Correction du filtre `categorie` dans `GetSignalements` : le test a révélé que la recherche était sensible aux accents (`"reseau"` ne trouvait pas `"Réseau"`). Le contrôleur a été aligné sur `NormaliserCategorie`.
- Adaptation des tests aux DTO réels (`SignalementCreateDto`, `SignalementUpdateDto`, etc.) et aux signatures exactes des méthodes.
- Ajustement des attentes sur les notifications (créateur + admin à la création, type `Resolution` vs `Statut` selon le statut cible).
- Nettoyage d'un doublon d'attributs `[Authorize]` / `[HttpPut]` sur `ChangerStatut` apparu pendant le refactoring.

### Ce qui a été rejeté
- Les suggestions de mocking lourd de `FixItDbContext` : préféré EF Core InMemory, plus proche du comportement réel et suffisant pour ces tests unitaires.
- Les tests « décoratifs » sans assertion comportementale.
- Les propositions de modifier `ci.yml` (I3, Nour) dans cette PR : périmètre laissé à I3.
- Les variantes de refactoring qui changeaient le comportement (ex. modifier l'ordre des vérifications de droits).

### Analyse critique
L'IA a accéléré la génération du squelette des tests, des jeux de données et du plan de refactoring, mais n'a pas remplacé la vérification humaine : plusieurs propositions initiales étaient fausses par rapport au code réel (noms de DTO, chemins, sensibilité aux accents, comportement des notifications, doublon d'attributs). Chaque test et chaque méthode extraite ont été relus, compilés et exécutés en local avant d'être conservés.

### Vérification
- `dotnet test FixIt.API.Tests --settings FixIt.API.Tests/coverlet.runsettings --collect:"XPlat Code Coverage"` → **104/104 réussis**
- Couverture : **98,4 % lignes / 92,9 % branches / 100 % méthodes** (I2)
- `lizard FixIt.API/Controllers/SignalementsController.cs -l csharp -C 9` → **No thresholds exceeded** (I5)
- `curl http://localhost:5012/health` → **Healthy** (I6)


---

## Nour — M10, I3, A5/A6, I4, I14

### Outils utilisés
- **Antigravity** (assistant de développement et de relecture technique)

### Tâches réalisées avec l'appui de l'IA
- **I3 & M10** (PR #9) : aide à la structuration du pipeline CI (`.github/workflows/ci.yml`) et du script de mesure reproductible SonarCloud (`scripts/mesure-sonar.sh`).
- **Phase 3 Analyse** (PR #20) : aide à la mise en forme des diagrammes d'Ishikawa (Modularité, Modifiabilité, Efficience) et à la structuration du plan d'action (`docs/analyse/plan-action-nour.md`) à partir des mesures `v0`.
- **I4** (PR #21 & PR #29) : appui au plan de refactoring de `SignalementsController.cs` (extraction de `SignalementService.cs`, `NotificationService.cs` et `SignalementResultat.cs`) et à la correction des 13 Code Smells majeurs (`Program.cs`, `utilisateurs.html`, `detail-signalement.html`).
- **I14** (PR #29) : aide à la rédaction du squelette de mes tests unitaires dans `FixIt.API.Tests/SignalementServiceTests.cs`.

### Ce qui a été conservé
- Le pipeline CI en 4 étapes (Build, Tests/Couverture, SonarCloud, Artefacts) et le script d'export JSON `scripts/mesure-sonar.sh`.
- La séparation Controller / Service (`SignalementsController.cs` ramené de 650 à 135 lignes, 0 appel direct à `FixItDbContext`) sans modifier aucune route HTTP ni aucun contrat JSON.
- Les 13 corrections de Code Smells majeurs (`csharpsquid:S6966` et `Web:S6853`) et les 13 cas de tests unitaires dans `SignalementServiceTests.cs`.

### Ce qui a été modifié
- Les diagrammes d'Ishikawa initiaux, adaptés à **3 catégories prouvées dans le projet** au lieu d'un découpage 5M générique.
- Le plan d'action recentré strictement sur mes axes Qualité (Modularité, Modifiabilité, Efficience) sans mélanger les actions DevOps.
- La résolution du conflit Git avec la PR #26 de Raja lors de la PR #29, afin de conserver intégralement son endpoint `/health` (`Program.cs`, `FixIt.API.csproj`) et `docs/IA.md`.
- L'adaptation d'une ligne dans `FixIt.API.Tests/JeuDeDonnees.cs` pour injecter `SignalementService` dans `SignalementsController`.

### Ce qui a été rejeté
- Les causes génériques ou non prouvées dans l'analyse (ex. considérer l'absence de Pull Requests sur `v0` comme un défaut alors que la base initiale a été développée individuellement, ou la pression temporelle sans preuve factuelle).
- La modification automatique des 8 alertes `INFO` `CA1862` (`.ToLower()` dans les requêtes LINQ) : rejetée car EF Core / PostgreSQL ne traduit pas `StringComparison.OrdinalIgnoreCase` à l'identique en SQL.
- Toute modification hors de mon périmètre (duplication CSS déjà traitée par Takoua en PR #16, bugs HTML de Fiabilité de Raja, secrets `appsettings.json` de Youssef).

### Analyse critique
L'assistant a été utile pour structurer le plan de refactoring, formater la documentation et accélérer l'écriture de code répétitif, mais il a nécessité un contrôle constant : plusieurs suggestions initiales étaient trop génériques (catégories 5M non fondées), dépassaient mon périmètre ou risquaient de modifier le comportement SQL. Chaque fichier a été relu, vérifié contre le code réel, compilé et validé par les tests avant d'être intégré.

### Vérification
- `dotnet build FixIt.API/FixIt.API.csproj` → **0 erreur, 0 avertissement**
- `npm --prefix fixit-frontend run build` → **0 erreur** (PR #21)
- `dotnet test FixIt.API.Tests/FixIt.API.Tests.csproj` → **117/117 réussis** (104 tests de non-régression + 13 cas unitaires `SignalementServiceTests`)
- Pipeline CI + SonarCloud sur la PR #29 → **5 checks passed**, **Quality Gate passed ✅**, **96,1 % Coverage on New Code**, **0,0 % Duplication**


---

## Youssef — M9, I8, I10

### Outils utilisés
- **DeepSeek** (assistant de code et de rédaction technique)
- **Claude AI** (assistant de code)

### Tâches réalisées avec l'appui de l'IA
- **M9** : image Docker d'analyse reproductible (`infra/analyse/Dockerfile`, versions figées : .NET SDK 10.0.404, Node 22.22.0, Gitleaks 8.30.1, Trivy 0.77.0, Semgrep 1.187.0, Lizard 1.26.1, dotnet-sonarscanner 12.2.0, Java 17 JRE), service `compose.analyse.yaml` séparé de `compose.yaml`, `.gitattributes` (`*.sh text eol=lf`).
- **I8** : retrait des secrets du code (clé JWT de secours dans `AuthService.cs`, chaîne de connexion dans `Program.cs` et `appsettings.json`, exemples dans `README.md` et `JOURNAL_DEVELOPPEMENT.md`), verrouillage de configuration, `.env.example`, politique de mot de passe (`MotDePasseFortAttribute`), alignement frontend sur 8 caractères (`register.ts`, `register.html`, `utilisateurs.ts`, `utilisateurs.html`), tests xUnit `PolitiqueMotDePasseTests`.
- **I10** : `Dockerfile` multi-stage pour l'API (.NET 10, étape `sdk:10.0.404` puis `aspnet:10.0.15`, utilisateur non-root `app`), `compose.yaml` (API + PostgreSQL 16 + volume `pgdata` + healthchecks + verrouillage par `${VARIABLE:?message}`), `.dockerignore`, mesure de taille avant / après (`docs/mesures/intermediaire/i10-taille-image.md`), section « Lancer avec Docker Compose » dans le README.

### Ce qui a été conservé
- **M9** : Dockerfile d'analyse avec versions figées et sources citées en commentaire (CONTRIBUTING §5), `git config --system --add safe.directory /repo` (le dépôt monté a un propriétaire différent du conteneur), service `compose.analyse.yaml` isolé du socle (les `${VARIABLE:?...}` de `compose.yaml` bloqueraient un `docker compose run` sur poste vierge sans `.env`, même avec `profiles`).
- La lecture de `Jwt:Key` et de `ConnectionStrings:DefaultConnection` dans `IConfiguration`, sans valeur de secours ; exception si la clé est absente ou < 32 caractères.
- La vérification de `Jwt:Key` **en tête** de `Program.cs`, avant le `try/catch` de démarrage (l'erreur doit être fatale, pas avalée).
- L'attribut `MotDePasseFort` (8 caractères, lettre + chiffre, mots de passe courants refusés) et les 9 cas xUnit.
- Le multi-stage Docker : `sdk:10.0.404` pour compiler, `aspnet:10.0.15` pour exécuter, `curl` installé pour le healthcheck puis `USER app`.
- `depends_on: condition: service_healthy` pour ordonner le démarrage base → API.
- Les variables en `${VARIABLE:?message}` pour échouer clairement si le `.env` est incomplet.

### Ce qui a été modifié
- **M9** : `dotnet-sonarscanner` 10.2.0 (inexistante sur NuGet) → 12.2.0 après `dotnet tool search`. Ajout du paquet `xz-utils` dans `apt-get` (`tar -xJf` sur le tarball Node échouait : `xz: Cannot exec`). Conversion des 4 scripts `scripts/**/*.sh` en LF sur le disque (déjà LF dans Git ; `core.autocrlf=true` sous Windows les checkout en CRLF → shebang `bash\r` cassé dans le conteneur). Ajout de la règle `.gitattributes text eol=lf` sur `.gitattributes` lui-même.
- `FixIt.API.Tests/Integration/FixItApiFactory.cs` (fichier de Raja) : ajout de `UseSetting("ConnectionStrings:DefaultConnection", …)` et `UseSetting("Jwt:Key", clé aléatoire par test via `RandomNumberGenerator`), car l'API n'a plus de valeur de secours et le test doit fournir sa propre configuration.
- Ligne 477 de `JOURNAL_DEVELOPPEMENT.md` : reformulée pour retirer l'exemple de chaîne de connexion.
- Bloc « Configuration de PostgreSQL » du README : pointait vers `appsettings.json`, redirigé vers `dotnet user-secrets`.
- Port PostgreSQL exposé sur `5433:5432` (et non `5432:5432`) pour éviter le conflit avec le service Windows PostgreSQL déjà lancé sur le poste.
- Port API exposé sur `8080:5012` pour ne pas entrer en conflit avec `dotnet run` local.

### Ce qui a été rejeté
- **M9** : Docker dans l'image d'analyse (inutile : les scripts utilisent `trivy` et `semgrep` en binaires locaux ; dans un conteneur `have docker` est faux, ce qui ferait échouer `mesure-securite.sh`). Chrome + Lighthouse dans l'image (pas de version de référence pour v0 — Takoua a utilisé son Chrome local ; et Lighthouse exige l'application en marche, que `compose.analyse.yaml` ne fournit pas).
- L'ajout d'un symbole obligatoire dans le mot de passe : non retenu (NIST privilégie la longueur ; un symbole obligatoire pousse à `Azerty1!`).
- L'exposition de PostgreSQL sur `5432:5432` dans `compose.yaml` : conflit garanti avec le service Windows local.
- L'image `alpine` pour l'API : gain marginal, l'image `aspnet:10.0.15` suffit largement (371 MB contre 1,79 GB pour l'image simple).
- Une règle de mot de passe miroir côté frontend (lettre + chiffre en `Validators.pattern`) : hors périmètre, le backend reste l'autorité.

### Analyse critique
- **M9** : l'IA a accéléré l'écriture du Dockerfile et l'inventaire des versions, mais trois propositions initiales ont dû être corrigées après vérification réelle : la version 10.2.0 de `dotnet-sonarscanner` n'existait pas, `xz-utils` manquait, et le service `analyse` ne pouvait pas être ajouté dans `compose.yaml` (les `${VARIABLE:?...}` du socle bloquent l'interpolation même avec `profiles`). Les écarts entre la mesure M8 (6 Gitleaks projet, 20 npm dev) et la re-mesure M9 (5 / 24) ne sont pas des régressions de code : allowlist ajoutée en I9 d'un côté, évolution du registre npm en live de l'autre.
- L'IA a accéléré l'écriture du `Dockerfile` multi-stage, du `compose.yaml` et de l'attribut de validation, mais elle a nécessité un contrôle constant : c'est le test du verrou I8 (API lancée sans clé) qui a révélé que l'erreur était **avalée** par le `try/catch` de démarrage de `Program.cs` — la première proposition ne suffisait pas. La correction (vérification en tête de `Program.cs`) n'est venue qu'après avoir vu le comportement réel. De même, c'est `docker compose up` qui a montré que `addInMemoryCollection` dans `FixItApiFactory.cs` arrivait trop tard par rapport à la lecture de `ConnectionStrings` dans `Program.cs` : la correction (`UseSetting`) a été dictée par le comportement observé, pas par la première suggestion. Chaque fichier a été relu, compilé, exécuté et mesuré avant d'être conservé ; les ports hôte (8080, 5433) et les images de base ont été choisis après vérification des versions locales (`dotnet --list-runtimes`, `Get-Service *postgres*`).

### Vérification
- **M9** : `docker build --no-cache -f infra/analyse/Dockerfile -t fixit-analyse:dev .` → build OK ; `docker run --rm fixit-analyse:dev ...` → git 2.43.0, node 22.22.0, npm 10.9.4, dotnet 10.0.404, java 17.0.21.1, gitleaks 8.30.1, trivy 0.77.0, semgrep 1.187.0, lizard 1.26.1, dotnet-sonarscanner 12.2.0 ; `docker compose -f compose.analyse.yaml run --rm analyse scripts/mesure-securite/mesure-securite.sh v0-baseline test` → 0 Gitleaks défaut, 5 Gitleaks projet, 0 Semgrep, 24 npm dev, 0 npm prod, 0 Trivy, 0 dotnet.
- `dotnet test FixIt.API.Tests/FixIt.API.Tests.csproj` → **128/128 réussis**, 0 échec (dont 9 cas `PolitiqueMotDePasseTests`, 2 tests d'intégration `Testcontainers.PostgreSql`)
- `npm --prefix fixit-frontend run build` → **OK** (après alignement 8 caractères)
- Test du verrou I8 : sans `Jwt:Key`, `dotnet run --project FixIt.API` → `Unhandled exception. System.InvalidOperationException : Jwt__Key est absente ou trop courte (32 caractères minimum).`, aucun `Now listening`
- `docker compose up --build -d` → **2 services `healthy`** (`db`, `api`) ; `Invoke-WebRequest http://localhost:8080/health` → **200**
- `docker compose down` puis `up -d` → volume `pgdata` conservé, les deux services reviennent `healthy`
- `docker compose down -v` → volume supprimé, base vierge au prochain démarrage
- Sans `.env` : `docker compose up -d` → **4 erreurs d'interpolation** (`POSTGRES_DB`, `POSTGRES_USER`, `POSTGRES_PASSWORD`, `ConnectionStrings__DefaultConnection`), aucun conteneur démarré
- Taille image API : **1,79 GB** (mono-étape) → **371 MB** (multi-stage), soit **−79 %**

---

## Takoua — A3, A6, I7 et I14

### Outils utilisés
- **Claude AI**
- **ChatGPT**

### Tâches réalisées avec l'appui de l'IA
- **A3** : aide à l'analyse des causes des problèmes frontend et à la structuration du diagramme d'Ishikawa.
- **A6** : aide à la structuration du plan d'action relatif à la performance et à l'accessibilité.
- **I7** : aide à l'analyse et à la correction du code Angular, notamment pour l'accessibilité, le chargement différé des pages et l'optimisation des calculs statistiques du dashboard.
- **I14** : aide à la conception et à la correction des tests unitaires Angular, notamment pour les guards, les intercepteurs et les services.

### Ce qui a été conservé
- La structuration des causes identifiées dans le diagramme d'Ishikawa.
- Les actions correctives associées aux problèmes de performance et d'accessibilité.
- Les corrections d'accessibilité : ajout de libellés accessibles, amélioration des éléments interactifs et utilisation de repères HTML sémantiques.
- Le chargement différé des pages Angular et la centralisation des calculs statistiques du dashboard.
- Les tests unitaires adaptés aux fonctionnalités et aux dépendances réelles de l'application.

### Ce qui a été modifié
- Les propositions de correction frontend ont été adaptées aux composants, templates et styles réellement présents dans le projet.
- Les tests ont été corrigés pour prendre en compte les dépendances Angular nécessaires, notamment `HttpClient` et `ActivatedRoute`.
- Les optimisations ont été adaptées au code existant sans modifier le comportement fonctionnel attendu.

### Ce qui a été rejeté
- Les optimisations proposées sans preuve d'une amélioration réelle des performances.
- Les modifications susceptibles de changer le comportement fonctionnel de l'application sans justification.
- Les propositions de tests qui ne correspondaient pas à l'architecture ou aux dépendances réelles du projet.

### Analyse critique
ChatGPT et Claude ont facilité l'analyse du code Angular, la préparation des corrections d'accessibilité, la structuration du plan d'action et la conception des tests unitaires. Toutefois, leurs propositions n'étaient pas toujours directement applicables et ont nécessité des adaptations au projet existant.

L'IA a été utilisée comme un outil d'assistance et non comme une source de validation automatique. Les modifications ont été vérifiées dans le projet à travers la compilation Angular, l'exécution des tests et l'analyse des résultats de mesure.

### Vérification
- `npx ng build` : compilation réussie après les corrections frontend.
- `npx ng test --watch=false` : **14/14 tests réussis**.
- Mesures Lighthouse réalisées sur six pages, avec trois exécutions par page.
- Réduction du bundle initial de **440,53 kB à 297,51 kB**, soit environ **32,5 %** après le chargement différé.