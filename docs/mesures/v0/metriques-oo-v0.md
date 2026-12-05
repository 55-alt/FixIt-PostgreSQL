# Métriques orientées objet : état zéro (v0-baseline)

> **Auteur :** Raja (tâche M5). **Date de mesure :** 05/12/2026.
> **Référence :** tag `v0-baseline`, commit `dde70f7e97d6e8326bf6af3446cb759ecd88380c`. Mesures faites dans un worktree dédié, arbre propre (`git status` : « nothing to commit »).
> **Statut :** partie Lizard terminée. Roslyn Metrics (CBO, DIT, indice de maintenabilité), LCOM et état des tests (M6) restent à compléter.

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
cd FixIt-v0
lizard FixIt.API -l csharp -C 9 > ..\mesures-v0\lizard-cs-ccn9.txt
lizard FixIt.API -l csharp --csv > ..\mesures-v0\lizard-cs.csv
lizard fixit-frontend\src -l typescript -x "*.spec.ts" -C 9 > ..\mesures-v0\lizard-ts-ccn9.txt
lizard fixit-frontend\src -l typescript -x "*.spec.ts" --csv > ..\mesures-v0\lizard-ts.csv
```

Les fichiers `.spec.ts` sont exclus du frontend pour que la re-mesure ne soit pas faussée par l'ajout de tests.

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

## 3. Roslyn Metrics : CBO, DIT, indice de maintenabilité

> À compléter. Outil, version et commande à renseigner après essai (Visual Studio « Calculer les métriques du code » ou package `Microsoft.CodeAnalysis.Metrics` dans une copie jetable). Résultat attendu : CBO, DIT et indice de maintenabilité par classe.

## 4. LCOM

> À compléter. Aucun outil retenu à ce jour. Si aucun outil compatible .NET 10 n'est exploitable, le consigner ici avec la raison et la mesure de remplacement choisie.

## 5. État des tests et couverture initiale (M6)

> À compléter avec la sortie de `npm test` exécutée sur `v0-baseline` et le constat backend (0 projet de test, 0 `[Fact]` / `[Theory]`, couverture 0 %).

## 6. Fichiers bruts

Les sorties complètes sont archivées dans `docs/mesures/v0/` : `lizard-cs-ccn9.txt`, `lizard-cs.csv`, `lizard-ts-ccn9.txt`, `lizard-ts.csv`.
