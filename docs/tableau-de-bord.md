# Tableau de bord qualité — FixIt



**Responsables :** Takoua (performance et satisfaction utilisateur), Youssef (sécurité et risque), Raja (fiabilité et efficacité), Nour Khemissi (maintenabilité, efficience, CI et Quality Gate)  

**Périmètre :** Performance, satisfaction utilisateur, sécurité, fiabilité, efficacité, maintenabilité, efficience et chaîne CI/CD  

**Version de référence :** `v0-baseline` → `v1-final` (`a22b4db`)  

**Dernière campagne technique :** 27/12/2026 (SonarCloud `v1-final`, DORA, fiabilité, sécurité ; Lighthouse : 26/12/2026)



## 1. Synthèse des indicateurs avant/après



Les mesures Lighthouse sont réalisées sur six pages, en profil mobile, avec trois exécutions par page. Les valeurs présentées correspondent aux médianes.



| Indicateur | État initial v0 | Dernier état mesuré | Seuil contractuel | Résultat |
|---|---:|---:|---:|---|
| Performance minimale | 77 | 96 | ≥ 80 | Atteint |
| Accessibilité minimale | 81 | 93 | ≥ 90 | Atteint |
| Bonnes pratiques minimales | 100 | 100 | ≥ 90 | Atteint |
| LCP maximal | 2,0 s | 1,7 s | ≤ 2,5 s | Atteint |
| TBT maximal | 1 076 ms | 222 ms | ≤ 400 ms | Atteint |
| TBT — objectif ambitieux | 1 076 ms | 222 ms | ≤ 200 ms | Non atteint |



**Lecture :** les six pages respectent les seuils contractuels de performance, d'accessibilité et de bonnes pratiques. Le TBT maximal du tableau de bord est de 222 ms : il respecte le seuil contractuel de 400 ms, mais dépasse encore l'objectif ambitieux de 200 ms de 22 ms.



## 2. Évolution du bundle frontend



| Indicateur | v0 | Après chargement différé | Dernière mesure |
|---|---:|---:|---:|
| JavaScript initial (kB) | 440,53 | 297,51 | 297,77 |
| Transfert initial (kB) | 108,19 | 83,97 | 84,23 |



Le chargement différé des pages Angular a réduit le JavaScript initial de 440,53 à 297,51 kB, soit environ 32,5 %. Le volume transféré a diminué d'environ 22,4 %. La dernière mesure confirme le maintien de cette réduction.



## 3. Satisfaction utilisateur — SUS



| Indicateur | Valeur |
|---|---:|
| SUS initial v0 | 60,4 / 100 |
| Nombre de répondants initiaux | 19 |
| Moyenne de référence SUS | 68 / 100 |
| Objectif v1 | ≥ 68 / 100 |
| Nouvelle collecte sur staging | En attente |



Le score initial de 60,4/100 est inférieur à la moyenne de référence de 68. Une nouvelle enquête devra être réalisée sur l'environnement de staging auprès d'au moins cinq répondants, avec le même questionnaire SUS, afin de mesurer l'évolution de la satisfaction.



## 4. Historique des campagnes Lighthouse



| Campagne | Performance minimale | Accessibilité minimale | TBT maximal |
|---|---:|---:|---:|
| v0-baseline (06/12) | 77 | 81 | 1 076 ms |
| intermediaire-1 (07/12) | 84 | 81 | 608 ms |
| après accessibilité (26/12) | 96 | 93 | 240 ms |
| après optimisation statistiques (26/12) | 96 | 93 | 222 ms |



La campagne intermédiaire montre notamment l'amélioration de l'accessibilité après correction des contrastes, des repères HTML et des libellés. Le chargement différé a ensuite réduit le bundle initial. La simplification du calcul des statistiques du tableau de bord est suivie d'une baisse observée du TBT de 240 à 222 ms, sans que cette seule comparaison permette d'établir une causalité.



## 5. État des actions de contrôle



| Action | État | Observation |
|---|---|---|
| M7 — Mesures Lighthouse et accessibilité | Réalisée | Campagnes initiale et après amélioration documentées |
| M11 — Documentation des mesures | Partiellement réalisée | Mesures techniques documentées ; contrôle SUS v1 encore attendu |
| C5 — Comparaison avant/après | Partiellement réalisée | Comparaison disponible, mais versions de Chrome différentes |
| C6 — SUS sur staging | En attente | Nouvelle collecte auprès d'au moins cinq répondants |
| C7 — Tableau de bord avant/après | Réalisée | Tableau de bord créé et référencé dans le rapport final |


