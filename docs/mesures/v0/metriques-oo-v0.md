# Métriques orientées objet : état zéro (v0-baseline)

> **Auteur :** Raja (tâche M5). **Date de mesure :** 05/12/2026.
> **Référence :** tag `v0-baseline`, commit `dde70f7e97d6e8326bf6af3446cb759ecd88380c`. Mesures faites dans un worktree dédié, arbre propre (`git status` : « nothing to commit »).
> **Statut :** Lizard et Roslyn (règles d'analyseur) terminés. LCOM reste à traiter ; l'état des tests (M6) est dans `tests-v0.md`.

## 1. Environnement de mesure

| Élément | Valeur |
|---|---|
| Python | 3.11.9 |
| Lizard | 1.26.1 (`pip install lizard`) |
| Système | Windows, PowerShell |
| Dossier analysé | worktree `FixIt-v0` sur `v0-baseline` |

## 2. Lizard : complexité cyclomatique (CCN), taille, paramètres

**Famille :** métriques orientées objet. **Seuil du contrat :** CCN < 10 par méthode.
Lizard signale une fonction lorsque sa CCN est strictement supérieure à la valeur passée à `-C` ; on utilise donc `-C 9` pour détecter les fonctions de CCN ≥ 10.

### Commandes exactes (à rejouer à l'identique pour `v1-final`)

```powershell
lizard FixIt.API -l csharp -C 9
lizard FixIt.API -l csharp --csv
lizard fixit-frontend/src -l typescript -x "*.spec.ts" -C 9
lizard fixit-frontend/src -l typescript -x "*.spec.ts" --csv
```

Ces commandes sont exécutées par `scripts/mesure-metriques-oo.sh` (section 6) sur le tag extrait par `git archive`. Les fichiers `.spec.ts` sont exclus du frontend pour que la re-mesure ne soit pas faussée par l'ajout de tests.

### Résultats globaux

| Périmètre | Fichiers | Fonctions | NLOC | CCN moyenne | Fonctions CCN ≥ 10 |
|---|---|---|---|---|---|
| Backend C# (`FixIt.API`) | 14 | 45 | 1 557 | 4,3 | **6** (13 %) |
| Frontend TS (`fixit-frontend/src`, hors `.spec.ts`) | 17 | 151 | 1 383 | 2,1 | **1** (0,7 %) |

### Fonctions au-dessus du seuil

| Fonction | Fichier | CCN | NLOC | Paramètres |
|---|---|---|---|---|
| `InitialiserAsync` | `Data/DbSeeder.cs` | 17 | 165 | 2 |
| `ChangerStatut` | `Controllers/SignalementsController.cs` | 16 | 68 | 2 |
| `GetSignalements` | `Controllers/SignalementsController.cs` | 15 | 59 | 7 |
| `AffecterTechnicien` | `Controllers/SignalementsController.cs` | 13 | 64 | 2 |
| `AjouterCommentaire` | `Controllers/SignalementsController.cs` | 12 | 57 | 2 |
| `ValiderTokenJwt` | `Services/AuthService.cs` | 10 | 46 | 1 |
| fonction anonyme (filtre de `signalementsFiltres`, lignes 162-187) | `pages/dashboard/dashboard.ts` | 15 | 23 | 1 |

### CCN moyenne par fichier C# (fichiers contenant des fonctions)

| Fichier | NLOC | Fonctions | CCN moyenne |
|---|---|---|---|
| `SignalementsController.cs` | 516 | 13 | **7,8** |
| `DbSeeder.cs` | 225 | 2 | 9,0 |
| `AuthService.cs` | 176 | 9 | 3,0 |
| `UtilisateursController.cs` | 169 | 6 | 2,8 |
| `AuthController.cs` | 110 | 5 | 2,6 |
| `NotificationsController.cs` | 69 | 5 | 2,4 |
| `FixItDbContext.cs` | 46 | 2 | 1,0 |
| `Program.cs` | 55 | 3 | 1,3 |

### Interprétation

1. **`SignalementsController` est le point chaud backend.** Il porte 4 des 6 violations, représente environ un tiers des lignes de code du backend (516 sur 1 557 NLOC), et sa CCN moyenne (7,8) est près de trois fois celle des autres contrôleurs.
2. **`UtilisateursController` (CCN max 5) et `NotificationsController` (CCN max 4) respectent déjà le seuil.** Il n'y a pas de complexité à y réduire : l'action I5 doit cibler `SignalementsController` (en coordination avec I4, Nour).
3. **`DbSeeder.InitialiserAsync` (CCN 17)** est du code d'initialisation exécuté une fois au démarrage. Le traiter ou l'exclure du seuil est une décision à prendre avec l'analyse des fichiers les plus modifiés (phase Analyze).
4. **Frontend : un seul dépassement**, une fonction anonyme de filtrage dans `dashboard.ts` (CCN 15). Le reste du frontend est homogène et simple (CCN moyenne 2,1).
5. **Limites.** Lizard et Roslyn n'appliquent pas exactement les mêmes règles de comptage : les valeurs de CCN pourront différer légèrement. Les trois « fonctions » de `Program.cs` (`using`, `if`, `if`) sont des artefacts de l'analyseur sur des instructions de haut niveau. La CCN ne mesure pas la cohésion ni le couplage (voir section 3).

## 3. Roslyn : CBO, DIT, indice de maintenabilité, CCN

**Famille :** métriques orientées objet (C#).

### Méthode et essai échoué

1. **Outil prévu : `Microsoft.CodeAnalysis.Metrics` 5.6.0 (`Metrics.exe`).** Installation réussie (compatible `net10.0`), mais l'exécution échoue sur le poste de mesure : `System.InvalidOperationException: No instances of MSBuild could be detected` (aucune installation MSBuild de Visual Studio ou des Build Tools, seul le SDK .NET est présent).
2. **Méthode retenue : règles d'analyseur Roslyn du SDK .NET 10.0.404**, exécutées par `dotnet build` : CA1501 (profondeur d'héritage), CA1502 (complexité cyclomatique), CA1505 (indice de maintenabilité), CA1506 (couplage de classes). Les seuils sont abaissés (voir ci-dessous) pour que chaque symbole soit signalé avec sa valeur : ils ne sont **pas** les seuils du contrat.

Les mesures portent sur une copie de `FixIt.API` issue du worktree `v0-baseline` (commit `dde70f7`), hors dépôt, afin de ne pas modifier le code de référence.

```powershell
robocopy FixIt-v0\FixIt.API essai-metrics\FixIt.API /E /XD bin obj
cd essai-metrics\FixIt.API
# CodeMetricsConfig.txt : CA1501: 0 / CA1502: 1 / CA1505: 101 / CA1506(Type): 1 / CA1506(Method): 1
# .editorconfig : dotnet_diagnostic.CA150x.severity = warning (x = 1, 2, 5, 6)
# FixIt.API.csproj (copie) : <AdditionalFiles Include="CodeMetricsConfig.txt" />
dotnet build --no-incremental
```

Sorties brutes archivées par le script : `roslyn-build-complet-v0.txt` et `roslyn-regles-v0.csv` (477 lignes : 6 CA1501, 28 CA1502, 366 CA1505, 77 CA1506). Une première extraction manuelle donnait 421 lignes : elle fusionnait les symboles homonymes de classes différentes d'un même fichier (accesseurs des DTO), alors que le script conserve chaque ligne distincte (421 combinaisons règle / fichier / symbole contre 477 lignes). Les valeurs des classes ne changent pas.

### Résultats au niveau classe

Valeur de type = ligne dont le symbole porte le nom de la classe déclarée dans le fichier. CBO = nombre de types couplés (et d'espaces de noms). Indice de maintenabilité : 0 à 100, une valeur basse est moins bonne.

| Classe | CBO (types / espaces de noms) | Indice de maintenabilité | Héritage (CA1501) |
|---|---|---|---|
| `SignalementsController` | **55** / 21 | **50** | 1 |
| `Program` | 48 / 32 | **37** | non signalé |
| `UtilisateursController` | 39 / 19 | 60 | 1 |
| `AuthController` | 34 / 15 | 61 | 1 |
| `NotificationsController` | 30 / 16 | 65 | 1 |
| `AuthService` | 26 / 10 | 62 | non signalé |
| `DbSeeder` | 22 / 14 | **45** | non signalé |
| `FixItDbContext` | 19 / 8 | 71 | 1 |
| `FixItJwtAuthenticationHandler` | 18 / 12 | 65 | 1 |
| Modèles (`Signalement`, `Commentaire`, `Notification`, `Utilisateur`) | 2 à 5 | 92 à 100 | non signalé |
| DTOs | 2 à 3 | 73 à 100 | non signalé |

### Méthodes les plus faibles

| Méthode | Indice de maintenabilité | CBO | CCN Roslyn | CCN Lizard |
|---|---|---|---|---|
| `DbSeeder.InitialiserAsync` | 36 | 21 | 14 | 17 |
| `SignalementsController.GetSignalements` | 39 | 22 | 14 | 15 |
| `SignalementsController.GetStatistiques` | 41 | 25 | 11 | 9 |
| `SignalementsController.ChangerStatut` | 42 | 28 | 15 | 16 |
| `SignalementsController.AffecterTechnicien` | 43 | 24 | 13 | 13 |
| `SignalementsController.AjouterCommentaire` | 46 | 27 | 12 | 12 |
| `SignalementsController.CreateSignalement` | 48 | 23 | 9 | 8 |
| `AuthService.ValiderTokenJwt` | 48 | 16 | 9 | 10 |

### Interprétation

1. **Trois mesures convergent sur `SignalementsController`** : couplage le plus élevé des classes (55 types), indice de maintenabilité de 50, et 5 méthodes parmi les 6 de CCN ≥ 10 selon Roslyn. Le point chaud est confirmé par Lizard et par Roslyn.
2. **Concordance Lizard / Roslyn sur la CCN.** Les deux outils trouvent 6 méthodes à CCN ≥ 10, et 5 sont communes (`ChangerStatut`, `InitialiserAsync`, `GetSignalements`, `AffecterTechnicien`, `AjouterCommentaire`). La sixième diffère : `GetStatistiques` (11) pour Roslyn, `ValiderTokenJwt` (10) pour Lizard. Les écarts de ±1 à 3 s'expliquent par des règles de comptage différentes ; chaque outil est comparé à lui-même entre v0 et v1.
3. **`Program.cs` et `DbSeeder`** ont les indices les plus bas après les méthodes du contrôleur, mais ce sont des fichiers de composition et d'initialisation (injection de dépendances, configuration, données de démonstration) : un fort couplage y est attendu. La décision de les traiter ou de les laisser en l'état est prise en phase Analyze.
4. **Aucun symbole ne descend sous un indice de 36** (minimum : `InitialiserAsync`), et la profondeur d'héritage reste à 1 pour tous les types signalés : le seuil de 2 visé dans le plan est respecté dès l'état zéro.
5. **Modèles et DTOs** sont sains (couplage ≤ 5, indice ≥ 73) : aucun effort de refactoring à y prévoir.

### Limites

- Les seuils artificiels (`CA1505: 101`, etc.) servent uniquement à lister les valeurs. Les 366 lignes CA1505 incluent de nombreux accesseurs de propriétés à 100 : elles ne sont pas des défauts.
- Le CBO de Roslyn compte aussi les types du framework (ASP.NET, EF Core) : un couplage élevé des contrôleurs est en partie structurel.
- CA1501 (héritage) : le message brut (`build-complet.txt`) indique, par exemple, « `AuthController` has an object hierarchy '1' levels deep », avec `ControllerBase` pour classe de base. La première valeur est donc bien la profondeur d'héritage (1) ; la seconde (« below '1' ») est le seuil appliqué par la règle, pas une mesure. Seuls les types ayant une classe de base sont signalés ; l'outil compte la hiérarchie à sa manière, la valeur n'est comparée qu'à elle-même entre v0 et v1.
- La méthode devra être rejouée à l'identique sur `v1-final` (SDK 10.0.404, mêmes règles et mêmes seuils).

## 4. LCOM

> À compléter. Aucun outil retenu à ce jour. Si aucun outil compatible .NET 10 n'est exploitable, le consigner ici avec la raison et la mesure de remplacement choisie.

## 5. État des tests et couverture initiale (M6)

Voir `tests-v0.md` : backend sans aucun test (couverture 0 %), suite Angular qui ne compile pas (`TS2693`), 0 test exécuté.

## 6. Reproductibilité (tâche M10)

Toutes les mesures de ce document sont rejouées par un script unique, qui extrait la référence avec `git archive` (l'arbre de travail n'est pas modifié) :

```bash
bash scripts/mesure-metriques-oo.sh v0-baseline v0
```

Prérequis : git, tar, Python et Lizard, SDK .NET, accès réseau (restauration NuGet). Le script produit dans `docs/mesures/v0/` les fichiers Lizard, la sortie de build et le CSV des règles Roslyn, le comptage des tests et `environnement-v0.txt` (date, commit, versions).

**Validation.** Le script a été exécuté sur `v0-baseline` (commit `dde70f7`) et comparé aux mesures manuelles :

| Mesure | Mesure manuelle | Script |
|---|---|---|
| Lizard C# : NLOC, fonctions, avertissements | 1 557, 45, 6 | 1 557, 45, 6 |
| Lizard TypeScript : NLOC, fonctions, avertissements | 1 383, 151, 1 (lecture du tableau) | 1 383, 151, 1 |
| Roslyn CA1501 / CA1502 | 6 / 28 | 6 / 28 |
| Roslyn, valeurs par classe (CBO, indice) | voir section 3 | identiques |
| Tests : `[Fact]`, projets de test, `.spec.ts`, `it(` | 0, 0, 4, 5 | 0, 0, 4, 5 |

Les chemins des sorties Lizard utilisent désormais `/` au lieu de `\`. La re-mesure sur `v1-final` se fait avec la même commande : `bash scripts/mesure-metriques-oo.sh v1-final v1`.

## 7. Fichiers bruts

Archivés dans `docs/mesures/v0/` : `lizard-cs-ccn9.txt`, `lizard-cs.csv`, `lizard-ts-ccn9.txt`, `lizard-ts.csv`, `roslyn-build-complet-v0.txt`, `roslyn-regles-v0.csv`, `tests-comptage-v0.txt`, `environnement-v0.txt`.
