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