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
