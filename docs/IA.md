# Déclaration d'usage de l'IA

Conformément à `CONTRIBUTING.md` §5, chaque membre déclare les outils d'IA utilisés, les tâches concernées, ce qui a été conservé, modifié ou rejeté, et une analyse critique.

## Raja — I2, I14, I15, I5, I6, I12, I17, I19, C2, C5, C7, C8, C9

### Outils utilisés
- **DeepSeek** (assistant de code et de rédaction technique)
- **Claude AI** (assistant de code et de rédaction technique)

### Posture d'utilisation de l'IA (supervision et arbitrage)

L'IA a été utilisée comme **assistant**, jamais comme source de vérité :

- **Je pose le problème et le cadre** : choix des outils (xUnit, Coverlet, EF Core InMemory, Testcontainers, Lizard, Roslyn), des périmètres (`Controllers` + `Services` via `coverlet.runsettings`), des seuils (couverture ≥ 60 %, CCN < 10, smoke test bloquant) et des tâches (I2, I14, I15, I5, I6, I12, I17, C2, C5, C7, C8, C9).
- **Je révise et corrige** chaque proposition de l'IA avant de la conserver : plusieurs suggestions initiales étaient fausses ou inadaptées au code réel (noms de DTO, chemins, sensibilité aux accents dans le filtre catégorie, comportement des notifications, doublon d'attributs `[Authorize]` / `[HttpPut]` sur `ChangerStatut`).
- **J'arbitre entre les options proposées** : par exemple, mocking lourd de `FixItDbContext` rejeté au profit d'EF Core InMemory ; variantes de refactoring qui changeaient le comportement rejetées ; sur le pipeline CD, épinglage des actions sur SHA complet + déplacement de `packages: write` au niveau du job (SonarCloud S7637/S8233) retenus après analyse des findings ; simulation staging sur le runner préférée à un serveur externe pour démontrer la chaîne complète.
- **Je valide par l'exécution** : chaque test, chaque méthode extraite, chaque étape du pipeline est compilé, exécuté et mesuré avant d'être fusionné (104 → 106 → 128 → 133 tests verts ; 98,15 % de couverture lignes sur `v1-final` ; `lizard` sans avertissement sur `SignalementsController` ; `/health` 200 `Healthy`).

### Tâches réalisées avec l'appui de l'IA

