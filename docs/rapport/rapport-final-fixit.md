# Rapport Final Qualité Logicielle & DevOps (Démarche DMAIC)

**Projet :** FixIt – Smart Problem Reporter (Angular 20.3 + ASP.NET Core .NET 10 + EF Core / Npgsql + PostgreSQL 17)  
**Formation :** ISAMM – 3INLOG (2026-2027)  
**Dépôt GitHub :** https://github.com/55-alt/FixIt-PostgreSQL  
**Tableau de bord SonarCloud :** https://sonarcloud.io/project/overview?id=55-alt_FixIt-PostgreSQL  

---

## Équipe & Répartition des responsabilités

| Membre | Qualité Produit (ISO/IEC 25010 / 5055) | Qualité en usage | Axe DevOps |
| :--- | :--- | :--- | :--- |
| **Nour Khemissi** *(Auteure du code initial)* | **Maintenabilité** (Modularité, Modifiabilité) | **Efficience** | **Intégration Continue (CI – `I3`)** & **Quality Gate bloquant (`C1`)** |
| **Takoua** *(Chef de projet)* | Efficacité de performance | Satisfaction (SUS) | Workflow Git (`I1`) & Infrastructure as Code (IaC) |
| **Raja** | Fiabilité | Efficacité | Tests automatisés (`I2`, `I15`) & Supervision (`/health`, `I6`) |
| **Youssef** | Sécurité | Liberté vis-à-vis du risque | Conteneurisation (Docker) & DevSecOps |

> **Consigne collaborative :** Les sections de **Nour Khemissi** sont rédigées et illustrées par ses preuves GitHub / SonarCloud. Les sections réservées à **Takoua**, **Raja** et **Youssef** sont volontairement structurées et laissées vides afin que chaque membre complète directement sa partie par Pull Request sur `develop`.

---

## Sommaire

