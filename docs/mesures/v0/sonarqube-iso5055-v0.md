# Analyse statique SonarCloud (ISO/IEC 5055) : état zéro (`v0-baseline`)

> **Auteur :** Nour Khemissi (tâche `M3`, Maintenabilité & Intégration continue).
> **Date de mesure :** 07/12/2026 (horodatage SonarCloud : `2026-12-07T21:37:06Z`).
> **Référence mesurée :** tag gelé `v0-baseline`, commit `dde70f7e97d6e8326bf6af3446cb759ecd88380c` (avant tout refactoring).
> **Tableau de bord public SonarCloud :** <https://sonarcloud.io/project/overview?id=55-alt_FixIt-PostgreSQL>
> **Preuves brutes archivées :** [`sonar-metrics-v0.json`](./sonar-metrics-v0.json) et [`sonar-issues-v0.json`](./sonar-issues-v0.json).

---

## 1. Environnement, méthode et reproductibilité

### Choix méthodologique (CI-based Analysis vs Automatic Analysis)

Lors de l'import initial du dépôt dans SonarCloud (`organisation : 55-alt`, `clé projet : 55-alt_FixIt-PostgreSQL`), le mode par défaut *Automatic Analysis* ne couvrait que les fichiers frontend (`fixit-frontend`, 4 704 NLOC) et **ignorait le backend C# (`FixIt.API`)**, car l'analyseur C# de SonarSource nécessite une compilation complète via `dotnet build` pilotée par `dotnet-sonarscanner`.

Nous avons donc désactivé *Automatic Analysis* et basculé en **analyse CI via GitHub Actions** (`ubuntu-latest`, .NET 10 SDK, Java 17 Temurin, Node.js 22, `dotnet-sonarscanner`), avec extraction exacte du tag gelé `v0-baseline` (`dde70f7`).

### Commande exacte exécutée (rejouable à l'identique sur `v1-final`)

```bash
# Extraction sur la référence gelée v0-baseline (commit dde70f7)
git checkout v0-baseline

# Installation du scanner officiel SonarSource pour .NET
dotnet tool install --global dotnet-sonarscanner

# Début de l'analyse (couvre FixIt.API en C# + fixit-frontend via scanAll=true)
dotnet-sonarscanner begin \
  /o:"55-alt" \
  /k:"55-alt_FixIt-PostgreSQL" \
  /d:sonar.host.url="https://sonarcloud.io" \
  /d:sonar.token="$SONAR_TOKEN" \
  /d:sonar.exclusions="**/bin/**,**/obj/**,**/node_modules/**,**/dist/**,**/*.spec.ts" \
  /d:sonar.scanner.scanAll=true

# Compilation complète du backend .NET 10
dotnet build FixIt.API/FixIt.API.csproj --no-incremental

# Envoi du rapport complet à SonarCloud
dotnet-sonarscanner end /d:sonar.token="$SONAR_TOKEN"
```

Cette séquence est industrialisée dans le pipeline CI [`.github/workflows/ci.yml`](../../../.github/workflows/ci.yml) (tâche `I3`) ainsi que dans le script reproductible [`scripts/mesure-sonar.sh`](../../../scripts/mesure-sonar.sh) (tâche `M10`), qui exporte également les métriques JSON depuis l'API SonarCloud.

### Paramètres d'exclusion