- **I2** : mise en place du projet `FixIt.API.Tests` (xUnit, Coverlet, EF Core InMemory) et configuration du périmètre dans `coverlet.runsettings`.
- **I14** : conception et écriture des tests unitaires (`AuthServiceTests`, tests `SignalementsController`, `NotificationsControllerTests`, `UtilisateursControllerTests`) et des utilitaires partagés (`JeuDeDonnees`, `IdentiteDeTest`).
- **I15** : tests d'intégration avec `WebApplicationFactory<Program>` + Testcontainers PostgreSQL (`FixItApiFactory`, `HealthCheckIntegrationTests`, `ParcoursSignalementIntegrationTests`).
- **I5** : plan et exécution du refactoring de `SignalementsController` (extraction de méthodes privées pour ramener `ChangerStatut`, `GetSignalements`, `AffecterTechnicien`, `AjouterCommentaire` sous CCN 10).
- **I6** : endpoint `/health` (package `AspNetCore.HealthChecks.NpgSql`, `AddHealthChecks`, `MapHealthChecks`).
- **I12** : pipeline CD `.github/workflows/cd.yml`, `scripts/deploy.sh`, `compose.staging.yaml` (image GHCR, déploiement staging, smoke test `/health` bloquant).
- **I17** : description du schéma de la base de données dans `README.md`.
- **I19** : déclaration d'usage de l'IA (présente section) et sa mise à jour.
- **C2** : seuil bloquant de couverture dans `ci.yml` (parse `coverage.opencover.xml`, seuil ≥ 60 %).
- **C5** : re-mesure sur `v1-final` (Lizard C# et TS, règles Roslyn, comptage des tests, couverture).
- **C7** : section 9 « Fiabilité et efficacité » du tableau de bord (`docs/tableau-de-bord.md`).
- **C8** : section « Fiabilité et Efficacité » du `README.md`.
- **C9** : chapitre Control du rapport (`RajaControl.tex`).

### Ce qui a été conservé

- La structure des tests (une classe par action, nommage explicite en français).
- Les helpers `JeuDeDonnees` / `IdentiteDeTest` (contexte InMemory isolé par test, identité depuis les claims).
- Les cas limites : rôles (`User`, `Technician`, `Admin`), codes 401/403/404/400, notifications automatiques, normalisation catégorie/priorité.
- Les tests de sécurité `AuthService` (jeton modifié sans re-signature, jeton expiré, clé différente, payload incomplet).
- Le découpage en méthodes privées nommées (I5), sans changement de comportement.
- Le pipeline CD (build image, push GHCR, déploiement staging, smoke test `/health` bloquant), avec actions épinglées sur SHA complet et `packages: write` au niveau du job.

### Ce qui a été modifié

- Correction du filtre `categorie` dans `GetSignalements` : le test a révélé que la recherche était sensible aux accents (`"reseau"` ne trouvait pas `"Réseau"`). Le contrôleur a été aligné sur `NormaliserCategorie`.
- Adaptation des tests aux DTO réels (`SignalementCreateDto`, `SignalementUpdateDto`, etc.) et aux signatures exactes des méthodes.
- Ajustement des attentes sur les notifications (créateur + admin à la création, type `Resolution` vs `Statut` selon le statut cible).
- Nettoyage d'un doublon d'attributs `[Authorize]` / `[HttpPut]` sur `ChangerStatut` apparu pendant le refactoring.
- Redirection du health check Npgsql vers Testcontainers dans `FixItApiFactory` (le health check pointait sinon vers `localhost:5432` sur le runner CI, d'où un 503 sur `/health` en CI).
- Mise à jour de `ci.yml` avec l'étape de seuil bloquant de couverture (parsing de `coverage.opencover.xml` sur `numSequencePoints` / `visitedSequencePoints`).

### Ce qui a été rejeté

- Les suggestions de mocking lourd de `FixItDbContext` : préféré EF Core InMemory, plus proche du comportement réel et suffisant pour ces tests unitaires.
- Les tests « décoratifs » sans assertion comportementale.
- Les propositions de modifier `ci.yml` (I3, Nour) dans les PR de I2/I14 : périmètre laissé à I3.
- Les variantes de refactoring qui changeaient le comportement (ex. modifier l'ordre des vérifications de droits).
- Le déploiement sur un serveur staging externe (non disponible) au profit d'une simulation locale sur le runner CI, qui démontre la chaîne complète (pull GHCR → compose staging → smoke test `/health`).

### Analyse critique

L'IA a accéléré la génération du squelette des tests, des jeux de données, du plan de refactoring et des fichiers de pipeline, mais **n'a pas remplacé la vérification humaine**. Plusieurs propositions initiales étaient fausses par rapport au code réel (noms de DTO, chemins, sensibilité aux accents, comportement des notifications, doublon d'attributs, pointeur du health check vers `localhost` en CI). Chaque test, chaque méthode extraite et chaque étape du pipeline ont été relus, compilés, exécutés et mesurés avant d'être conservés. Les décisions structurantes (choix des outils, périmètre du contrat, seuils, arbitrage entre options) ont été prises et assumées par moi.

### Vérification

- **I2 / I14** : `dotnet test FixIt.API.Tests --settings FixIt.API.Tests/coverlet.runsettings --collect:"XPlat Code Coverage"` → 104/104 réussis ; couverture 98,4 % lignes / 92,9 % branches (à l'issue de la PR #22)
- **I15** : 2 tests d'intégration Testcontainers (PostgreSQL éphémère) → `GET /health` 200 Healthy, parcours `POST` → persistance → `GET` → notification
- **I5** : `lizard FixIt.API/Controllers/SignalementsController.cs -l csharp -C 9` → **No thresholds exceeded** (0 méthode au-dessus de CCN 10)
- **I6** : `curl http://localhost:5012/health` → **Healthy** (200) ; 503 si PostgreSQL arrêté
- **I12** : pipeline CD déclenché sur `develop` → build image, push GHCR, déploiement staging, smoke test `/health` → vert ; image `ghcr.io/55-alt/fixit-api` publiée
- **C2** : seuil bloquant de couverture ≥ 60 % dans `ci.yml` → `Couverture de lignes mesurée : 98.15% (seuil : 60%)`
- **C5** : re-mesure sur `v1-final` (`a22b4db`) → Lizard C# 2 warnings résiduels (DbSeeder hors périmètre, ValiderTokenJwt au seuil), 0 sur `SignalementsController` ; 133 tests ; couverture **98,15 % lignes / 92,99 % branches**
- **C7 / C8 / C9** : section 9 du tableau de bord, section « Fiabilité et Efficacité » du README, chapitre `RajaControl.tex` rédigés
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

## Youssef — I8, I9, I10, I11, M9

### Outils utilisés
- **DeepSeek** (assistant de code et de rédaction technique)
- **Claude AI** (assistant de code)

### Tâches réalisées avec l'appui de l'IA
- **I8** : retrait des secrets du code (clé JWT de secours dans `AuthService.cs`, chaîne de connexion dans `Program.cs` et `appsettings.json`, exemples dans `README.md` et `JOURNAL_DEVELOPPEMENT.md`), verrouillage de configuration, `.env.example`, politique de mot de passe (`MotDePasseFortAttribute`), alignement frontend sur 8 caractères, tests xUnit `PolitiqueMotDePasseTests`.
- **I9** : pipeline DevSecOps (`.github/workflows/security.yml` : Gitleaks, audit NuGet, audit npm prod, Trivy image), allowlist Gitleaks globale, migration des credentials CD vers GitHub Secrets (`cd.yml`).
- **I10** : `Dockerfile` multi-stage API (.NET 10, `sdk:10.0.404` → `aspnet:10.0.15`, `USER app`), `compose.yaml` (db + api, healthchecks, verrou `${VARIABLE:?message}`), `.dockerignore`, mesure de taille avant/après.
- **I11** : `compose.yaml` socle sans ports, `compose.override.yaml` (dev), `compose.staging.yaml` (staging, image GHCR, `ASPNETCORE_ENVIRONMENT=Staging`), `.env.staging.example`, fusion avec le CD de Raja (I12).
- **M9** : image Docker d'analyse reproductible (`infra/analyse/Dockerfile`, versions figées : .NET SDK 10.0.404, Node 22.22.0, Gitleaks 8.30.1, Trivy 0.77.0, Semgrep 1.187.0, Lizard 1.26.1, dotnet-sonarscanner 12.2.0, Java 17 JRE, Google Chrome 159.0.8154.112-1, Lighthouse 13.7.0), service `compose.analyse.yaml` séparé, `.gitattributes` (`*.sh text eol=lf`), utilisateur non-root `analyse`.

### Ce qui a été conservé
- **I8** : lecture de `Jwt:Key` et `ConnectionStrings:DefaultConnection` dans `IConfiguration` sans secours ; vérification `Jwt:Key` en tête de `Program.cs` avant le `try/catch` ; attribut `MotDePasseFort` (8 car., lettre + chiffre, mots courants refusés) et 9 cas xUnit ; multi-stage `sdk:10.0.404` → `aspnet:10.0.15`, `curl` pour healthcheck, `USER app` ; `depends_on: service_healthy` ; `${VARIABLE:?message}`.
- **I9** : 4 jobs indépendants dans `security.yml` (Gitleaks CLI `--no-git`, audit NuGet, audit npm `--omit=dev --audit-level=high`, Trivy image `CRITICAL/HIGH` + `ignore-unfixed`), allowlist Gitleaks globale (README, docs/mesures, contrat-qualite, gitleaks.toml, cd.yml), secrets CD via GitHub Secrets (`STAGING_POSTGRES_PASSWORD`, `STAGING_JWT_KEY`, `STAGING_DB_CONNECTION`).
- **I10** : multi-stage, ports hôte 8080/5433, volume `pgdata`, verrou `.env`.
- **I11** : séparation socle / override dev (chargé auto) / staging (explicite), pas de port db publié en staging, image GHCR versionnée, `ASPNETCORE_ENVIRONMENT=Staging`.
- **M9** : Dockerfile d'analyse avec versions figées et sources citées (CONTRIBUTING §5), `git config --system --add safe.directory /repo`, service `compose.analyse.yaml` isolé du socle (les `${VARIABLE:?...}` bloquent l'interpolation même avec `profiles`), `dotnet-sonarscanner` dans `/opt/dotnet-tools` (lisible par `analyse`), `USER analyse` (uid 10001), dépendances Lighthouse dans `/opt/lighthouse` + symlink `/node_modules` + `CHROME_PATH=/usr/bin/google-chrome`.

### Ce qui a été modifié
- **I8** : `FixItApiFactory.cs` (Raja) ajout de `UseSetting` pour `ConnectionStrings` et `Jwt:Key` aléatoire ; `JOURNAL_DEVELOPPEMENT.md` reformulé ; README redirigé vers `dotnet user-secrets` ; ports 5433 et 8080.
- **I9** : `cd.yml` credentials en dur → GitHub Secrets ; `Dockerfile` `apt-get upgrade -y` → `--only-upgrade libc6 libc-bin login passwd` (4 CVE HIGH Trivy) ; `wget` → `curl --proto '=https'` (warning SonarCloud) ; allowlist `gitleaks.toml`.
- **I10** : ports 5433/8080 au lieu de 5432/5012.
- **I11** : conflit add/add sur `compose.staging.yaml` fusionné avec Raja (I12) ; en local dev et staging partagent le volume `pgdata` → `down -v` si changement de `POSTGRES_PASSWORD`.
- **M9** : `dotnet-sonarscanner` 10.2.0 (inexistante) → 12.2.0 ; ajout `xz-utils` (`tar -xJf` Node) ; conversion des 4 `.sh` en LF sur disque (`core.autocrlf=true` Windows) ; règle `.gitattributes text eol=lf` ; `USER analyse` pour `docker:S6471` ; ajout Chrome Linux `159.0.8154.112-1` (le `.113` Windows/Mac a renvoyé 404 sur le dépôt Linux de Google), `fonts-liberation`, `npm ci` dans `/opt/lighthouse` + symlink `/node_modules` + `ENV PATH`.

### Ce qui a été rejeté
- **I8** : symbole obligatoire dans le mot de passe (NIST : longueur > complexité) ; port db 5432:5432 (conflit Windows) ; image `alpine` pour l'API (gain marginal) ; règle de mot de passe miroir côté frontend (backend autorité).
- **I9** : `gitleaks-action` (dépendance licence) remplacé par CLI direct ; `apt-get upgrade` global (image plus grosse) ; dépendances dev npm dans le seuil (non livrées).
- **I10** : mono-stage pour l'API (1,79 GB contre 371 MB).
- **I11** : publier port db en staging ; compose unique sans override (perte de clarté dev/staging).
- **M9** : Docker dans l'image d'analyse (les scripts utilisent trivy/semgrep en binaires locaux ; `have docker` est faux dans un conteneur) ; d'abord différé Chrome/Lighthouse (puis finalement ajouté car M9 exige que **toutes** les mesures tournent sur poste vierge).

### Analyse critique
- **I8/I10** : le test du verrou sans clé a révélé que l'erreur était avalée par le `try/catch` de `Program.cs` ; la correction (vérification en tête) est venue du comportement réel. `docker compose up` a montré que `addInMemoryCollection` arrivait trop tard → `UseSetting`.
- **I9** : Trivy a échoué sur 4 CVE HIGH de l'image de base (Ubuntu 24.04) ; le fix a été ciblé (`--only-upgrade`) après lecture des versions corrigées, pas un upgrade global. Le warning SonarCloud sur `wget` a été corrigé par `curl`.
- **I11** : la fusion avec I12 a créé un conflit add/add sur `compose.staging.yaml` ; résolu en gardant la version Raja + les 2 ajouts I11 (`ASPNETCORE_ENVIRONMENT`, port API).
- **M9** : l'IA a accéléré l'écriture du Dockerfile et l'inventaire des versions, mais plusieurs propositions initiales ont dû être corrigées après vérification réelle : 10.2.0 inexistante, `xz-utils` manquant, service `analyse` impossible dans `compose.yaml` à cause des `${VARIABLE:?...}`, et 404 sur Chrome `159.0.8154.113-1` Linux → passage à `159.0.8154.112-1`. Les écarts M8 (6 Gitleaks projet, 20 npm dev) vs M9 (5 / 24) ne sont pas des régressions : allowlist I9 + registre npm en live.

### Vérification
### Vérification
- **I8** : `dotnet test FixIt.API.Tests/FixIt.API.Tests.csproj` → **128/128 réussis**, dont 9 cas `PolitiqueMotDePasseTests` et 2 tests d'intégration Testcontainers ; sans `Jwt:Key`, `dotnet run --project FixIt.API` → exception explicite, aucun `Now listening` ; `docker compose up --build -d` → 2 services `healthy`, `/health` 200 ; sans `.env` → 4 erreurs d'interpolation ; taille image API **1,79 GB → 371 MB (−79 %)**.
- **I9** : PR #40 fusionnée, pipeline sécurité 9/9 vert après correction Trivy ; Gitleaks `--no-git` → 0 finding ; audit npm production → 0 vulnérabilité.
- **I11** : staging local avec `docker compose -f compose.yaml -f compose.staging.yaml --env-file .env.staging up -d` → `/health` 200 ; port 5433 non publié ; volume `pgdata` conservé après `down`/`up` et supprimé avec `down -v`.
- **M9** : build de l'image d'analyse réussi ; versions vérifiées : git 2.43.0, node 22.22.0, npm 10.9.4, dotnet 10.0.404, java 17.0.21.1, gitleaks 8.30.1, trivy 0.77.0, semgrep 1.187.0, lizard 1.26.1, dotnet-sonarscanner 12.2.0, Chrome 159.0.8154.112 et Lighthouse 13.7.0.
- Mesure de sécurité `mesure-securite.sh v0-baseline test` : 0 Gitleaks défaut, 5 Gitleaks projet, 0 Semgrep, 24 npm dev, 0 npm prod, 0 Trivy et 0 dotnet.
- Mesure des métriques orientées objet : 6/6 fichiers identiques à v0 après normalisation des séparateurs ; Chrome headless et import Lighthouse vérifiés dans le conteneur.
- `npm --prefix fixit-frontend run build` → **OK**.
- `docker compose down` puis `up -d` → services opérationnels ; volume conservé. `docker compose down -v` → volume supprimé.
- PR #42 fusionnée après validation du correctif `docker:S6471`.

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
- Réduction du bundle initial de **440,53 kB à 297,77 kB**, soit environ **32,4 %** après le chargement différé.
- Mesures Lighthouse finales : Performance **96**, Accessibilité **93**, TBT **222 ms** sur le dashboard.
- Tests Angular : **14/14 réussis** ; tests backend : **133/133 réussis**.
- Validation locale Docker Compose : API et PostgreSQL opérationnels, endpoint `/health` en HTTP 200.
