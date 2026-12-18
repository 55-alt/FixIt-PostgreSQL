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
<!-- À compléter par Takoua -->
*À compléter par Takoua (cibles Lighthouse, score SUS initial `60,4`, règles GitFlow / `CONTRIBUTING.md`).*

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

## 2.2 Partie Takoua — Mesures `v0` Performance (Lighthouse / Bundle) & SUS
<!-- À compléter par Takoua -->
*À compléter par Takoua (`docs/mesures/v0/lighthouse-v0.md`, `bundle-v0.txt`, `calcul-sus.md`).*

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
<!-- À compléter par Takoua -->
*À compléter par Takoua (`docs/analyse/ishikawa-2-frontend.png`, `docs/analyse/plan-action-takoua.md`).*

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
<!-- À compléter par Takoua -->
*À compléter par Takoua (PR #10 accessibilité, PR #14 lazy loading 440 → 297 kB, PR #16 variables CSS, IaC).*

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
<!-- À compléter par Takoua -->
*À compléter par Takoua.*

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

## 6.2 Synthèse Takoua, Raja & Youssef
<!-- À compléter par Takoua, Raja et Youssef -->
*À compléter collectivement lors de la relecture finale (`C9`–`C10`).*
