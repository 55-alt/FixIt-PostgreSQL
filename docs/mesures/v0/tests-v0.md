# État des tests et couverture initiale (v0-baseline)

> **Auteur :** Raja (tâche M6). **Date de mesure :** 05/12/2026.
> **Référence :** tag `v0-baseline`, commit `dde70f7e97d6e8326bf6af3446cb759ecd88380c`, worktree propre avant et après la mesure.
> **Famille :** fiabilité, maturité (couverture de tests sur le code métier critique). **Seuil du contrat :** ≥ 60 %.

## 1. Backend (ASP.NET Core)

### Commandes (PowerShell, à la racine du worktree)

```powershell
$cs = Get-ChildItem -Recurse -Filter *.cs | Where-Object { $_.FullName -notmatch "\\(bin|obj|node_modules)\\" }
"Fichiers .cs analysés : $($cs.Count)"
"[Fact]/[Theory] : $(($cs | Select-String -Pattern '\[Fact\]|\[Theory\]').Count)"
"Projets de test : $((Get-ChildItem -Recurse -Filter '*Test*.csproj' | Where-Object { $_.FullName -notmatch 'node_modules' }).Count)"
```

### Résultats

| Mesure | Valeur |
|---|---|
| Fichiers `.cs` analysés (hors `bin`, `obj`) | 14 |
| Tests `[Fact]` / `[Theory]` | **0** |
| Projets de test | **0** |
| Couverture de tests | **0 %** (aucun test à exécuter, Coverlet non applicable) |

**Interprétation.** Le backend n'a aucun filet de sécurité automatisé. La couverture de 0 % est établie par l'absence de tests, et non par une exécution de Coverlet.

## 2. Frontend (Angular 20)

### Commande

```powershell
cd fixit-frontend
npm ci
npm test -- --watch=false --browsers=ChromeHeadless 2>&1 | Out-File -Encoding utf8 ..\..\docs\mesures\v0\npm-test-v0.txt
```

Sortie brute archivée : `npm-test-v0.txt`. Versions : Node v26.14.0, npm 11.21.3.

### Résultat

| Mesure | Valeur |
|---|---|
| Fichiers `.spec.ts` | 4 (5 tests `it(` au total) |
| Compilation de la suite de tests | **échec** |
| Tests exécutés | **0** |
| Erreur relevée | `TS2693: 'Signalement' only refers to a type, but is being used as a value here`, dans `src/app/services/signalement.spec.ts`, ligne 10, colonne 29 (`TestBed.inject(Signalement)`) |

**Interprétation.** La commande `npm test` ne produit aucun résultat de test : le bundle de test ne se génère pas, donc aucun des 5 tests n'est exécuté. Le fichier `signalement.spec.ts` importe `Signalement` depuis `./signalement` et l'utilise comme valeur (`TestBed.inject(Signalement)`). Or `signalement.ts` exporte `Signalement` sous forme d'**interface** (ligne 17) et la classe du service s'appelle `SignalementService` (ligne 44). Le test généré par Angular n'a pas suivi le renommage du service.

**Vérification.** La sortie archivée contient une seule erreur de compilation (`TS2693`). Les trois autres fichiers de test n'ont pas pu être exécutés : leur comportement à l'exécution reste inconnu à l'état zéro.

## 3. Conclusions de l'état zéro

1. Aucune suite de tests n'est exécutable à l'état zéro : backend sans tests, frontend avec des tests qui ne compilent pas.
2. La couverture initiale est de 0 % ; le seuil visé de 60 % sur le code métier critique suppose de créer le projet xUnit (I2) et d'écrire les tests (I14, I15).
3. L'absence de pipeline d'intégration continue explique que cette dégradation n'ait jamais été détectée : aucun test n'est lancé automatiquement.

## 4. Fichiers bruts

`npm-test-v0.txt` dans `docs/mesures/v0/`.