## 6. Limites et précautions d'interprétation



- Les mesures Lighthouse ont été effectuées localement sur Windows 11, avec un poste dont les autres activités ne sont pas entièrement contrôlées.

- Les campagnes initiales et finales utilisent respectivement Chrome 158 et Chrome 159.

- Une variabilité pouvant atteindre 11 points de Performance et 426 ms de TBT a été observée sur un même code.

- La dernière campagne a été réalisée avec une modification de `dashboard.ts` qui n'était pas encore incluse dans le commit `8883106` affiché par le rapport de mesure.

- La campagne finale concerne un utilisateur connecté dont la liste visible comporte un seul signalement. Les résultats ne suffisent donc pas à caractériser la performance sous une charge importante.

- Le SUS v1 n'a pas encore été collecté : aucune amélioration de satisfaction ne peut être affirmée à ce stade.



## 7. Sources des mesures



- `docs/mesures/v0/lighthouse-v0.md`

- `docs/mesures/v0/bundle-v0.txt`

- `docs/mesures/intermediaire/lighthouse-intermediaire-1.md`

- `docs/mesures/intermediaire/README.md`

- `docs/mesures/intermediaire/bundle-apres-2.txt`

- `docs/mesures/apres-accessibilite/lighthouse-apres-accessibilite.md`

- `docs/mesures/apres-optimisation-statistiques/lighthouse-apres-optimisation-statistiques.md`

- `docs/questionnaire/calcul-sus.md`

- `docs/rapport/rapport-final-fixit.md`


## 8. Sécurité et risque — périmètre Youssef

La mesure de contrôle a été exécutée le 27/12/2026 sur le tag `v1-final` (commit `a22b4db073bc865b808872264cea3169d7105e2d`).

**Trois jeux de mesures sont comparés.**

- **M8** : mesure initiale officielle de l'état zéro (7 décembre 2026) sur `v0-baseline`. Elle reste la référence officielle.
- **v0-controle** : rejeu de `v0-baseline` avec l'image d'analyse reproductible (M9), donc avec le même script et les mêmes versions d'outils que `v1-final`.
- **v1-final** : mesure finale.

Pour juger l'évolution, on compare **v0-controle à v1-final** (mêmes outils et paramètres, règle 5.2). Les valeurs M8 sont rappelées comme repère : certaines ont changé entre M8 et le rejeu pour des raisons de mesure (liste d'exceptions Gitleaks ajoutée en I9, base d'avis npm mise à jour).

**Trois périmètres de lecture.**

1. **Livrable** : code, dépendances de production, image Docker. Les seuils du contrat (§ 3.3) s'y appliquent.
2. **Historique figé de `v0-baseline`** : le tag de référence n'est jamais réécrit, donc les secrets de l'état zéro y restent visibles (changés ou retirés du code en I8).
3. **Outillage et hygiène CI** : workflows GitHub, scripts de mesure, dépendances de développement. Non livrés.

### 8.1 Mesures rejouées