- `**/bin/**,**/obj/**` : artefacts de compilation .NET.
- `**/node_modules/**,**/dist/**` : dépendances tierces et bundle compilé Angular.
- `**/*.spec.ts` : fichiers de test squelettes générés par Angular CLI (même périmètre d'exclusion que Lizard en `M5`, afin de ne pas fausser la comparaison entre `v0` et `v1`).

---

## 2. Synthèse globale ISO/IEC 5055 (`v0-baseline`)

| Dimension / Indicateur | Clé API SonarCloud | Valeur `v0-baseline` | Note / Statut | Seuil contrat (`docs/contrat-qualite.md`) |
|---|---|---|---|---|
| **Lignes de code utiles (NLOC)** | `ncloc` | **6 193** (50 fichiers, 39 classes, 383 fonctions) | informatif | — |
| **Maintenabilité — Code Smells** | `code_smells` | **22** (0 bloquant, 0 critique, **13 majeurs**, 1 mineur, 8 info) | — | 0 bloquant/critique ; −50 % des majeurs |
| **Maintenabilité — Dette technique** | `sqale_index` | **67 min** (1 h 07 min) | — | — |
| **Maintenabilité — Ratio de dette** | `sqale_debt_ratio` | **0,0 %** (< 0,1 %) | **A** (`1.0`) | Rating **A** (ratio ≤ 5 %) |
| **Duplication** | `duplicated_lines_density` | **0,0 %** (0 ligne, 0 bloc, 0 fichier) | OK *(voir limite § 6)* | **< 3 %** |
| **Complexité cognitive totale** | `cognitive_complexity` | **252** *(dont **103** dans `SignalementsController.cs`)* | point chaud | ≤ 15 par méthode |
| **Complexité cyclomatique totale** | `complexity` | **721** | informatif | CCN < 10 par méthode (Lizard `M5`) |
| **Fiabilité — Bugs** | `bugs` | **21** (21 majeurs) | **C** (`3.0`) | — *(complément `M5`/`M6`)* |
| **Sécurité — Vulnérabilités** | `vulnerabilities` | **1** (1 majeure : mot de passe en dur `appsettings.json`) | **C** (`3.0`) | **0**, note **A** (Sécurité, Youssef) |
| **Sécurité — Security Hotspots** | `security_hotspots` | **0** | **A** (`1.0`) | 0 non revu |
| **Couverture de tests** | `coverage` | **0,0 %** | non couvert | **≥ 60 %** (Fiabilité, Raja) |
| **Densité de commentaires** | `comment_lines_density` | **4,4 %** (288 lignes de commentaires) | informatif | — |
| **Quality Gate SonarCloud par défaut** | `alert_status` | `OK` *(voir limite § 6)* | — | Quality Gate personnalisé bloquant (`C1`) |

---

## 3. Répartition par langage analysé

| Langage | Fichiers | NLOC | Code Smells | Bugs | Vulnérabilités | Dette (min) | Complexité cognitive | Complexité cyclomatique |
|---|---:|---:|---:|---:|---:|---:|---:|---:|
| **C# (`cs`)** — `FixIt.API` | 14 | 1 557 | 9 | 0 | 0 | 5 | **168** | 393 |
| **TypeScript (`ts`)** — `fixit-frontend` | 17 | 1 383 | 1 | 0 | 0 | 2 | 84 | 319 |
| **HTML (`web`)** — `fixit-frontend` | 9 | 1 045 | 12 | **21** | 0 | **60** | 0 | 9 |
| **CSS (`css`)** — `fixit-frontend` | 9 | 2 208 | 0 | 0 | 0 | 0 | 0 | 0 |
| **JSON (`json`)** — `appsettings.json` | 1 | 0 | 0 | 0 | **1** | 0 | 0 | 0 |
| **Total projet** | **50** | **6 193** | **22** | **21** | **1** | **67** | **252** | **721** |

> **Cohérence vérifiée avec `M5` (Raja, Lizard) :** le volume de code source mesuré par SonarCloud est **strictement identique** à celui mesuré par Lizard sur `v0-baseline` : **1 557 NLOC en C#** (14 fichiers) et **1 383 NLOC en TypeScript** (17 fichiers, hors `.spec.ts`). SonarCloud complète ce périmètre avec les templates HTML (1 045 NLOC) et les feuilles de style CSS (2 208 NLOC).

---

## 4. Inventaire détaillé des 44 constats SonarCloud

### 4.1 Synthèse par règle

| Type ISO 5055 | Sévérité | Règle SonarCloud | Occurrences | Effort estimé | Description |
|---|---|---|---:|---:|---|
| **Bug** (Fiabilité) | `MAJOR` | `Web:InputWithoutLabelCheck` | **21** | — | Champ `<input>` / `<select>` / `<textarea>` sans étiquette accessible associée |
| **Code Smell** (Maintenabilité) | `MAJOR` | `Web:S6853` | **12** | 60 min | Balise `<label>` non reliée (`for`/`id` ou imbrication) à un contrôle de formulaire |
| **Code Smell** (Maintenabilité) | `MAJOR` | `csharpsquid:S6966` | **1** | 5 min | Appel synchrone `app.Run()` dans un contexte asynchrone (`Program.cs`) |
| **Code Smell** (Maintenabilité) | `MINOR` | `typescript:S7773` | **1** | 2 min | Utilisation de `isNaN(...)` au lieu de `Number.isNaN(...)` |
| **Code Smell** (Maintenabilité) | `INFO` | `external_roslyn:CA1862` | **8** | 0 min* | Comparaisons de chaînes via `.ToLower()` au lieu de `StringComparison.OrdinalIgnoreCase` |
| **Vulnérabilité** (Sécurité) | `MAJOR` | `csharpsquid:S2068` | **1** | 30 min | Mot de passe en dur détecté dans `FixIt.API/appsettings.json` (ligne 3) |
| **Total** | | **6 règles distinctes** | **44** | **67 min (Maint.) + 30 min (Séc.)** | |

*\*Les diagnostics Roslyn externes importés (`external_roslyn:CA1862`) sont remontés avec un effort de remédiation par défaut de `0 min` dans SonarCloud.*

### 4.2 Détail des constats Backend (`FixIt.API`) et TypeScript (`fixit-frontend`)

| Fichier | Ligne(s) | Type | Sévérité | Règle | Constat précis |
|---|---:|---|---|---|---|
| `FixIt.API/appsettings.json` | 3 | Vulnérabilité | `MAJOR` | `csharpsquid:S2068` | `"password" detected here, make sure this is not a hard-coded credential.` (chaîne de connexion PostgreSQL avec mot de passe en clair) |
| `FixIt.API/Program.cs` | 87 | Code Smell | `MAJOR` | `csharpsquid:S6966` | `Await RunAsync instead.` (`await app.RunAsync();` recommandé) |
| `FixIt.API/Controllers/SignalementsController.cs` | 84, 85, 92, 99, 106 | Code Smell | `INFO` | `external_roslyn:CA1862` | 5 comparaisons `.ToLower()` dans `GetSignalements` au lieu de `StringComparison.OrdinalIgnoreCase` (à adapter selon traduction EF Core / LINQ en `I4`) |
| `FixIt.API/Controllers/AuthController.cs` | 32, 80 | Code Smell | `INFO` | `external_roslyn:CA1862` | 2 comparaisons de chaînes insensibles à la casse via `.ToLower()` |
| `FixIt.API/Controllers/UtilisateursController.cs` | 86 | Code Smell | `INFO` | `external_roslyn:CA1862` | 1 comparaison de chaîne insensible à la casse via `.ToLower()` |
| `fixit-frontend/src/app/pages/detail-signalement/detail-signalement.ts` | 75 | Code Smell | `MINOR` | `typescript:S7773` | `Prefer Number.isNaN over isNaN.` |

### 4.3 Détail des constats Templates HTML (`fixit-frontend`)

| Fichier | `Web:InputWithoutLabelCheck` (Bugs) | `Web:S6853` (Code Smells) | Dette Maintenabilité | Lien avec les autres axes |
|---|---:|---:|---:|---|
| `fixit-frontend/src/app/pages/detail-signalement/detail-signalement.html` | 8 | 7 | 35 min | Accessibilité & lisibilité (Takoua `A3`), friction tâche 2 (`D3`) |
| `fixit-frontend/src/app/pages/utilisateurs/utilisateurs.html` | 9 | 5 | 25 min | Accessibilité des formulaires d'administration |
| `fixit-frontend/src/app/pages/dashboard/dashboard.html` | 4 | 0 | 0 min | Accessibilité des filtres du tableau de bord (`A3`) |
| **Total HTML** | **21** | **12** | **60 min** | |

---

## 5. Points chauds de maintenabilité et de complexité cognitive

Classement des fichiers les plus critiques selon SonarCloud sur `v0-baseline` :

| Rang | Fichier | Langage | NLOC | Complexité cognitive | Complexité cyclomatique | Code Smells | Bugs / Vuln. | Dette (min) |
|---:|---|---|---:|---:|---:|---:|---:|---:|
| 1 | **`FixIt.API/Controllers/SignalementsController.cs`** | C# | **516** *(650 brutes)* | **103** *(40,9 % projet / 61,3 % C#)* | **120** | 5 | 0 | 0* |
| 2 | **`fixit-frontend/src/app/pages/detail-signalement/detail-signalement.html`** | HTML | 276 | 0 | 3 | **7** | **8 bugs** | **35** |
| 3 | **`fixit-frontend/src/app/pages/utilisateurs/utilisateurs.html`** | HTML | 198 | 0 | 0 | **5** | **9 bugs** | **25** |
| 4 | **`fixit-frontend/src/app/pages/detail-signalement/detail-signalement.ts`** | TS | 300 | **20** | 84 | 1 | 0 | 2 |
| 5 | **`FixIt.API/Data/DbSeeder.cs`** | C# | 225 | **20** | 25 | 0 | 0 | 0 |
| 6 | **`fixit-frontend/src/app/pages/dashboard/dashboard.ts`** | TS | 266 | **19** | 80 | 0 | 0 | 0 |
| 7 | **`FixIt.API/Services/AuthService.cs`** | C# | 176 | 13 | 34 | 0 | 0 | 0 |
| 8 | **`FixIt.API/Controllers/UtilisateursController.cs`** | C# | 169 | 10 | 33 | 1 | 0 | 0* |
| 9 | **`FixIt.API/Controllers/AuthController.cs`** | C# | 110 | 8 | 21 | 2 | 0 | 0* |
| 10 | **`FixIt.API/appsettings.json`** | JSON | — | 0 | 0 | 0 | **1 vuln.** | 0 *(30 séc.)* |

---

## 6. Interprétation, convergence équipe et limites méthodologiques

### Interprétation des résultats

1. **`SignalementsController.cs` est le point chaud structurel n° 1 de maintenabilité.** À lui seul, il concentre **61,3 % de la complexité cognitive du backend C#** (103 sur 168) et **40,9 % de tout le projet** (103 sur 252), avec 516 NLOC (650 lignes brutes). Ce constat converge totalement avec l'analyse orientée objet de Raja (`M5` : CBO = 55, Indice de maintenabilité = 50, 4 méthodes dépassant CCN = 10) et le retour libre du questionnaire (`A6` : *« refactoring backend »*). Il constitue la cible prioritaire du refactoring **`I4`** (extraction d'un service métier `SignalementService` et découpage des méthodes complexes).
2. **Double dégradation des notes Fiabilité (`C`) et Sécurité (`C`) à l'état zéro.**
   - La note **Fiabilité `C`** est entièrement causée par les **21 bugs HTML majeurs** (`Web:InputWithoutLabelCheck`) sur `utilisateurs.html`, `detail-signalement.html` et `dashboard.html`, doublés de **12 Code Smells majeurs** (`Web:S6853`). Ces 33 défauts rejoignent directement les constats d'accessibilité de Takoua (`M7`, score Lighthouse Accessibilité 81–84) et la friction observée en tâche 2 (`D3`).
   - La note **Sécurité `C`** confirme le constat de Youssef (`Annexe D`) : présence d'un mot de passe PostgreSQL en clair dans `FixIt.API/appsettings.json` (règle `csharpsquid:S2068`).
3. **Les 13 Code Smells majeurs représentent 100 % de la dette de maintenabilité significative** (65 min sur 67 min : 60 min dans les templates HTML + 5 min dans `Program.cs:87`), rendant l'objectif du contrat (*réduction ≥ 50 % des Code Smells majeurs*) clairement atteignable et vérifiable dès `I4` + les corrections d'accessibilité frontend.

### Limites méthodologiques (documentées honnêtement)

1. **Duplication affichée à `0,0 %` malgré la redondance CSS constatée en `Annexe B`.** SonarCloud n'applique pas son détecteur de copier-coller (CPD) sur les feuilles de style **CSS** (`2 208 NLOC` sur 9 fichiers, dont `dashboard.css` = 594 NLOC, `detail-signalement.css` = 507 NLOC, `utilisateurs.css` = 355 NLOC) et n'identifie que les blocs de tokens strictement identiques dans C# et TypeScript. Le `0,0 %` est donc une limite connue de l'outil sur le CSS ; la factorisation des styles partagés vers `fixit-frontend/src/styles.css` reste pertinente en `I4` et sera mesurée en complément par le nombre de lignes CSS brutes.
2. **Quality Gate par défaut affiché à `OK`.** Le profil *Sonar way* par défaut sur SonarCloud évalue principalement le *New Code* (code ajouté depuis la dernière analyse) et ne bloque pas rétroactivement sur les notes globales `C` de l'état initial. En Phase 5 (*Control*, tâche **`C1`**), un **Quality Gate personnalisé** reprenant les seuils exacts de `docs/contrat-qualite.md` (avec `sonar.qualitygate.wait=true` dans le pipeline CI) sera activé pour rendre le contrôle véritablement bloquant.
3. **Effort `0 min` sur les 8 diagnostics `external_roslyn:CA1862`.** Comme ces règles proviennent de l'analyseur Roslyn du SDK .NET et non de `csharpsquid`, SonarCloud ne leur impute pas d'effort en minutes ; la dette réelle de maintenabilité est donc légèrement sous-estimée par rapport au chiffre brut de `67 min`.

---

## 7. Preuves archivées

- [`docs/mesures/v0/sonar-metrics-v0.json`](./sonar-metrics-v0.json) : réponse JSON complète de l'API `sonarcloud.io/api/measures/component` (27 métriques globales sur `v0-baseline`).
- [`docs/mesures/v0/sonar-issues-v0.json`](./sonar-issues-v0.json) : réponse JSON complète de l'API `sonarcloud.io/api/issues/search` (44 constats détaillés avec fichier, ligne, règle et message).
- Tableau de bord public vérifiable en ligne : <https://sonarcloud.io/project/overview?id=55-alt_FixIt-PostgreSQL>.
