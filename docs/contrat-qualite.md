# Contrat de qualité : FixIt – Smart Problem Reporter

> **Statut :** brouillon. Sections Fiabilité et Efficacité rédigées par Raja. Les autres sections sont à compléter par leurs responsables.
> **Référentiel :** ISO/IEC 25010 et ISO/IEC 5055.
> **Référence de mesure :** tag `v0-baseline`. Re-mesure sur le tag `v1-final`, avec les mêmes outils et les mêmes paramètres.


---

## 1. Périmètre et base de recueil

- Application : FixIt, Angular 20.3 + ASP.NET Core .NET 10 + EF Core / Npgsql + PostgreSQL 17.
- Taille de l'état zéro : environ 40 classes (28 C#, 12 TypeScript), 50 fichiers sources, environ 4 400 lignes de code métier.
- Questionnaire de recueil : 19 répondants, test guidé de l'application (3 tâches) suivi d'un formulaire. Profil : 16 étudiants, 2 enseignants ou administratifs, 1 ingénieur ; 11 répondants sur 19 déclarent une aisance numérique de 5/5 (échantillon probablement plus à l'aise que les utilisateurs réels).
- Les résultats bruts sont archivés dans `docs/questionnaire/`.

## 2. Caractéristiques retenues et responsables

| Caractéristique ISO/IEC 25010 | Responsable | Qualité à l'utilisation associée |
|---|---|---|
| Maintenabilité | Nour | Efficience |
| Sécurité | Youssef | Liberté vis-à-vis du risque |
| Efficacité de performance | Takoua | Satisfaction (SUS) |
| **Fiabilité** | **Raja** | **Efficacité** |

---

## 3. Modèle de qualité du produit

### 3.1 Fiabilité (Raja)

**Choix et justification.** La fiabilité est retenue pour trois raisons issues de l'état zéro et du questionnaire :

1. 13 répondants sur 19 (68 %) jugent qu'une indisponibilité de FixIt lors d'une panne urgente aurait un impact important (10) ou bloquant (3).
2. L'application ne possède aucun test automatisé et aucune supervision : l'état zéro de la maturité est de 0 % de couverture.
3. Le code métier est concentré dans quelques contrôleurs volumineux, ce qui rend les régressions probables.

**Sous-caractéristiques retenues :** maturité et disponibilité. La tolérance aux fautes et la récupérabilité ne sont pas retenues dans cette version (périmètre limité à trois sous-caractéristiques mesurables dans le temps du projet).

| Sous-caractéristique | Mesure | Famille | Outil et commande | Valeur v0 | Seuil visé | Justification |
|---|---|---|---|---|---|---|
| Maturité | Couverture de tests sur le code métier critique | Fiabilité (code source) | Coverlet via `dotnet test --collect:"XPlat Code Coverage"` | 0 % (à prouver en M6) | ≥ 60 % | Aucun test aujourd'hui (action A6). Seuil volontairement réaliste : une couverture honnête sur le code critique vaut mieux qu'un chiffre gonflé. |
| Maturité | Complexité cyclomatique (CCN) par méthode | Orientée objet | Lizard : `lizard FixIt.API -l csharp` ; Roslyn Metrics | à mesurer en M5 | CCN < 10 par méthode | Contrôleurs volumineux ; la CCN guide le refactoring (I5). |
| Disponibilité | Réponse de `GET /health` (code 200 avec PostgreSQL joignable) | Fiabilité (exploitation) | Smoke test dans le pipeline CD (`curl --fail`) | endpoint inexistant | 100 % après chaque déploiement | 68 % des répondants jugent l'indisponibilité importante ou bloquante (action A4). |

**Périmètre de la couverture  :** `SignalementsController`, `UtilisateursController`, `NotificationsController` et `AuthService`. Le code généré, les migrations, le seeder et `Program.cs` sont exclus du dénominateur.

**Limite connue.** Le questionnaire n'établit aucun défaut de fiabilité démontré : sur les 2 répondants ayant déclaré une erreur, l'un a donné une réponse inexploitable et l'autre a signalé une page trop chargée, qui relève de la performance. La maturité est donc mesurée par des indicateurs de code (couverture, CCN) et non par un taux de pannes.

### 3.2 Maintenabilité (Nour)

> À compléter par Nour : sous-caractéristiques, mesures, outil (SonarCloud, ISO 5055), seuils.

### 3.3 Sécurité (Youssef)

> À compléter par Youssef : sous-caractéristiques, mesures, outils (Gitleaks, `dotnet list package --vulnerable`, `npm audit`, Semgrep), seuils.

### 3.4 Efficacité de performance (Takoua)

> À compléter par Takoua : sous-caractéristiques, mesures, outils (Lighthouse, axe-core), seuils.

---

## 4. Modèle de qualité à l'utilisation

### 4.1 Efficacité (Raja)

Les mesures sont faites sur l'environnement de **staging**, avec le même protocole que l'état initial : trois tâches guidées, passation individuelle, observateur présent, aide donnée uniquement après une minute de blocage.

| Mesure | Outil | État initial (v0) | Cible | Justification |
|---|---|---|---|---|
| Taux de réussite sans aide, tâche 1 (déclarer un incident) | Test guidé + fiche d'observation | 74 % (14/19) | ≥ 80 % | La tâche 1 est déjà proche de la cible. |
| Taux de réussite sans aide, tâche 2 (détail et commentaire) | idem | 58 % (11/19) | ≥ 80 % | 2 échecs et 6 réussites avec aide ; action A5. |
| Taux de réussite sans aide, tâche 3 (retrouver et notifications) | idem | 63 % (12/19) | ≥ 80 % | 2 échecs et 5 réussites avec aide ; action A5. |

**Définitions.** « Réussi sans aide » : tâche terminée sans intervention de l'observateur. Global à l'état zéro : 37 tâches sur 57 réussies seul (65 %) ; 4 tâches échouées chez 3 participants.

**Réserve sur la cible.** Le périmètre fonctionnel est gelé : l'interface ne peut être modifiée que par correction de libellés, de messages et d'accessibilité. Une cible non atteinte devra être analysée (échantillon, effet de l'apprentissage, absence de changement d'interface).

### 4.2 Autres caractéristiques

> Efficience (Nour), Satisfaction avec le score SUS (Takoua), Liberté vis-à-vis du risque (Youssef) : à compléter par leurs responsables. Score SUS initial : 60,4 / 100.

---

## 5. Lien entre constats, actions et responsables

| Réf. | Constat du questionnaire | Action | Responsable |
|---|---|---|---|
| A1 | Un mot de passe simple est accepté | Validation de robustesse du mot de passe, avec un test | Youssef |
| A2 | Page lente (11 répondants sur 19 dès 3 s) | Mesurer avec Lighthouse et corriger les causes principales | Takoua |
| A3 | Beaucoup de smartphones, lisibilité 2,63 | Corriger accessibilité, lisibilité et rendu mobile | Takoua |
| A4 | Panne importante ou bloquante pour 13 répondants sur 19 | Endpoint `/health` et smoke test après déploiement | Raja |
| A5 | 3 participants en échec sur les tâches 2 et 3 | Identifier l'étape bloquante, corriger libellés et messages | Raja |
| A6 | Demande de refactoring backend, code sans test | Refactorer les points chauds avec des tests | Nour |
| A7 | Mode sombre, e-mails, historique des statuts, version mobile dédiée | Hors périmètre (fonctionnalités nouvelles) | Personne |

---

## 6. Quality Gate bloquant (seuils issus de ce contrat)

| Contrôle | Seuil bloquant | Responsable |
|---|---|---|
| Couverture de tests (code métier critique) | ≥ 60 % | Raja |
| Smoke test `/health` après déploiement | HTTP 200 | Raja |
| Maintenabilité, duplication (SonarCloud) | à définir | Nour |
| Secrets, vulnérabilités critiques ou hautes | 0 | Youssef |
| Lighthouse (performance, accessibilité) | à définir | Takoua |

---

---

## Annexe A. Audit DevOps de l'existant (Raja : tests et supervision)

> Constats faits sur le dépôt d'origine, avant toute modification. Les commandes sont rejouables (PowerShell, à la racine du dépôt). Sorties à archiver dans `docs/mesures/v0/`.

| Point | Ce qui existe | Ce qui manque | Ce que cela coûte à l'équipe |
|---|---|---|---|
| **Tests automatisés** | Backend : 0 projet de test, 0 `[Fact]` / `[Theory]`. Frontend : 4 fichiers `.spec.ts` (5 tests `it(` au total). Les 2 fichiers examinés (`signalement.spec.ts`, `dashboard.spec.ts`) ne contiennent qu'un test de création (`expect(...).toBeTruthy()`), généré par Angular CLI, sans assertion métier. | Tests de la logique métier (statuts, catégories, priorités), tests d'intégration, couverture mesurée, exécution automatique à chaque commit. | Une régression n'est détectée qu'à la main ou par l'utilisateur. Les tests présents ne protègent aucune règle métier. Chaque refactoring est risqué (action A6). |
| **Supervision** | `ILogger` utilisé à 2 endroits (`Program.cs:50`, `AuthService.cs:177`) : usage à qualifier. Aucune occurrence de `health`, `MapHealthChecks` ou `Serilog`. Dossier `.github/` absent. | Endpoint `/health` vérifiant PostgreSQL, journalisation structurée, vérification automatique après déploiement. | Une indisponibilité n'est vue que par l'utilisateur (13 répondants sur 19 la jugent importante ou bloquante) et rien ne confirme qu'un déploiement a réussi (action A4). |

### Commandes utilisées

```powershell
# Projets de test C#
Get-ChildItem -Recurse -Filter "*Test*.csproj" | Where-Object { $_.FullName -notmatch "node_modules" }

# Tests unitaires C#
(Get-ChildItem -Recurse -Filter *.cs | Select-String -Pattern "\[Fact\]|\[Theory\]").Count

# Fichiers de test Angular et nombre de it( par fichier
Get-ChildItem -Path fixit-frontend/src -Recurse -Filter *.spec.ts |
  ForEach-Object {
    $n = (Select-String -Path $_.FullName -Pattern "\bit\(" -AllMatches).Matches.Count
    [pscustomobject]@{ Fichier = $_.Name; Nb_it = $n; Lignes = (Get-Content $_.FullName).Count }
  }

# Supervision et journalisation
Get-ChildItem -Path FixIt.API -Recurse -Filter *.cs | Select-String -Pattern "health|MapHealthChecks|Serilog|ILogger"

# Présence d'une CI
if (Test-Path .github) { Get-ChildItem .github } else { Write-Host "Dossier .github absent" }
```

### Résultats bruts

| Mesure | Résultat |
|---|---|
| Projet de test C# | aucun |
| `[Fact]` / `[Theory]` | 0 |
| Fichiers `.spec.ts` | 4 |
| Tests `it(` frontend | 5 (`app` 2, `dashboard` 1, `nouveau-signalement` 1, `signalement` 1) |
| Occurrences `health` / `MapHealthChecks` / `Serilog` | 0 |
| Occurrences `ILogger` | 2 |
| Dossier `.github/` | absent |





## 7. Historique des modifications

| Date | Auteur | Modification | Justification |
|---|---|---|---|
| `<05-12-2026>` | Raja | Création, sections Fiabilité et Efficacité | Phase Define (D3, D4, D5) |
| `<05-12-2026>` | Raja | Ajout de l'annexe A, audit DevOps (tests, supervision) | Phase Define (D6) |