| Indicateur | M8 (v0) | v0-controle | v1-final | Cible | Atteinte ? | Justification |
|---|---:|---:|---:|---:|---|---|
| Gitleaks, règles du projet, fichiers courants (`--no-git`) | — | — | **0** | 0 | ✅ Atteinte (livrable) | Aucun secret dans l'arbre `v1-final`. Effet direct de I8 (secrets en variables d'environnement). |
| Gitleaks, règles du projet, historique | 6 | 5 | 6 | 0 | Non (historique figé), expliqué | 5 détections viennent de l'historique de `v0-baseline`, non réécrit. La 6ᵉ est un faux positif : `${POSTGRES_PASSWORD}` dans un bloc de texte de `ci.yml`, à ajouter à la liste d'exceptions en suivi. Écart M8 (6) → rejeu (5) : liste d'exceptions introduite en I9. |
| Gitleaks, règles par défaut, historique | 0 | 0 | 88 | 0 | Non (faux positifs), expliqué | Faux positifs d'entropie sur des artefacts JSON de mesure présents dans l'historique ; ce ne sont pas 88 secrets. Le scan des fichiers courants est à 0 (ligne 1). |
| Semgrep, OWASP Top Ten | 0 | 0 | 28 | 0 finding bloquant | ✅ Atteinte sur le code applicatif ; alertes hors code qualifiées | 27 avertissements `github-actions-mutable-action-tag` (actions en `@v4` à épingler sur un commit après le tag ; sans impact sur les mesures) et 1 faux positif `last-user-is-root` : le `USER root` de la ligne 21 du Dockerfile est transitoire (installation de `curl`), l'image finale s'exécute sous `USER app` (ligne 30). |
| npm, tous les paquets | 20 | 24 | 24 | 0 critique ou haute | Non (dépendances de développement), expliqué | 24 avis (1 faible, 12 modérés, 8 hauts, 3 critiques), tous dans les `devDependencies`, non livrées. Identique au rejeu : pas de régression ; l'écart avec M8 (20) vient d'un registre d'avis mis à jour. |
| npm, production (`--omit=dev`) | 0 | 0 | 0 | 0 | ✅ Atteinte (livrable) | Aucun avis sur les dépendances livrées. |
| Audit des dépendances .NET | 0 | 0 | 0 | 0 | ✅ Atteinte (livrable) | Aucun paquet vulnérable (transitifs compris). |
| Trivy, système de fichiers | 0 | 0 | 5 (2 moyennes, 3 hautes) | 0 hors outillage de mesure | Non (outillage), expliqué | Les 5 constats sont dans `scripts/mesure-lighthouse/package-lock.json` (outil de mesure, non livré, hors périmètre du contrat § 3.3). `fixit-frontend/package-lock.json` : 0. |

### 8.2 Autres contrôles de sécurité et liberté vis-à-vis du risque

| Indicateur | M8 (v0) | v0-controle | v1-final | Cible | Atteinte ? | Justification |
|---|---:|---:|---:|---:|---|---|
| Mots de passe faibles refusés à l'inscription | Non (`MinLength(6)`) | — | 100 % des cas du jeu de test | 100 % | ✅ Atteinte (livrable) | I8 : `MotDePasseFortAttribute` (8 caractères, lettre et chiffre, mots courants refusés) et 9 tests xUnit. |
| Trivy, image Docker livrée (CI, I9) | pas d'image | pas d'image | 0 critique ou haute | 0 (avec correctif) | ✅ Atteinte (livrable) | Job Trivy du pipeline sur l'image multi-stage (`--ignore-unfixed`, CRITICAL et HIGH). |
| SonarCloud, note de sécurité | C | — | A | A | ✅ Atteinte (livrable) | La vulnérabilité de `v0` (mot de passe en dur dans `appsettings.json`) est corrigée en I8 ; Quality Gate vert sur `v1-final`. |
| Confiance dans l'enregistrement (C6) | 2,68 / 4 | — | En attente | ≥ 3,00 / 4 | En attente (staging) | Collecte sur staging avec le questionnaire utilisé pour le SUS (≥ 5 répondants). |
| Information perdue ou modifiée (C6) | non relevé | — | En attente | 0 | En attente (staging) | Fiche d'observation à remplir sur staging. |
| Accès sans autorisation (C6) | non mesuré | — | En attente | 0 cas | En attente (staging) | Test manuel avec deux comptes de droits différents, sur staging. |

### 8.3 Lecture d'ensemble

**Livrable.** Les seuils du contrat portant sur le livrable sont atteints : dépendances de production (.NET et npm) à 0, scan Gitleaks des fichiers courants à 0, mots de passe robustes imposés, image Docker livrée sans faille critique ou haute corrigeable, note de sécurité SonarCloud A, aucun finding Semgrep bloquant sur le code applicatif.

**Périmètre élargi.** Les cibles ne sont pas atteintes sur l'historique figé de `v0-baseline`, sur les faux positifs d'entropie Gitleaks, sur l'outillage (Trivy sur le lockfile de Lighthouse) ni sur les dépendances de développement (npm). Chaque écart est expliqué ci-dessus ; aucun n'est une régression du code livré.