1. [Phase 1 – Define (Définir)](#1-phase-1--define-définir)
2. [Phase 2 – Measure (Mesurer)](#2-phase-2--measure-mesurer)
3. [Phase 3 – Analyze (Analyser)](#3-phase-3--analyze-analyser)
4. [Phase 4 – Improve (Améliorer)](#4-phase-4--improve-améliorer)
5. [Phase 5 – Control (Contrôler)](#5-phase-5--control-contrôler)
6. [Bilan global & Conclusion](#6-bilan-global--conclusion)

---

# 1. Phase 1 – Define (Définir)

## 1.1 Périmètre fonctionnel & gel fonctionnel

L'application **FixIt – Smart Problem Reporter** est une plateforme Full Stack de signalement et de suivi d'incidents techniques (rôles `User`, `Technician`, `Admin`). Conformément aux règles du projet, le **périmètre fonctionnel est gelé** dès le tag `v0-baseline` (`dde70f7`) : toutes les interventions portent exclusivement sur la qualité interne, la qualité en usage et la chaîne DevOps, sans ajout de nouvelles fonctionnalités métier (mode sombre, e-mails, historique détaillé, application mobile dédiée).

---

## 1.2 Partie Nour Khemissi — Maintenabilité, Efficience & Audit DevOps CI

### Contrat de qualité (`docs/contrat-qualite.md`)
- **Maintenabilité (§ 3.2) :** objectif de maintenir la note **A** SonarCloud (ratio de dette technique ≤ 5 %), éliminer les **13 Code Smells majeurs**, maintenir la duplication **< 3 %**, et ramener la taille de `SignalementsController.cs` de 650 lignes à **≤ 350 lignes** avec une séparation claire `Controller / Service` et une complexité maîtrisée (CCN ≤ 10, complexité cognitive ≤ 15).
- **Efficience (§ 4.2 & `docs/questionnaire/analyse-nour-d3.md`) :** analyse du questionnaire initial (**n = 19 répondants**). Constat : **35 %** des tâches observées ont nécessité de l'aide ou ont échoué ; un répondant (profil *Enseignant ou administratif*, 30/11/2026) a explicitement signalé le besoin de *« interface - refactoring backend »* → formalisé dans l'action **A6** (*Refactorer les points chauds avec des tests*).
- **Seuils du Quality Gate bloquant (§ 6) :** couverture de tests **≥ 60 %** sur le code métier critique (en excluant `Program.cs`, `DbSeeder.cs` et `Migrations` selon § 3.1), note Maintenabilité **A** (ratio ≤ 5 %), duplication **< 3 %**, **0** nouveau Code Smell critique/majeur.
- **Audit DevOps initial (Annexe B) :** à l'état `v0-baseline`, le dépôt ne possédait **aucun dossier `.github/`**, **aucun pipeline CI**, **aucun projet de tests backend**, et **aucun outil d'analyse statique automatisé** (détection tardive des défauts).

---

## 1.3 Partie Takoua — Performance, Satisfaction (SUS) & Workflow Git

### 1.3.1 Efficacité de performance

L'efficacité de performance est retenue comme caractéristique de qualité du produit, conformément à ISO/IEC 25010. Elle vise à améliorer le comportement temporel de l'application et à maîtriser les ressources nécessaires à son fonctionnement.

Ce choix est motivé par les résultats du questionnaire initial : la vitesse perçue obtient une note moyenne de **2,53/5**, et seuls **26 % des répondants** (5 sur 19) jugent l'application rapide. Les premières mesures Lighthouse révèlent également des scores Performance de 77 à 90 et un TBT médian maximal de 1 076 ms.

Les sous-caractéristiques retenues sont :
- **Comportement temporel :** score Performance Lighthouse, Largest Contentful Paint (LCP) et Total Blocking Time (TBT).
- **Utilisation des ressources :** taille du bundle Angular de production.

Les objectifs sont un score Performance mobile d'au moins 80, un LCP inférieur ou égal à 2,5 secondes, un TBT inférieur ou égal à 400 ms (avec une ambition de 200 ms) et un bundle initial inférieur ou égal à 445 kB.

### 1.3.2 Satisfaction des utilisateurs

La satisfaction est retenue comme caractéristique de qualité à l'utilisation. Elle complète les mesures techniques par l'évaluation du ressenti des utilisateurs.

L'état initial est évalué avec le questionnaire standard SUS auprès de 19 répondants. Le score moyen obtenu est de **60,4/100**, inférieur à la référence de 68. La lisibilité de l'interface est également évaluée à 2,63/5 et seuls 26 % des répondants jugent l'application rapide.

Les objectifs retenus pour la mesure finale sur l'environnement de staging sont :
- Score SUS supérieur ou égal à **68/100**.
- Au moins **50 %** de répondants attribuant une note d'au moins 4/5 à la rapidité.
- Note moyenne de lisibilité supérieure ou égale à **3,30/5**.

La mesure finale utilisera le même formulaire que l'état initial, auprès d'au moins cinq répondants.

### 1.3.3 Workflow Git et organisation du développement

Le workflow Git vise à organiser les contributions, faciliter les revues et préserver la stabilité du code intégré.

Les règles définies dans `CONTRIBUTING.md` reposent sur :
- `main` : branche destinée aux versions stables.
- `develop` : branche d'intégration des contributions.
- Branches dédiées selon le type de travail (`feature/`, `fix/`, `refactor/`, `test/`, `ci/`, `infra/`, `docs/`, etc.).
- Pull Requests vers `develop`, avec vérification du pipeline et revue par un membre de l'équipe.
- Convention de commits structurée : `type: description courte`, avec des types tels que `feat`, `fix`, `refactor`, `test`, `ci` et `docs`.

La protection effective de la branche `main` dans les paramètres GitHub doit être distinguée des règles décrites dans la documentation du dépôt.

Ces dispositions contribuent à la traçabilité des changements, à la collaboration et à la réduction des risques d'intégration.
---

## 1.4 Partie Raja — Fiabilité, Efficacité & Audit Tests/Supervision
<!-- À compléter par Raja -->
*À compléter par Raja (cibles fiabilité/efficacité, audit initial tests et supervision Annexe A).*

---

## 1.5 Partie Youssef — Sécurité, Liberté vis-à-vis du risque & Audit DevSecOps
<!-- À compléter par Youssef -->
*À compléter par Youssef (cibles sécurité/risque, audit initial secrets et vulnérabilités).*

---

# 2. Phase 2 – Measure (Mesurer)

## 2.1 Partie Nour Khemissi — Mesures `v0-baseline` (SonarCloud, DORA & Reproductibilité)

Toutes les mesures initiales ont été figées sur le tag **`v0-baseline`** (`dde70f7`) et archivées dans `docs/mesures/v0/`.

### 2.1.1 Script de mesure reproductible (`M10` — PR #9)
Pour garantir la reproductibilité scientifique des métriques, le script [`scripts/mesure-sonar.sh`](../../scripts/mesure-sonar.sh) a été livré dès la PR #9 : il extrait proprement un tag Git donné dans un dossier temporaire (sans modifier l'arbre de travail), exécute `dotnet-sonarscanner` + `dotnet build`, puis exporte les métriques brutes JSON depuis l'API SonarCloud dans `docs/mesures/<label>/`.

### 2.1.2 Résultats SonarCloud ISO/IEC 5055 sur `v0` (PR #11)
Sources archivées : `docs/mesures/v0/sonarqube-iso5055-v0.md`, `sonar-metrics-v0.json`, `sonar-issues-v0.json`.

| Indicateur (SonarCloud `v0-baseline`) | Valeur mesurée | Analyse |
| :--- | :---: | :--- |
| Lignes de code (NLOC) / Fichiers | **6 193 NLOC** / 50 fichiers | Base Full Stack C# + Angular |
| Défauts totaux (`issues`) | **44** | 22 Code Smells + 21 Bugs HTML (Raja) + 1 Vulnérabilité (Youssef) |
| Code Smells (Maintenabilité) | **22** *(13 Majeurs, 1 Mineur, 8 Info)* | Les 13 Majeurs concentrent **65 min / 67 min** (97 %) de la dette |
| Dette technique / Note Maintenabilité | **67 min** / **Note A** (ratio 0,0 %) | Note A globale, mais 13 défauts majeurs à éliminer |
| Duplication globale | **0,0 %** | Conforme (< 3 %) |
| Couverture de tests | **0,0 %** | Aucun test backend en `v0` |

**Détail des 13 Code Smells majeurs identifiés (`sonar-issues-v0.json`) :**
- **1 défaut C# (`csharpsquid:S6966`) :** `FixIt.API/Program.cs` (ligne 87) — appel synchrone `app.Run();` au lieu de `await app.RunAsync();`.
- **12 défauts HTML (`Web:S6853`) :** 5 `<label>` non reliés dans `fixit-frontend/src/app/pages/utilisateurs/utilisateurs.html` et 7 `<label>` non reliés dans `fixit-frontend/src/app/pages/detail-signalement/detail-signalement.html`.

### 2.1.3 Diagnostic du point chaud backend : `SignalementsController.cs`
En croisant SonarCloud (`sonarqube-iso5055-v0.md`) et les mesures Lizard/Roslyn (`metriques-oo-v0.md`) :
- **Volume :** **650 lignes brutes** (516 NLOC = 1/3 du backend C#).
- **Complexité cognitive SonarCloud :** **103 / 168** (**61,3 %** de tout le backend C# dans une seule classe).
- **Complexité cyclomatique Lizard (`CCN`) :** 4 méthodes au-dessus du seuil 10 — `ChangerStatut` (**CCN 16**), `GetSignalements` (**CCN 15**, 7 paramètres), `AffecterTechnicien` (**CCN 13**), `AjouterCommentaire` (**CCN 12**), plus `GetStatistiques` (**CCN 11** Roslyn).
- **Couplage & maintenabilité Roslyn :** **CBO = 55** (le plus élevé de l'API), Indice de Maintenabilité **MI = 50** (le plus bas des contrôleurs), **30 appels directs** à `FixItDbContext`, **7 blocs dupliqués** de création de `Notification`.

### 2.1.4 Métriques DORA `v0` (PR #8)
Source : `docs/mesures/v0/dora-v0.md` et `git-log-v0.txt`.
- En `v0`, sans pipeline CI, le délai de détection des défauts de qualité s'élevait à **7 jours et 15 heures** (entre les premiers commits et le premier audit statique manuel).

---

## 2.2 Partie Takoua — Mesures `v0` : Performance, accessibilité, bundle et satisfaction

### 2.2.1 Mesures Lighthouse

L'état initial de l'application a été évalué avec Lighthouse 13.7.0, sur six pages, en profil mobile. Pour chaque page, trois exécutions ont été réalisées et la médiane a été retenue.

Les résultats montrent des scores Performance compris entre 77 et 90. Le dashboard obtient le score le plus faible (77), suivi de la page de détail d'un signalement (79). Le score minimal d'accessibilité est de 81, tandis que les bonnes pratiques atteignent 100 sur les six pages.

Le LCP maximal est de 2,0 secondes, inférieur au seuil fixé à 2,5 secondes. En revanche, le TBT médian atteint 1 076 ms sur le dashboard, dépassant nettement l'objectif de 200 ms. Le principal problème initial concerne donc le blocage du fil principal plutôt que l'affichage du contenu principal.

Les audits d'accessibilité ont notamment relevé des problèmes de contraste sur les six pages, des repères `<main>` manquants sur quatre pages, une liste déroulante sans étiquette sur le dashboard et un ordre des titres à corriger sur la page d'accueil.

### 2.2.2 Taille initiale du bundle

La compilation initiale de production (`npm run build`) donne un bundle initial de **440,53 kB brut**, soit une taille estimée de **108,19 kB transférés**. Le JavaScript principal représente 405,94 kB et les polyfills 34,59 kB.

Cette valeur constitue la référence pour évaluer les optimisations ultérieures du chargement frontend.

### 2.2.3 Satisfaction — questionnaire SUS

La satisfaction initiale a été évaluée à l'aide du questionnaire standard System Usability Scale (SUS), auprès de 19 répondants.

Le calcul suit la méthode standard : pour les questions impaires, la contribution correspond à la réponse moins un ; pour les questions paires, elle correspond à cinq moins la réponse. La somme des contributions est multipliée par 2,5, puis les scores individuels sont moyennés.

Le score SUS moyen obtenu est de **60,4/100**, inférieur à la valeur de référence de 68. Ce résultat met en évidence une utilisabilité perfectible et justifie les actions d'amélioration portant notamment sur la facilité d'utilisation, la lisibilité et la perception de rapidité.

### 2.2.4 Synthèse et limites

Ces mesures constituent l'état de référence `v0` avant les corrections. Elles permettent de comparer les résultats après amélioration, en conservant autant que possible les mêmes outils et conditions de mesure.

Les mesures Lighthouse ont été réalisées sur un poste Windows personnel, sans contrôle des autres programmes exécutés en arrière-plan. Le questionnaire SUS repose sur un échantillon de 19 répondants ; ses résultats donnent une indication de la satisfaction, sans prétendre représenter l'ensemble des futurs utilisateurs.

**Sources :**
- `docs/mesures/v0/lighthouse-v0.md`
- `docs/mesures/v0/bundle-v0.txt`
- `docs/questionnaire/calcul-sus.md`

---

## 2.3 Partie Raja — Mesures `v0` Métriques OO (Lizard / Roslyn) & Tests
<!-- À compléter par Raja -->
*À compléter par Raja (`docs/mesures/v0/metriques-oo-v0.md`, `tests-v0.md`).*

---

## 2.4 Partie Youssef — Mesures `v0` Sécurité (Gitleaks, Trivy, Semgrep)
<!-- À compléter par Youssef -->
*À compléter par Youssef (`docs/mesures/v0/securite/securite-v0.md`, `scripts/mesure-securite/`).*

---

# 3. Phase 3 – Analyze (Analyser)

## 3.1 Partie Nour Khemissi — Analyse des causes racines & Plan d'action (PR #20)

Méthodologie appliquée : chaque cause retenue a été **vérifiée directement dans le code source, les dossiers et les mesures `v0`** (aucune cause non prouvée retenue ; l'absence de Pull Requests en `v0` n'a pas été considérée comme un défaut car l'application initiale a été développée individuellement ; les catégories ont été adaptées aux 3 axes réellement observés au lieu d'un découpage 5M artificiel).

### 3.1.1 Ishikawa n°1 — Manque de modularité du backend (`SignalementsController.cs`)
![Diagramme d'Ishikawa 1 – Modularité du backend](../analyse/ishikawa-1-modularite-backend.png)

**Causes confirmées dans le code (`v0-baseline`) :**
- **Code backend :** 6 responsabilités regroupées dans `SignalementsController.cs` (CRUD, filtres, statistiques, transitions de statut, commentaires, notifications) ; absence de `SignalementService.cs` et `NotificationService.cs` (`FixIt.API/Services/` ne contenait que `AuthService.cs`) ; couplage direct à la base de données (30 appels `_context`) et aux notifications (7 blocs répétés) ; méthodes longues et complexes (CCN 12 à 16, jusqu'à 7 paramètres) ; répétition de requêtes `.Include(...)` (4×) et helpers privés dans le contrôleur.
- **Mesure et outils :** absence d'analyse statique automatisée et de règles de seuil de complexité en `v0` ; absence de projet de tests unitaires backend (0 % couverture).
- **Processus :** la règle d'architecture `Controller / Service` était pourtant documentée dans `DOCUMENTATION_PROJET.md` (§ 9, ligne 186), mais non appliquée ni vérifiée pour la gestion des signalements.

### 3.1.2 Ishikawa n°3 — Défauts de modifiabilité (13 Code Smells majeurs)
![Diagramme d'Ishikawa 3 – Modifiabilité](../analyse/ishikawa-3-modifiabilite.png)

### 3.1.3 Ishikawa n°4 — Efficience en usage (35 % d'aide ou d'échec)
![Diagramme d'Ishikawa 4 – Efficience](../analyse/ishikawa-4-efficience.png)

### 3.1.4 Plan d'action priorisé (`docs/analyse/plan-action-nour.md`)

| Défaut prioritaire | Axe Qualité | Action retenue | Critère de succès |
| :--- | :--- | :--- | :--- |
| `SignalementsController.cs` monolithique (650 lignes, CCN 16) | **Modularité** (`I4`) | Extraire `SignalementService.cs` et `NotificationService.cs`, alléger le contrôleur, ajouter des tests unitaires (`I14`) | Contrôleur ≤ 350 lignes, 0 appel `_context`, CCN < 10, tests verts |
| 13 Code Smells majeurs (65 min / 67 min de dette) | **Modifiabilité** (`I4`) | Passer `app.Run()` en `await app.RunAsync()` (`Program.cs`) et relier les 12 `<label>` (`for`/`id`) | 0 Code Smell majeur, dette réduite de 67 min → 2 min |
| 35 % de tâches avec aide/échec en `v0` | **Efficience** | Coordonner la remesure sur le staging après corrections d'accessibilité/libellés/performance de l'équipe | Baisse mesurée en Phase 5 (`C6`) |

**Hors périmètre assumé :** la duplication CSS a été laissée à Takoua (PR #16) pour éviter tout conflit Git ; les 21 bugs HTML (Fiabilité) et la vulnérabilité `appsettings.json` (Sécurité) relèvent de Raja et Youssef ; les 8 alertes `INFO` `CA1862` (`.ToLower()`) sont conservées volontairement pour préserver la traduction SQL EF Core / PostgreSQL.

---

## 3.2 Partie Takoua — Analyse Performance & Satisfaction

### 3.2.1 Analyse des causes — Diagramme d'Ishikawa n°2

L'analyse de la performance et de l'expérience utilisateur met en évidence plusieurs difficultés affectant la fluidité et l'accessibilité de l'interface FixIt.

Le questionnaire initial révèle une vitesse perçue moyenne de **2,53/5**. Seulement **26 % des répondants (5 sur 19)** considèrent l'application comme rapide. Les mesures Lighthouse réalisées sur six pages confirment certaines difficultés techniques : les scores Performance varient de **77 à 90**, tandis que le Total Blocking Time (TBT) atteint **1 076 ms** sur le tableau de bord.

Le diagramme d'Ishikawa n°2 regroupe les causes potentielles en plusieurs familles :

- **Code frontend :** duplication des styles CSS, organisation perfectible des feuilles de style et problèmes de structure HTML ou de contraste.
- **Mesures et outils :** absence de mesures de référence et de contrôles automatisés suffisamment intégrés au processus de développement.
- **Processus :** manque de vérifications systématiques de l'accessibilité et de la qualité frontend lors des revues.
- **Organisation :** conventions frontend et priorisation des corrections à renforcer.
- **Environnement :** nécessité de disposer de conditions de mesure reproductibles et d'un environnement de staging pour valider les améliorations.

La cause racine retenue est le manque de garde-fous systématiques permettant de prévenir et de détecter la dette frontend avant son intégration. Cette analyse oriente les actions vers le refactoring, l'amélioration de l'accessibilité et l'automatisation des contrôles.

![Diagramme d'Ishikawa n°2 — Frontend](../analyse/ishikawa-2-frontend.png)

### 3.2.2 Plan d'action — Performance et Satisfaction

À partir des constats et des causes identifiées, le plan d'action A6 définit quatre axes d'amélioration :

| Problème identifié | Indicateur de référence | Action retenue |
|---|---|---|
| Accessibilité insuffisante | Scores Lighthouse Accessibilité : 81 à 93 selon les pages, avec des problèmes de contraste et de libellés | Corriger les contrastes, les repères HTML et les libellés des contrôles |
| Interface moins fluide sur certaines pages | TBT du tableau de bord : 1 076 ms en v0 | Optimiser le chargement frontend et réduire le travail bloquant |
| Satisfaction utilisateur insuffisante | SUS : 60,4/100 ; lisibilité : 2,63/5 | Améliorer l'expérience de navigation et réévaluer la satisfaction avec le même questionnaire |
| Variabilité des mesures | Trois exécutions Lighthouse par page | Répéter les mesures dans les mêmes conditions et retenir la médiane |

Les objectifs associés sont définis dans le contrat qualité : Performance Lighthouse d'au moins 80, Accessibilité d'au moins 90, TBT inférieur ou égal à 400 ms (avec une ambition de 200 ms), SUS d'au moins 68/100 et lisibilité moyenne d'au moins 3,30/5.

Le plan d'action précise également les indicateurs de vérification, les causes retenues, les actions correctives et la responsabilité de Takoua. Les objectifs ne sont considérés comme atteints qu'après vérification par les mesures finales.

**Documents de référence :** `docs/analyse/ishikawa-2-frontend.png`, `docs/analyse/plan-action-takoua.md` et `docs/contrat-qualite.md`.
---

## 3.3 Partie Raja — Analyse Fiabilité & Efficacité
<!-- À compléter par Raja -->
*À compléter par Raja.*

---

## 3.4 Partie Youssef — Analyse Sécurité & Risque
<!-- À compléter par Youssef -->
*À compléter par Youssef.*

---

# 4. Phase 4 – Improve (Améliorer)

## 4.1 Partie Nour Khemissi — CI (`I3`), Corrections Code (`I4`), Tests (`I14`), Revues (`I16`) & IA (`I19`)

### 4.1.1 Pipeline d'Intégration Continue (`I3` — PR #9)
Le workflow [`.github/workflows/ci.yml`](../../.github/workflows/ci.yml) exécute automatiquement **4 stages** sur chaque `push` et `pull_request` vers `develop` et `main` :
1. **Stage 1 – Build :** restauration et compilation du backend `.NET 10` (`FixIt.API`) et du frontend `Angular 20` (`fixit-frontend`).
2. **Stage 2 – Tests automatisés & Couverture :** détection automatique des projets `*Test*.csproj`, exécution de `dotnet test` avec collecte OpenCover (`Coverlet`), et publication de l'artefact `test-coverage-reports`.
3. **Stage 3 – Analyse statique SonarCloud (ISO 5055) :** exécution de `dotnet-sonarscanner` couvrant C#, TypeScript, HTML et CSS, avec transmission du rapport de couverture Coverlet.
4. **Stage 4 – Publication des artefacts :** `dotnet publish` (`fixit-api-release`) et `npm run build` (`fixit-frontend-dist`).

→ Le délai de détection des défauts chute de **7 jours 15 heures (`v0`) à moins de 2 minutes**.

---

### 4.1.2 Correction des 13 Code Smells majeurs (`I4` Modifiabilité — PR #21, commit `165b421`)
- **`FixIt.API/Program.cs` (ligne 87) :** remplacement de `app.Run();` par `await app.RunAsync();` (correction `csharpsquid:S6966`).
- **`fixit-frontend/src/app/pages/utilisateurs/utilisateurs.html` (lignes 104–130) :** liaison `for` / `id` ajoutée sur les **5 champs** du formulaire de création de compte (`user-nom-complet`, `user-email`, `user-mot-de-passe`, `user-role`, `user-specialite`) (5 × `Web:S6853`).
- **`fixit-frontend/src/app/pages/detail-signalement/detail-signalement.html` (lignes 150–316) :** liaison `for` / `id` ajoutée sur les **7 champs** d'édition, affectation et résolution (`edit-titre`, `edit-categorie`, `edit-priorite`, `edit-description`, `assign-technicien`, `detail-statut`, `detail-note-resolution`) (7 × `Web:S6853`).
- **Vérification :** `dotnet build` (**0 erreur, 0 avertissement**), `npm run build` (**0 erreur**, 7,1 s), 4 stages CI verts ✅. *(Note : la PR #21 ayant été fusionnée avant la PR #22 de tests de Raja, SonarCloud a affiché temporairement `0.0% Coverage` sur `Program.cs` L87 tout en confirmant **0 nouveau défaut**.)*

---

### 4.1.3 Refactoring modulaire du backend (`I4` Modularité) & Tests unitaires (`I14`) — PR #29 (commits `df80db1`, `9d913b2`)

**Architecture mise en place dans `FixIt.API/Services/` :**
1. **`NotificationService.cs` (nouveau, 116 lignes) :** centralise toute la création de notifications en 4 méthodes métier (`NotifierCreationAsync`, `NotifierChangementStatut`, `NotifierAffectation`, `NotifierCommentaire`) s'appuyant sur une unique méthode privée `Ajouter(...)` — éliminant les 7 blocs dupliqués.
2. **`SignalementResultat.cs` (nouveau, 42 lignes) :** définit `TypeErreurService`, les records `UtilisateurConnecte` et `SignalementFiltre` (regroupant les 7 filtres de recherche), et `ServiceResult<T>` afin de découpler totalement la logique métier des codes HTTP.
3. **`SignalementService.cs` (nouveau, 409 lignes) :** regroupe toute la logique métier et les requêtes EF Core découpées en petites méthodes spécialisées sous **CCN 10** (`AppliquerFiltreRole`, `AppliquerFiltreRecherche`, `AppliquerFiltresChamps`, `AppliquerFiltreDate`, `ConstruireCompteursStatuts`, `CalculerRepartition`, `CalculerEvolution7Jours`, `AppliquerReglesRoleStatut`, `AppliquerAffectationAsync`, `ChargerSignalementAvecActeursAsync`), avec `NormaliserCategorie`, `NormaliserPriorite` et `NormaliserStatut` exposées en `public static`.
4. **`SignalementsController.cs` (allégé : 650 → 135 lignes) :** **0 appel direct** à `FixItDbContext` (contre 30 avant), injection de `SignalementService`, conservation à 100 % des 9 routes HTTP (y compris `/affecter` et `/assign`) et des réponses JSON via `ConvertirErreur<T>`.
5. **`Program.cs` (lignes 20–21) :** enregistrement `AddScoped<NotificationService>()` et `AddScoped<SignalementService>()`.

![Dossier FixIt.API/Services après refactoring (PR #29)](captures/services-apres-refactoring.jpg)

**Résolution du conflit Git avec la PR #26 de Raja (commit `9d913b2`) :**
Lors de la PR #29, Raja venait de fusionner sa PR #26 (`/health` + `I5`). La fusion de `origin/develop` a été réalisée proprement en conservant **100 %** du travail de Raja (`AspNetCore.HealthChecks.NpgSql`, `MapHealthChecks("/health")`, `docs/IA.md`) et la version modulaire de 135 lignes de `SignalementsController.cs`.

**Tests de non-régression & tests unitaires de Nour (`I14`) :**
- Adaptation d'une ligne dans `FixIt.API.Tests/JeuDeDonnees.cs` (injection de `SignalementService` dans `CreerControleur`) : les **104 / 104 tests** de non-régression de Raja passent immédiatement au vert ✅.
- Création de **`FixIt.API.Tests/SignalementServiceTests.cs`** (83 lignes) : **5 méthodes de tests / 13 cas vérifiés** couvrant isolément les 3 nouvelles briques (`NormaliserCategorie`, `NormaliserPriorite`, `NormaliserStatut`, `NotificationService.NotifierChangementStatut`, `ServiceResult.Introuvable`).
- **Résultat local (`dotnet test`) :** **`117 / 117 réussis (0 échec)` en 0,8 s** ✅.
- **Verdict CI & SonarCloud sur la PR #29 :** **5 checks passed**, **`✅ Quality Gate passed`**, **`96,1 % Coverage on New Code`**, **`0,0 % Duplication`**, **`0 Security Hotspots`**.

![Verdict SonarCloud PR #29 – Quality Gate passed, 96.1% Coverage](captures/pr29-sonarcloud-passed.png)

---

### 4.1.4 Gouvernance d'équipe : Déclaration IA (`I19` — PR #31) & Revues de code (`I16`)
- **`docs/IA.md` (PR #31) :** ajout de la section `## Nour — M10, I3, A5/A6, I4, I14` documentant l'outil utilisé, les tâches appuyées, les éléments conservés/modifiés/rejetés, l'analyse critique et les vérifications.
- **Revues de Pull Requests (`I16`) :** relecture et commentaires techniques postés sur la **PR #28** de Raja (tests d'intégration `Integration/` avec PostgreSQL/Testcontainers) et sur la **PR #16** de Takoua (variables CSS dans `styles.css`).

---

## 4.2 Partie Takoua — Améliorations Frontend (Performance, Accessibilité, CSS) & IaC

### 4.2.1 Optimisation du chargement et réduction du bundle

Une première amélioration a consisté à mettre en place le chargement différé (*lazy loading*) des pages Angular à l'aide de `loadComponent` et des imports dynamiques dans `app.routes.ts`.

Cette modification réduit le poids du JavaScript chargé initialement : le bundle passe de **440,53 kB en v0 à 297,77 kB après amélioration**, soit une réduction d'environ **32,4 %**. Le volume transféré passe de 108,19 kB à 84,23 kB, soit une baisse d'environ 22,1 %.

Les pages principales sont ainsi chargées à la demande, notamment le tableau de bord, les détails des signalements et la gestion des utilisateurs.

### 4.2.2 Corrections d'accessibilité

Plusieurs corrections ont été apportées aux pages frontend afin d'améliorer leur structure sémantique et de faciliter leur utilisation par les technologies d'assistance :

- Ajout et correction des repères HTML, notamment les éléments `main` et `nav`.
- Association des champs de formulaire à leurs libellés avec `label`, `for` et `id`.
- Ajout d'attributs `aria-label` aux champs de recherche, filtres et contrôles qui ne disposaient pas d'un nom accessible.
- Amélioration des boutons de notification et des éléments interactifs du tableau de bord.
- Correction de problèmes de contraste et de structure des titres.

Ces corrections concernent notamment les pages d'accueil, de connexion, d'inscription, du tableau de bord, de création et de détail des signalements ainsi que la gestion des utilisateurs.

### 4.2.3 Mutualisation des styles CSS

Les couleurs communes ont été centralisées dans des variables CSS définies dans `styles.css`. Cette organisation évite de redéfinir les mêmes couleurs dans plusieurs feuilles de style et facilite leur maintenance et leur évolution.

### 4.2.4 Vérification des améliorations par Lighthouse

Une nouvelle campagne Lighthouse a été réalisée le 26 décembre 2026 sur les six pages du périmètre initial. Elle utilise Lighthouse 13.7, Chrome 159, Node.js 26.14 et un profil mobile. Les valeurs présentées correspondent à la médiane de trois exécutions par page.

| Indicateur | v0 | Après améliorations | Objectif contractuel |
|---|---:|---:|---:|
| Performance minimale | 77 | 96 | ≥ 80 |
| Accessibilité minimale | 81 | 93 | ≥ 90 |
| Bonnes pratiques minimales | 100 | 100 | ≥ 90 |
| LCP maximal | 2,0 s | 1,7 s | ≤ 2,5 s |
| TBT maximal | 1 076 ms | 222 ms | ≤ 400 ms |
| Bundle initial | 440,53 kB | 297,77 kB | ≤ 445 kB |

Les six pages respectent les seuils contractuels de Performance, d'Accessibilité et de Bonnes pratiques. Le LCP maximal est également inférieur à la limite fixée. Le TBT maximal du tableau de bord est de 222 ms : il respecte le seuil contractuel de 400 ms, mais dépasse encore l'ambition de 200 ms.

Ces résultats montrent une amélioration mesurée du frontend. Toutefois, la comparaison entre les campagnes doit être interprétée avec prudence, car les versions de Chrome diffèrent et les mesures ont été réalisées localement. La dernière modification de `dashboard.ts` relative au calcul des statistiques n'était pas encore intégrée au commit `8883106` indiqué dans le rapport.

### 4.2.5 Infrastructure as Code — État de la contribution I13

Le dépôt dispose d'une infrastructure Docker permettant de démarrer l'API FixIt et sa base de données PostgreSQL :

- `Dockerfile` définit une image multi-stage pour construire et exécuter l'API .NET dans un conteneur non privilégié.
- `compose.yaml` définit les services PostgreSQL et API, les variables d'environnement, le volume persistant et les contrôles de santé.
- `compose.override.yaml` configure l'environnement de développement local.
- `compose.staging.yaml` prévoit la configuration du déploiement de staging à partir de l'image publiée sur GitHub Container Registry (GHCR).
- `.dockerignore` et `.env.example` facilitent respectivement la construction de l'image et la configuration des variables d'environnement.

Le dossier `infra/` existe également, mais contient uniquement `infra/analyse/Dockerfile`, utilisé pour l'environnement d'analyse.

**Validation technique réalisée le 26 décembre 2026 :**
- `docker compose config -q` : configuration validée.
- `docker compose build` : construction de l'image API réussie.
- `docker compose up -d` : démarrage des deux services réussi.
- `docker compose ps` : API et PostgreSQL signalés comme `healthy`.
- Requête `http://localhost:8080/health` : réponse HTTP 200 avec le contenu `Healthy`.

La contribution I13 dispose donc d'une infrastructure Docker fonctionnelle et testée localement. La reconstruction sur une machine vierge et la validation d'un déploiement réel en staging restent à effectuer. Les fichiers d'infrastructure sont présentés comme une réalisation collective et ne sont pas attribués exclusivement à Takoua.

**Documents et éléments de référence :** `Dockerfile`, `.dockerignore`, `.env.example`, `compose.yaml`, `compose.override.yaml`, `compose.staging.yaml`, `infra/analyse/Dockerfile` et `README.md`.
---

## 4.3 Partie Raja — Tests automatisés (`I2`, `I14`, `I15`), `/health` (`I6`) & Documentation BDD (`I17`)
<!-- À compléter par Raja -->
*À compléter par Raja (PR #22, PR #26, PR #27, PR #28, PR #30).*

---

## 4.4 Partie Youssef — Sécurité, Conteneurisation (Docker) & DevSecOps
<!-- À compléter par Youssef -->
*À compléter par Youssef (corrections secrets, Dockerfile / docker-compose, pipeline DevSecOps).*

---

# 5. Phase 5 – Control (Contrôler)

## 5.1 Partie Nour Khemissi — Quality Gate bloquant (`C1`), Documentation (`C8`) & Tableau comparatif

### 5.1.1 Configuration du Quality Gate bloquant (`C1` — PR #32 + GitHub Settings)
Pour pérenniser la qualité acquise en Phase 4 et empêcher toute régression future :
1. **Règle SonarCloud (`Sonar way`) :** le plan gratuit de SonarCloud n'autorisant pas l'assignation d'un Quality Gate personnalisé (option payante), le projet conserve le Quality Gate officiel **`Sonar way`** — qui impose **Note A** (Maintenabilité, Fiabilité, Sécurité), **duplication < 3 %** et **couverture sur le nouveau code ≥ 80 %** (encore plus exigeant que le seuil de 60 % du contrat qualité).
2. **Durcissement du pipeline CI (PR #32, commit `1b62a1a`) :**
   - Ajout de `/d:sonar.coverage.exclusions="**/Program.cs,**/Data/DbSeeder.cs,**/Migrations/**"` dans `.github/workflows/ci.yml` et `scripts/mesure-sonar.sh` (aligné avec `docs/contrat-qualite.md` § 3.1).
   - Activation de `/d:sonar.qualitygate.wait=true` afin que le stage 3 attende réellement le verdict SonarCloud et échoue en cas de `Quality Gate failed`.
3. **Verrouillage GitHub (*Branch protection rules*) :** création de **2 règles de protection** sur **`develop`** et **`main`** exigeant :
   - *Require a pull request before merging* (aucun push direct autorisé),
   - *Require status checks to pass before merging* avec **4 contrôles obligatoires (`Required`)** : `1. Build (Backend .NET 10 & Frontend Angular 20)`, `2. Tests automatisés & Couverture`, `3. Analyse statique SonarCloud (ISO 5055)` et `SonarCloud Code Analysis`.

![Configuration des 4 contrôles obligatoires dans GitHub Settings](captures/c1-branch-protection-checks.png)

![Règles de protection actives sur develop et main](captures/c1-branch-protection-develop-main.png)

**Validation en direct sur la PR #32 :** lors de l'ouverture de la PR #32, GitHub a affiché les **4 badges `Required`** et verrouillé le Merge jusqu'à la réussite des **5 vérifications (`All checks have passed`)** :

![Preuve live PR #32 – 4 badges Required validés](captures/c1-pr32-required-checks-passed.png)

### 5.1.2 Mise à jour de `README.md` (`C8` — PR #33)
Ajout de la section *« Intégration Continue (CI) & Quality Gate »* dans `README.md` documentant les 4 stages CI, les 4 contrôles `Required`, le lien vers SonarCloud et les commandes locales (`dotnet test`, `scripts/mesure-sonar.sh`).

### 5.1.3 Tableau comparatif Avant (`v0`) → Après (`v1`) — Périmètre Nour

| Indicateur (Maintenabilité, Efficience & CI/DORA) | Avant (`v0-baseline`) | Après (PR #21, #29, #32) | Cible contrat qualité | Statut |
| :--- | :---: | :---: | :---: | :---: |
| Taille de `SignalementsController.cs` | **650 lignes** (516 NLOC) | **135 lignes** | ≤ 350 lignes | ✅ Atteint |
| Appels directs `_context` dans le Controller | **30** | **0** | Séparation Controller / Service | ✅ Atteint |
| Services métier dans `FixIt.API/Services/` | 1 (`AuthService`) | **4** (+ `SignalementService`, `NotificationService`, `SignalementResultat`) | Couche Services dédiée | ✅ Atteint |
| Blocs `new Notification` dupliqués | **7** | **1** (`NotificationService.Ajouter`) | Élimination duplication | ✅ Atteint |
| Complexité cyclomatique max (`SignalementsController`) | **CCN 16** (4 méthodes ≥ 10) | **CCN < 10** partout | CCN ≤ 10 / Cognitive ≤ 15 | ✅ Atteint |
| Code Smells majeurs SonarCloud | **13** (65 min / 67 min) | **0** *(corrigés en PR #21)* | 0 nouveau majeur/critique | ✅ Atteint |
| Couverture sur le nouveau code (PR #29) | **0,0 %** | **96,1 %** (`117/117` tests) | ≥ 60 % (contrat) / ≥ 80 % (`Sonar way`) | ✅ Atteint |
| Duplication sur le nouveau code | 0,0 % | **0,0 %** | < 3 % | ✅ Atteint |
| Délai de détection qualité (DORA) | **7 j 15 h** | **< 2 min** (CI automatique) | < 5 min | ✅ Atteint |
| Quality Gate bloquant sur `develop` & `main` | Absent | **Actif** (4 checks `Required`) | Bloquant avant Merge | ✅ Atteint |
| Score global SonarCloud sur `main` (`v1-final`, `C5`) | 44 issues / Note A / 0 % cov. | *[À actualiser après merge `develop → main` + `mesure-sonar.sh v1-final v1`]* | Note A, 0 majeur, cov. ≥ 60 % | ⏳ En attente `v1-final` |
| Remesure Efficience sur staging (`C6`) | 35 % aide/échec (`n = 19`) | *[À actualiser après déploiement staging]* | Baisse significative | ⏳ En attente staging |

---

## 5.2 Partie Takoua — Mesures `v1` Performance / SUS & Contrôle

### 5.2.1 Protocole de contrôle

Après les améliorations frontend, une nouvelle campagne Lighthouse a été réalisée le 26 décembre 2026 sur les six pages du périmètre initial : accueil, connexion, inscription, tableau de bord, nouveau signalement et détail d'un signalement.

La campagne utilise Lighthouse 13.7.0, Chrome 159, Node.js 26.14 et un profil mobile. Chaque page a fait l'objet de trois exécutions et les résultats présentés correspondent à la médiane.

La mesure a été réalisée localement sur Windows 11 à l'adresse `http://localhost:4200`. Elle porte sur la version de travail contenant les dernières modifications frontend, y compris l'optimisation du calcul des statistiques du tableau de bord. Le commit `8883106` affiché dans le rapport ne contient pas encore cette dernière modification.

### 5.2.2 Résultats de performance et d'accessibilité

| Indicateur | État initial v0 | Après améliorations | Objectif contractuel | Résultat |
|---|---:|---:|---:|---|
| Performance minimale | 77 | 96 | ≥ 80 | Atteint |
| Accessibilité minimale | 81 | 93 | ≥ 90 | Atteint |
| Bonnes pratiques minimales | 100 | 100 | ≥ 90 | Atteint |
| LCP maximal | 2,0 s | 1,7 s | ≤ 2,5 s | Atteint |
| TBT médian maximal | 1 076 ms | 222 ms | ≤ 400 ms | Atteint |
| Bundle initial | 440,53 kB | 297,77 kB | ≤ 445 kB | Atteint |

Le bundle initial a diminué d'environ 32,4 %, passant de 440,53 kB à 297,77 kB. Cette réduction est principalement liée au chargement différé des pages Angular. Le volume transféré estimé est passé de 108,19 kB à 84,23 kB.

Les six pages respectent les seuils contractuels de performance, d'accessibilité et de bonnes pratiques. Le TBT maximal est de 222 ms sur le tableau de bord : il respecte le seuil contractuel de 400 ms, mais reste supérieur à l'objectif ambitieux de 200 ms.

### 5.2.3 Interprétation et limites de comparaison

Les mesures intermédiaires ont permis de distinguer les gains réels des variations liées à l'environnement d'exécution. La campagne `v0-controle`, réalisée sur la même construction que `v0-baseline`, a notamment mis en évidence une variabilité pouvant atteindre 11 points de Performance et 426 ms de TBT sur une même page et un même code.

La réduction du bundle constitue un gain mesuré. En revanche, les variations des scores Lighthouse ne peuvent pas être attribuées uniquement aux modifications frontend, car les campagnes ont été exécutées à des dates différentes et la dernière utilise Chrome 159, contre Chrome 158 pour les campagnes précédentes.

Le TBT du tableau de bord est passé de 240 ms lors de la campagne `apres-accessibilite` à 222 ms après la simplification du calcul des statistiques. Cette évolution est observée, mais ne démontre pas à elle seule un lien de causalité.

### 5.2.4 Contrôle de la satisfaction utilisateur (SUS)

L'évaluation initiale de la satisfaction a donné un score SUS moyen de **60,4/100**, calculé selon la méthode standard à partir de 19 répondants. Ce résultat est inférieur à la valeur de référence de 68/100.

Aucune nouvelle collecte SUS après amélioration n'est encore disponible. La mesure finale devra être effectuée sur l'environnement de staging, avec le même questionnaire SUS et un échantillon d'au moins cinq répondants, conformément au protocole défini dans le contrat qualité.

Les résultats finaux devront permettre de comparer le score SUS initial au score après amélioration et de vérifier l'atteinte de la cible de 68/100. En l'absence de cette collecte, l'évolution de la satisfaction ne peut pas encore être conclue.

### 5.2.5 État des actions de contrôle

| Action | État | Justification |
|---|---|---|
| M7 — Mesures Lighthouse frontend | Réalisée | Campagne après amélioration disponible sur six pages |
| M11 — Documentation des mesures | Partiellement réalisée | Résultats v0 et après amélioration documentés ; contrôle SUS final en attente |
| C5 — Comparaison avant/après | Partiellement réalisée | Mesures disponibles, mais versions de Chrome différentes |
| C6 — Mesure SUS sur staging | En attente | Nouvelle collecte auprès d'au moins cinq répondants non réalisée |
| C7 — Tableau de bord avant/après | Réalisée | Tableau de bord consolidé créé et référencé dans le rapport |
| C3 — Seuils Lighthouse bloquants dans la CI | Non réalisée | Les seuils sont documentés dans le script de mesure, mais aucun contrôle bloquant Lighthouse n'a été identifié dans les workflows ou scripts examinés |
| I13 — Infrastructure as Code (Docker) | Partiellement réalisée | Configuration, build, démarrage des conteneurs et endpoint `/health` validés en local ; déploiement staging persistant, rollback et reproductibilité sur machine propre restent à valider |

**Tableau de bord consolidé :** [Consulter le tableau de bord qualité](../tableau-de-bord.md).

**Bilan :** les indicateurs techniques du frontend respectent les seuils contractuels après amélioration. La satisfaction utilisateur et la validation complète du contrôle sur staging restent à réaliser.
---

## 5.3 Partie Raja — Mesures `v1` Fiabilité / Efficacité & Supervision
<!-- À compléter par Raja -->
*À compléter par Raja.*

---

## 5.4 Partie Youssef — Mesures `v1` Sécurité / Risque & DevSecOps
<!-- À compléter par Youssef -->
*À compléter par Youssef.*

---

# 6. Bilan global & Conclusion

## 6.1 Synthèse Nour Khemissi
L'application structurée de la démarche DMAIC sur l'axe **Maintenabilité** et sur la chaîne **CI / Quality Gate** a transformé un backend monolithique non testé en une architecture modulaire, testée et protégée automatiquement :
- **Sur le code :** les 13 Code Smells majeurs ont été éliminés (PR #21) et `SignalementsController.cs` a été réduit de **650 à 135 lignes** (0 accès direct à la base de données) grâce à l'extraction de `SignalementService.cs` et `NotificationService.cs`, validée par **117 / 117 tests réussis** et **96,1 % de couverture sur le nouveau code** (PR #29).
- **Sur le processus DevOps :** le pipeline CI en 4 étapes (PR #9) combiné au **Quality Gate bloquant (`C1`)** actif sur `develop` et `main` (PR #32) réduit le délai de détection de **7 jours 15 heures à moins de 2 minutes** et garantit durablement qu'aucune régression de compilation, de test ou de qualité ne pourra plus être fusionnée.

### 6.2 Synthèse — Contribution Takoua

Sur les axes **Efficacité de performance, Satisfaction et Infrastructure as Code (IaC)**, les améliorations apportées à FixIt ont permis d'améliorer les performances du frontend, son accessibilité et la reproductibilité de son environnement d'exécution.

- **Performance frontend :** le chargement initial du JavaScript a été réduit de **440,53 kB à 297,77 kB**, soit une diminution d'environ **32,4 %**, notamment grâce au lazy loading. Le score Lighthouse Performance est passé de **77 à 96**, tandis que le Total Blocking Time (TBT) est passé de **1 076 ms à 222 ms**.
- **Accessibilité :** les corrections sémantiques et ergonomiques, notamment l'ajout de repères de navigation, l'amélioration des libellés, des contrastes et de la hiérarchie des titres, ont permis de faire progresser le score Lighthouse Accessibility de **81 à 93**.
- **Industrialisation et IaC :** la configuration Docker Compose permet de lancer l'API et PostgreSQL avec une configuration externalisée, un volume persistant et des contrôles de santé. Le fonctionnement local a été vérifié avec des services opérationnels et une réponse HTTP 200 sur le endpoint `/health`.
- **Validation et mesure :** les **14 tests frontend** et les **133 tests backend** ont été exécutés avec succès. Les mesures Lighthouse ont été réalisées sur six pages, avec trois exécutions par page et l'utilisation des médianes pour limiter l'effet de la variabilité.

Certaines limites restent à prendre en compte : le seuil Lighthouse bloquant dans la CI n'est pas encore mis en place, la nouvelle collecte SUS auprès d'au moins cinq utilisateurs en staging reste à réaliser et la reconstruction sur une machine propre ainsi que le déploiement staging restent à valider.

## 6.3 Synthèse Raja & Youssef
<!-- À compléter par Raja et Youssef -->