**Décision.** `v1-final` reste tel quel. Les alertes hors livrable forment une dette de durcissement à traiter après le tag, sans effet sur les mesures présentées : épingler les actions GitHub sur un commit, retirer le `USER root` transitoire du Dockerfile (ou justifier l'exception), ajouter la ligne de `ci.yml` à la liste d'exceptions Gitleaks, mettre à jour les dépendances de l'outil Lighthouse (`npm audit fix`).

**Limites.** Un résultat à 0 ne prouve pas l'absence de faille (pas de test d'intrusion). `npm audit` interroge un registre vivant : seule la comparaison v0-controle / v1-final est faite à avis identiques. La liberté vis-à-vis du risque n'est pas mesurée à ce stade : aucune amélioration ne peut être affirmée avant la collecte sur staging.

### Sources des mesures de sécurité

- Mesure initiale M8 : `docs/mesures/v0/securite/`
- Rejeu comparatif de la baseline : `docs/mesures/v0-controle/securite/`
- Mesure sur `v1-final` : `docs/mesures/v1/securite/`
- Script de rejeu : `scripts/mesure-securite/mesure-securite.sh`


## 9. Fiabilité et efficacité — périmètre Raja

La mesure de contrôle a été exécutée le 27/12/2026 sur le tag `v1-final` (commit `a22b4db073bc865b808872264cea3169d7105e2d`). Le protocole est identique à celui de l'état zéro : mêmes outils (Lizard 1.26.1, SDK .NET 10.0.404, Coverlet + xUnit), mêmes commandes, même périmètre de couverture (`Controllers` + `Services` selon `coverlet.runsettings`).

### 9.1 Indicateurs de fiabilité — maturité et disponibilité

| Indicateur | v0-baseline | v1-final | Seuil du contrat | Atteint ? |
|---|---:|---:|---:|---|
| Tests backend (xUnit) | 0 | **133** | — | ✅ |
| Couverture lignes | 0 % | **98,15 %** | ≥ 60 % | ✅ |
| Couverture branches | 0 % | **92,99 %** | — | ✅ |
| Projets de test `.csproj` | 0 | **1** (`FixIt.API.Tests`) | — | ✅ |
| `[Fact]` / `[Theory]` dans les sources | 0 | **92** | — | ✅ |
| Méthodes C# au-dessus de CCN 10 (Lizard) | 6 | **2** | CCN < 10 | ⚠️ 2 résiduelles assumées |
| Méthodes de `SignalementsController` à CCN ≥ 10 | 4 | **0** | CCN < 10 | ✅ |
| Endpoint `GET /health` | inexistant | **200 Healthy / 503 Unhealthy** | 100 % après déploiement | ✅ |
| Smoke test post-déploiement dans CD | inexistant | **bloquant** (`cd.yml`) | échec si KO | ✅ |
| Seuil bloquant de couverture dans CI | inexistant | **≥ 60 %** (`ci.yml`) | — | ✅ |

**Lecture :** la couverture de tests backend passe de 0 % (aucun test exécutable) à **98,15 % de lignes / 92,99 % de branches** sur le périmètre `Controllers` + `Services`, soit **133 tests verts** (dont 3 tests d'intégration PostgreSQL via Testcontainers). Les 4 méthodes de `SignalementsController` qui dépassaient CCN 10 à l'état zéro (16, 15, 13, 12) sont toutes redescendues sous le seuil après I5. Deux avertissements Lizard subsistent en C# : `DbSeeder.InitialiserAsync` (CCN 17, code d'initialisation exécuté une fois, hors périmètre du contrat, déjà présent à v0) et `AuthService.ValiderTokenJwt` (CCN 10, à la limite exacte du seuil, déjà présent à v0). Ces deux points sont assumés (voir `RajaAnalyze.tex` § « Ce qui est volontairement laissé en l'état »).

### 9.2 Qualité à l'utilisation — efficacité (C6, en attente staging)

| Indicateur | v0 | v1-final | Cible | État |
|---|---:|---:|---:|---|
| Confiance dans l'enregistrement | 2,68 / 4 | En attente | ≥ 3,00 / 4 | En attente (staging) |
| Réussite sans aide — Tâche 1 (déclarer) | 74 % | En attente | ≥ 80 % | En attente (staging) |
| Réussite sans aide — Tâche 2 (détail + commentaire) | 58 % | En attente | ≥ 80 % | En attente (staging) |
| Réussite sans aide — Tâche 3 (retrouver + notifications) | 63 % | En attente | ≥ 80 % | En attente (staging) |

**Note :** la re-mesure efficacité (C6) se fera sur l'environnement de staging avec le même protocole (trois tâches guidées, ≥ 5 répondants, observateur présent). Le déploiement automatique en staging (I12) garantit que la version testée est celle de `v1-final` publiée sur GHCR.

### 9.3 État des actions de contrôle — périmètre Raja

| Action | État | Observation |
|---|---|---|
| C2 — Seuils bloquants (couverture + smoke test) | ✅ Réalisée | Seuil ≥ 60 % dans `ci.yml` + smoke test `/health` bloquant dans `cd.yml` |
| C5 — Re-mesure v1-final | ✅ Réalisée | Lizard, Roslyn, tests et couverture mesurés sur `v1-final` |
| C6 — Qualité à l'utilisation sur staging | ⏳ En attente | Collecte SUS + efficacité à organiser avec Takoua (≥ 5 répondants) |
| C7 — Tableau de bord avant/après | ✅ Réalisée | Présente section |
| C8 — README (section fiabilité) | ⏳ À compléter | Section fiabilité/efficacité à ajouter ou compléter |
| C9 — Chapitre Control du rapport | ⏳ À rédiger | `RajaControl.tex` |
| C12 — Vidéo (minute de voix) | ⏳ À faire | Script de la minute |
| C14, C15 — Soutenance, évaluations | ⏳ À venir | Répétition + fiches |

### 9.4 Limites et décisions assumées

- **2 warnings Lizard C# résiduels** : `DbSeeder.InitialiserAsync` (CCN 17, hors périmètre) et `AuthService.ValiderTokenJwt` (CCN 10, au seuil). Décision documentée dans `RajaAnalyze.tex` § « Ce qui est volontairement laissé en l'état ».
- **2 warnings Lizard TS** (`dashboard.ts`, CCN 16) : périmètre frontend (Takoua), hors de la partie Fiabilité backend.
- **Couverture 98,15 %** : les 1,85 % non couverts sont des branches défensives (claim `NameIdentifier` non numérique, variante sans accent de statut, entrées vides) qui ne constituent pas des défauts.
- **Qualité à l'utilisation (C6)** : encore en attente sur staging — aucune amélioration de l'efficacité ne peut être affirmée avant la collecte.

### Sources des mesures de fiabilité et d'efficacité

- `docs/mesures/v0/metriques-oo-v0.md` — mesures OO à l'état zéro (Lizard, Roslyn)
- `docs/mesures/v0/tests-v0.md` — état des tests à l'état zéro (0 test, 0 %)
- `docs/mesures/v0/lizard-cs-ccn9.txt`, `docs/mesures/v0/lizard-ts-ccn9.txt`
- `docs/mesures/v0/roslyn-regles-v0.csv`
- `docs/mesures/v1/environnement-v1.txt`
- `docs/mesures/v1/tests-comptage-v1.txt`
- `docs/mesures/v1/couverture-v1.md`
- `docs/mesures/v1/lizard-cs-ccn9.txt`, `docs/mesures/v1/lizard-ts-ccn9.txt`
- `docs/mesures/v1/roslyn-regles-v1.csv`
- `docs/questionnaire/calcul-sus.md`



---

## 10. Maintenabilité, efficience et CI / Quality Gate — périmètre Nour Khemissi

La mesure de contrôle finale (`C5`) a été exécutée le **27/12/2026** sur le tag officiel **`v1-final`** (`a22b4db`) via le pipeline GitHub Actions (`CI – Build, Tests, Analyse Statique & Artefact #125`, `target_ref=v1-final`, durée 2 min 53 s) et l'analyse de l'historique Git `v0-baseline..v1-final`.

### 10.1 Indicateurs de maintenabilité (SonarCloud ISO/IEC 5055 & Modularité)

| Indicateur | `v0-baseline` | `v1-final` (27/12/2026) | Seuil du contrat | Résultat |
| :--- | :---: | :---: | :---: | :---: |
| Note Maintenabilité SonarCloud | **A** | **A** *(Fiabilité A, Sécurité A — Triple A)* | Note A (ratio ≤ 5 %) | ✅ Atteint |
| Défauts totaux SonarCloud (`issues`) | 44 | **12** *(0 Bug, 0 Vuln., 0 Majeur)* | Baisse forte | ✅ Atteint |
| Code Smells majeurs / critiques | **13** | **0** *(corrigés PR #21)* | 0 nouveau majeur/critique | ✅ Atteint |
| Dette technique SonarCloud (`sqale_index`) | **67 min** | **2 min** *(−97,0 %)* | Ratio ≤ 5 % | ✅ Atteint |
| Duplication globale | 0,0 % | **0,0 %** | < 3 % | ✅ Atteint |
| Couverture globale SonarCloud | **0,0 %** | **72,7 %** *(95,9 % à 100 % sur les fichiers refactorés)* | ≥ 60 % | ✅ Atteint |
| Taille de `SignalementsController.cs` | **650 lignes** (516 NLOC) | **135 lignes** (111 NLOC, −78,5 %) | ≤ 350 lignes | ✅ Atteint |
| Complexité cognitive (`SignalementsController.cs`) | **103** *(61,3 % backend)* | **9** *(−91,3 %)* | ≤ 15 | ✅ Atteint |
| Appels directs `_context` dans le Controller | **30** | **0** *(couche `Services/` : 4 classes)* | Séparation Controller / Service | ✅ Atteint |
| Blocs `new Notification` dupliqués | **7** | **1** (`NotificationService.Ajouter`, couv. 100 %) | Élimination duplication | ✅ Atteint |

**Lecture :** tous les seuils de maintenabilité sont atteints. Le projet passe d'un profil `A / C / C` (44 défauts, 0 % de couverture, 67 min de dette) à un **Triple A (`A / A / A`)** avec **0 bug, 0 vulnérabilité, 0 Code Smell majeur**, **2 min de dette technique** et **72,7 % de couverture globale**. Les 12 avis résiduels sont exclusivement 1 Mineur TypeScript (`S7773`, 2 min) et 11 Info (dont les 8 `.ToLower()` EF Core volontairement conservés pour PostgreSQL).

### 10.2 Indicateurs DevOps — Pipeline CI (`I3`), Quality Gate (`C1`) & DORA

| Indicateur | `v0-baseline` | `v1-final` (27/12/2026) | Seuil du contrat | Résultat |
| :--- | :---: | :---: | :---: | :---: |
| Fréquence d'intégration (DORA) | 0 PR / 1 lancement local (20 j) | **49 PR fusionnées** (~2,3 / j) + CD staging | Livraisons fréquentes | ✅ Atteint |
| Délai de détection / Lead Time CI (DORA) | **7 j 15 h** | **~3 min** (run `#125` : 2 min 53 s) | < 5 min | ✅ Atteint |
| Taux d'échec des changements (DORA) | **100 %** (1/1) | **~4 %** (0 régression applicative) | Réduction forte | ✅ Atteint |
| Temps de rétablissement / MTTR (DORA) | 7 j 15 h (0 rollback) | **~15–30 min** + script rollback + `/health` | Rétablissement rapide | ✅ Atteint |
| Quality Gate bloquant (`C1`) | Absent | **Actif sur `develop` & `main`** (4 checks `Required` + `Sonar way`) | Bloquant avant Merge | ✅ Atteint |

### 10.3 Qualité en usage — Efficience (`C6`, en attente staging)

| Indicateur | `v0` ($n = 19$) | `v1-final` | Cible | État |
| :--- | :---: | :---: | :---: | :---: |
| Taux de tâches avec aide ou échec | 35 % | En attente | Baisse mesurée | ⏳ En attente (staging) |

### Sources des mesures de maintenabilité et DORA (Nour)

- `docs/mesures/v0/sonarqube-iso5055-v0.md`, `sonar-metrics-v0.json`, `sonar-issues-v0.json`, `dora-v0.md`
- `docs/mesures/v1/sonarqube-iso5055-v1.md`, `sonar-metrics-v1.json`, `sonar-issues-v1.json`, `dora-v1.md`
- `scripts/mesure-sonar.sh` (`M10`) et `.github/workflows/ci.yml` (`I3`, `C1`)
