# Contrat de qualité : FixIt – Smart Problem Reporter

> **Statut :** en cours de rédaction. Sections Fiabilité et Efficacité rédigées par Raja ; Maintenabilité et Efficience par Nour ; Sécurité et Liberté vis-à-vis du risque  par Youssef ; Efficacité de performance et Satisfaction par Takoua.
> **Référentiel :** ISO/IEC 25010 et ISO/IEC 5055.
>> **Référence de mesure :** tag `v0-baseline` (commit `dde70f7`). Re-mesure sur le tag `v1-final`, avec les mêmes outils et les mêmes paramètres.


---

## 1. Périmètre et base de recueil

- Application : FixIt, Angular 20.3 + ASP.NET Core .NET 10 + EF Core / Npgsql + PostgreSQL 17.
- Taille de l'état zéro : environ 40 classes (28 C#, 12 TypeScript), 50 fichiers sources, environ 4 400 lignes de code métier.
- Questionnaire de recueil : 19 répondants, test guidé de l'application (3 tâches) suivi d'un formulaire. Profil : 16 étudiants, 2 enseignants ou administratifs, 1 ingénieur ; 11 répondants sur 19 déclarent une aisance numérique de 5/5 (échantillon probablement plus à l'aise que les utilisateurs réels).
- Les résultats bruts sont archivés dans `docs/questionnaire/`.

## 2. Caractéristiques retenues et responsables

| Caractéristique ISO/IEC 25010 | Responsable | Qualité à l'utilisation associée |
|---|---|---|
| **Maintenabilité** | **Nour** | **Efficience** |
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

**Choix et justification.** La maintenabilité est retenue pour trois raisons issues de l'audit de l'état zéro (`v0-baseline`) et du questionnaire (action A6) :

1. Le code métier backend est concentré dans un contrôleur volumineux (`FixIt.API/Controllers/SignalementsController.cs`, 650 lignes) qui cumule filtrage, calcul de statistiques, CRUD, affectation, commentaires et génération de notifications, ce qui rend chaque évolution coûteuse et sujette aux régressions.
2. Les feuilles de style du frontend Angular (`dashboard.css`, `detail-signalement.css`, `utilisateurs.css`) dupliquent les mêmes blocs structurels (barre latérale, en-tête, badges de priorité et de statut).
3. Aucun outil d'analyse statique ni aucun pipeline d'intégration continue ne contrôle le code à l'état zéro, laissant s'accumuler la dette technique (*Code Smells*) sans visibilité.

**Sous-caractéristiques retenues :** analysabilité, modifiabilité, modularité et réutilisabilité (non-duplication). La testabilité est évaluée de façon complémentaire via la couverture de tests suivie en Fiabilité (section 3.1).

| Sous-caractéristique | Mesure | Famille | Outil et commande | Valeur v0 | Seuil visé | Justification |
|---|---|---|---|---|---|---|
| Analysabilité | Ratio de dette technique (*Technical Debt Ratio*) et note de maintenabilité | ISO 5055 (Maintenabilité) | SonarCloud (`dotnet-sonarscanner` sur `FixIt.API` et `fixit-frontend`, voir `scripts/mesure-sonar.sh`) | **Rating A** (dette : 67 min ; ratio : 0,0 % ; 6 193 NLOC) | Rating **A** (ratio ≤ 5 %) | Garantit que l'effort estimé de remédiation reste maîtrisé par rapport à la taille du projet (action A6). |
| Modifiabilité | Nombre de *Code Smells* bloquants, critiques et majeurs (global et sur le nouveau code) | ISO 5055 (Maintenabilité) | SonarCloud (règles C# et TypeScript/HTML/CSS) | **22 Code Smells** (0 bloquant/critique, **13 majeurs**, 1 mineur, 8 info) + 21 Bugs majeurs (Fiabilité C) et 1 Vulnérabilité majeure (Sécurité C) | 0 bloquant/critique ; réduction ≥ 50 % des majeurs ; 0 nouveau *Code Smell* sur le nouveau code | Cible directement les points chauds identifiés en A5 pour guider le refactoring (I4). |
| Réutilisabilité | Densité de lignes dupliquées (*Duplicated Lines Density*) | ISO 5055 (Maintenabilité) | SonarCloud | **0,0 %** (0 bloc C#/TS ; limite : CSS 2 208 NLOC non couvert par CPD) | < 3 % (global et nouveau code) | Limite le copier-coller entre pages Angular et contrôleurs API, facilitant les corrections uniques. |
| Modularité | Taille des contrôleurs critiques et complexité cognitive par méthode | ISO 5055 (Maintenabilité) | SonarCloud (*Cognitive Complexity*, lignes de code) | `SignalementsController.cs` : **650 lignes brutes (516 NLOC)**, complexité cognitive **103** (61,3 % du backend C# ; total projet : 252) | Contrôleurs ≤ 350 lignes ; complexité cognitive ≤ 15 par méthode | Rend la logique métier lisible et découpée pour permettre l'écriture des tests unitaires (I4, I14). |

**Périmètre de l'analyse SonarCloud :** `FixIt.API/` (hors `bin/`, `obj/`) et `fixit-frontend/src/` (hors `node_modules/`, `dist/`). Les seuils sont configurés dans le Quality Gate bloquant (C1) sur le nouveau code et sur le code global.

**Limite connue.** Une bonne note de maintenabilité statique ISO 5055 ne garantit pas à elle seule l'absence d'anomalie fonctionnelle ou de faille de sécurité ; elle doit être croisée avec les tests automatisés (Fiabilité, Raja) et les contrôles DevSecOps (Sécurité, Youssef).

### 3.3 Sécurité (Youssef)

**Choix et justification.** La sécurité est retenue pour trois raisons :

1. Dans le questionnaire, 2 répondants sur 19 (10,5 %) citent la sécurité, dont un qui a constaté qu'un mot de passe simple est accepté (action A1).
2. L'application gère des comptes et des données de pannes : il y a des informations à protéger.
3. Aucun contrôle de sécurité automatique n'existe à l'état zéro.

**Sous-caractéristiques retenues :**

- **Confidentialité** : seules les personnes autorisées accèdent aux informations (mots de passe, clés secrètes, données de pannes).
- **Authenticité** : on peut prouver qu'une personne est bien celle qu'elle prétend être (ici, grâce au mot de passe).
- **Intégrité** : personne ne peut accéder aux données ou les modifier sans en avoir le droit.

**Non retenues :**

- **Non-répudiation** : on peut prouver qu'une action a bien eu lieu, pour que personne ne puisse la nier ensuite.
- **Responsabilité** : on peut retrouver quelle personne a fait quelle action (traçabilité).

Ces deux sous-caractéristiques supposent un journal d'audit, absent à l'état zéro : en ajouter un serait une fonctionnalité nouvelle.

| Sous-caractéristique | Mesure | Outil et commande | Valeur v0 | Seuil visé |
|---|---|---|---|---|
| Confidentialité | Secrets oubliés dans le dépôt et son historique | Gitleaks : `gitleaks detect --source . --log-opts="--all"` | **0** avec les règles par défaut (faux négatif) ; **6** avec les règles FixIt (`scripts/mesure-securite/gitleaks.toml`), mesuré sur `v0-baseline` (voir `securite-v0.md`, section 6) | **0** |
| Confidentialité | Dépendances (back et front) avec une faille critique ou haute | `dotnet list package --vulnerable --include-transitive` ; `npm audit --audit-level=high` | **0** en production (.NET transitives comprises, npm `--omit=dev`) ; **20** avec les outils de développement (1 critique, 4 hautes, 15 modérées) | **0** |
| Confidentialité | Failles critiques ou hautes de l'image Docker | Trivy : `trivy fs .` à v0 ; `trivy image --ignore-unfixed --severity HIGH,CRITICAL <image>` à v1 | v0 : pas d'image (aucun Dockerfile) ; `trivy fs` : **0** vulnérabilité (seule cible analysée : `package-lock.json`) | **0** (failles avec correctif disponible) |
| Authenticité | Mots de passe faibles refusés à l'inscription | Test automatisé xUnit sur un jeu de mots de passe faibles | **Non respecté** : la seule règle est `MinLength(6)` (preuve statique, `AuthDtos.cs` lignes 16 et 63) ; test xUnit en I14 | **100 % refusés** |
| Intégrité | Failles de code (accès, injection, configuration) | Semgrep : `semgrep scan --config p/owasp-top-ten` ; SonarCloud : note de sécurité et *Security Hotspots* | Semgrep : **0** finding (108 règles, 78 fichiers) ; SonarCloud : **note C**, 1 vulnérabilité (mot de passe écrit en dur dans `appsettings.json`, ligne 3), 0 *Security Hotspot* (voir `sonarqube-iso5055-v0.md`) | **0 finding bloquant, note A** |

**Pourquoi ces choix.** Un secret commité reste dans l'historique Git même après suppression (action I8). Les failles de l'image sans correctif disponible sont exclues pour que le seuil soit tenable. Le test de mot de passe répond directement au constat du questionnaire (A1).

**Périmètre.** Tout le dépôt et son historique Git (Gitleaks), `FixIt.API/` et `fixit-frontend/` (dépendances et analyse du code), l'image Docker à partir de v1. Ces seuils alimentent la ligne « Secrets, vulnérabilités critiques ou hautes » du Quality Gate (section 6).

**Limite connue.** Ces outils détectent des failles connues et des motifs de code risqués : un résultat à 0 ne prouve pas l'absence de faille (pas de test d'intrusion). Le questionnaire ne teste pas la sécurité de façon systématique : un seul répondant décrit le mot de passe faible, d'où le test reproductible.

### 3.4 Efficacité de performance (Takoua)

**Choix et justification.** L'efficacité de performance est retenue pour trois raisons issues de l'état zéro et du questionnaire :

1. La vitesse perçue est notée **2,53 / 5** ; seuls 5 répondants sur 19 (26 %) la jugent bonne (note ≥ 4) et 11 sur 19 jugent une page trop lente dès 3 secondes ou moins (médiane : 3 s). C'est l'action A2.
2. 11 répondants sur 19 déclarent pouvoir utiliser FixIt sur smartphone, où la lenteur est plus visible (action A3).
3. Aucune mesure de performance n'existe à l'état zéro, alors que le frontend comporte des feuilles de style volumineuses et dupliquées (1 755 lignes pour trois pages, voir l'annexe B).

**Sous-caractéristiques retenues :** comportement temporel et utilisation des ressources. La capacité (comportement sous charge) n'est pas retenue : elle demande des tests de charge, traités seulement comme bonus (k6).

| Sous-caractéristique | Mesure | Famille | Outil et commande | Valeur v0 | Seuil visé | Justification |
|---|---|---|---|---|---|---|
| Comportement temporel | Score Performance (profil mobile) | Application web | Script scripts/mesure-lighthouse (voir son README) ; médiane de 3 exécutions | 77 (dashboard, 1ʳᵉ mesure) ; 84 à la re-mesure ; seuil ≥ 80 inchangé | ≥ 80 | Seuil « bon » de Lighthouse ; 74 % des répondants ne jugent pas FixIt rapide (action A2). |
| Comportement temporel | Largest Contentful Paint (LCP) | Application web | Lighthouse (même commande) | 2,0 s (détail ; 0,8 s ailleurs) | ≤ 2,5 s | Seuil « bon » de Google, cohérent avec la tolérance médiane de 3 s du questionnaire. |
| Comportement temporel | Total Blocking Time (TBT) | Application web | Lighthouse (même commande) | 1 076 ms (1ʳᵉ mesure) ; 650 ms à la re-mesure (dashboard) | ≤ 400 ms (ambition : ≤ 200 ms) | Seuil « bon » de Lighthouse : 200 ms. Recalibré après la mesure de contrôle : le même code donne 650 ms et non 1 076 ms ; 400 ms représente −40 % |
| Utilisation des ressources | Taille du bundle Angular de production | Application web | `npm run build` (taille des fichiers générés) | 440,53 kB (108,19 kB transférés), voir bundle-v0.txt | ≤ 445 kB (+1 %) | Les gains de performance ne doivent pas venir d'un frontend plus lourd. Tolérance de 1 % : le balisage d'accessibilité ajoute 0,22 kB |

**Mesures web complémentaires (famille « Applications web »), liées à la Satisfaction :**

| Mesure | Outil | Valeur v0 | Seuil visé | Justification |
|---|---|---|---|---|
| Score Accessibilité | Lighthouse (+ axe-core) | 81 (accueil ; 84 dashboard ; 89 login et register) | ≥ 90 | Lisibilité de l'interface notée 2,63 / 5 ; 11 répondants sur 19 sur smartphone (action A3). |
| Score Bonnes pratiques | Lighthouse | 100 | ≥ 90 | Signale les erreurs de console et les ressources non sécurisées. |
| Score SEO | Lighthouse | 82 (toutes les pages) | informatif | Application interne : pas d'enjeu de référencement. |

**Périmètre des mesures.** accueil, login, register (publiques), dashboard, nouveau-signalement et détail (compte de démonstration « Demandeur »). La page Utilisateurs (rôle Admin) n'est pas mesurée à l'état zéro

**Limite connue.** Les scores Lighthouse varient d'une exécution à l'autre (quelques points) : d'où les trois exécutions et la médiane. Lighthouse mesure le chargement initial côté navigateur ; il ne dit rien de la tenue sous charge du serveur. Le ressenti de vitesse reste subjectif : il est mesuré à part par le questionnaire (section 4.3). Les temps de réponse de l'API sont mesurés en local (6 à 149 ms) : la latence réseau réelle n'est pas représentée.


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

### 4.2 Efficience (Nour)

L'efficience évalue les ressources (effort cognitif, aides nécessaires et fluidité des parcours) dépensées par rapport à l'efficacité atteinte. Elle est mesurée sur l'environnement de **staging** avec le même protocole que la section 4.1 (passation individuelle des 3 tâches guidées sur FixIt ; analyse détaillée dans `docs/questionnaire/analyse-nour-d3.md`).

| Mesure | Outil | État initial (v0, n=19) | Cible (v1 sur staging) | Justification |
|---|---|---|---|---|
| Part des tâches nécessitant une aide ou provoquant un échec (effort évitable) | Test guidé + fiche d'observation (3 tâches × répondants) | **35 %** (20/57 : 16 aides + 4 échecs ; T1 : 26 %, T2 : 42 %, T3 : 37 %) | **< 15 %** | Traduit directement la diminution de la friction sur les tâches 2 et 3. |
| Complexité perçue (item SUS **S2** : *« inutilement complexe »*, bas = mieux) | Questionnaire SUS (échelle 1 à 5) | **2,58 / 5** (32 % d'accord : 6/19) | **≤ 2,00 / 5** | Réduire la perception de complexité grâce à la clarification des parcours et libellés. |
| Cohérence / intégration perçue (item SUS **S5** : *« fonctions bien intégrées »*, haut = mieux) | Questionnaire SUS (échelle 1 à 5) | **2,95 / 5** (42 % en désaccord : 8/19) | **≥ 3,50 / 5** | Reflète la cohérence entre le tableau de bord, le détail et les notifications après nettoyage CSS/API. |
| Clarté des informations affichées (COL 12 : statuts, priorités) | Questionnaire Likert (échelle 1 à 5) | **2,95 / 5** (5/19 en désaccord) | **≥ 3,60 / 5** | Assure une lecture immédiate des statuts et priorités sans hésitation. |

**Limite et réserve sur la cible.** Le questionnaire initial (`v0`) n'a pas enregistré de chronométrage en secondes par tâche : l'efficience est donc mesurée à partir des indicateurs d'effort et de complexité effectivement présents dans `docs/questionnaire/` (un chronométrage indicatif ≤ 60 s pour T1 et ≤ 45 s pour T2/T3 pourra compléter la passation en staging). Le périmètre fonctionnel étant gelé, les gains reposent uniquement sur la clarté des libellés, l'accessibilité, la rapidité (Takoua) et la stabilité backend (Nour, Raja).

### 4.3 Satisfaction (Takoua)

La satisfaction est mesurée sur le **staging** avec le **même formulaire non modifié** qu'à l'état initial, auprès d'au moins 5 répondants. Le calcul du score SUS est décrit dans `docs/questionnaire/calcul-sus.md`.

| Mesure | Outil | État initial (v0, n = 19) | Cible (v1 sur staging) | Justification |
|---|---|---|---|---|
| Score SUS (0 à 100) | Échelle SUS | **60,4** (médiane 62,5) | **≥ 68** | 68 est le repère usuel d'acceptabilité ; la cible demande +7,6 points, atteignable sans refonte graphique. |
| Répondants jugeant l'application rapide (note ≥ 4 sur 5) | Questionnaire Likert | **26 %** (5 / 19) | **≥ 50 %** | Lien direct avec les corrections de performance (action A2). |
| Lisibilité de l'interface (échelle 1 à 5) | Questionnaire Likert | **2,63 / 5** | **≥ 3,30 / 5** | Corrections d'accessibilité, de contrastes et de libellés (action A3). |

**Réserve sur les cibles.** Le périmètre fonctionnel est gelé : on ne refait pas l'interface. Un SUS de 75 supposerait une refonte, hors périmètre. Un échantillon de 5 à 10 répondants est petit : une cible non atteinte sera analysée (taille de l'échantillon, profils, effet d'apprentissage) avant d'être jugée.

### 4.4 Liberté vis-à-vis du risque (Youssef)

Cette caractéristique vérifie que l'utilisation de FixIt ne fait courir aucun risque à l'utilisateur. Pour FixIt, le seul risque qui compte est celui lié à l'information : un signalement perdu ou modifié, ou des données vues par quelqu'un qui n'en a pas le droit. La santé et l'environnement ne concernent pas cette application.
 
Les mesures sont faites sur le **staging**, avec le même protocole que les sections 4.1 à 4.3 (au moins 5 répondants).
 
| Mesure | Outil | État initial (v0) | Cible (v1 sur staging) | Justification |
|---|---|---|---|---|
| **Confiance dans l'enregistrement** : note de 1 à 4 à « J'ai eu confiance dans le fait que mes informations étaient bien enregistrées » | Questionnaire | **2,68 / 4** (9/19 à 1 ou 2) | **≥ 3,00 / 4** | Seul signal de risque ressenti dans le questionnaire initial ; il rejoint les actions A1, A4 et A5. |
| **Information perdue ou modifiée** : un incident déclaré en tâche 1 est introuvable ou différent quand le participant le retrouve en tâche 3 | Fiche d'observation | non relevé | **0** | Perdre un signalement est le risque concret d'un outil de signalement. |
| **Accès sans autorisation** : avec deux comptes de droits différents, l'un voit ou modifie ce que son rôle ne permet pas | Test manuel sur staging | à mesurer en M8 | **0 cas** | Vérifie à l'usage les contrôles d'accès de la section 3.3 (intégrité). |
 
**Réserve sur les cibles.** Peu de personnes passeront le test sur le staging : les résultats sont des indications, pas des preuves. Une cible non atteinte sera expliquée (peu de répondants, pas de changement visible pour l'utilisateur).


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
| Maintenabilité et duplication (SonarCloud) | Rating A (ratio dette ≤ 5 %), duplication < 3 %, 0 nouveau Code Smell critique/majeur | Nour |
| Secrets, vulnérabilités critiques ou hautes | 0 | Youssef |
| Lighthouse sur le staging : performance (mobile) et accessibilité | Performance ≥ 80 ; Accessibilité ≥ 90 | Takoua |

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

---

## Annexe B. Audit DevOps de l'existant (Nour : intégration continue et documentation / contrôle qualité)

> Constats faits sur le tag `v0-baseline` (avant toute industrialisation). Les commandes sont rejouables (PowerShell, à la racine du dépôt).

| Point | Ce qui existe | Ce qui manque | Ce que cela coûte à l'équipe |
|---|---|---|---|
| **Intégration continue (CI) & contrôle qualité** | Compilation fonctionnelle en local (`dotnet build` pour `FixIt.API`, `npm run build` pour `fixit-frontend`), mais exécutée uniquement à la main. | Dossier `.github/workflows/` absent, aucun pipeline CI déclenché sur `push`/`PR`, aucun fichier `sonar-project.properties`, aucune analyse statique ISO 5055 ni Quality Gate bloquant, aucun artefact publié. | Une erreur de build ou une régression peut être poussée sans alerte automatique ; la dette technique s'accumule sans contrôle (`SignalementsController.cs` atteint 650 lignes ; `dashboard.css`, `detail-signalement.css` et `utilisateurs.css` totalisent 1 755 lignes avec blocs dupliqués). |
| **Documentation** | 3 fichiers Markdown à la racine (`README.md`, `DOCUMENTATION_PROJET.md`, `JOURNAL_DEVELOPPEMENT.md`) décrivant l'architecture, les rôles et le lancement local. | Aucun guide `CONTRIBUTING.md`, aucun fichier `.env.example`, aucune règle écrite de workflow Git/PR, aucun seuil Quality Gate ni procédure de déploiement/supervision documentés dans le `README.md`. | Un coéquipier ou nouvel arrivant ne connaît pas les conventions de commits, la procédure de revue de PR ni les critères de qualité à respecter avant de fusionner son code. |

### Commandes utilisées

```powershell
# Présence d'un pipeline CI et d'une configuration SonarCloud
Test-Path .github
Test-Path .gitlab-ci.yml
Test-Path sonar-project.properties

# Documentation existante et fichiers DevOps manquants à la racine
Get-ChildItem -Filter "*.md" | Select-Object Name, Length
Test-Path CONTRIBUTING.md
Test-Path .env.example

# Taille des contrôleurs C# et des feuilles CSS Angular (repérage préliminaire de dette)
Get-ChildItem -Path FixIt.API/Controllers -Filter "*.cs" |
  ForEach-Object { [pscustomobject]@{ Fichier = $_.Name; Lignes = (Get-Content $_.FullName).Count } }

Get-ChildItem -Path fixit-frontend/src/app/pages -Recurse -Filter "*.css" |
  ForEach-Object { [pscustomobject]@{ Fichier = $_.Name; Lignes = (Get-Content $_.FullName).Count } }
```

### Résultats bruts

| Mesure | Résultat |
|---|---|
| Dossier `.github/` / fichier `.gitlab-ci.yml` | absent (`False` / `False`) |
| Fichier `sonar-project.properties` | absent (`False`) |
| Fichiers `CONTRIBUTING.md` / `.env.example` | absents (`False` / `False`) |
| Documentation Markdown à la racine | 3 (`README.md`, `DOCUMENTATION_PROJET.md`, `JOURNAL_DEVELOPPEMENT.md`) |
| Taille des contrôleurs C# | `SignalementsController.cs` (650 l.), `UtilisateursController.cs` (200 l.), `AuthController.cs` (135 l.), `NotificationsController.cs` (88 l.) |
| Taille des CSS pages Angular (3 plus gros) | `dashboard.css` (728 l.), `detail-signalement.css` (604 l.), `utilisateurs.css` (423 l.) |

## Annexe C. Audit DevOps de l'existant (Takoua : déploiement et workflow Git)

> Constats faits sur le tag `v0-baseline`, avant toute industrialisation. Les commandes sont rejouables (PowerShell, à la racine du dépôt). Les valeurs marquées « à compléter » sont à remplacer par le résultat réel de la commande.

| Point | Ce qui existe | Ce qui manque | Ce que cela coûte à l'équipe |
|---|---|---|---|
| **Déploiement** | Lancement en local uniquement : API sur le port 5012 (`dotnet run`), frontend sur le port 4200 (`npm start`), PostgreSQL à installer à la main. Le `DbSeeder` crée la base et des comptes de démonstration aux mots de passe connus à chaque démarrage. | Dockerfile, `compose.yaml`, image versionnée, registre, `scripts/deploy.sh`, environnement de staging, contrôle de santé, retour arrière. | Aucun environnement stable pour mesurer la qualité à l'utilisation ; chaque démonstration dépend du poste de l'auteure ; installation lourde (SDK .NET, Node, PostgreSQL) pour chaque membre ; comptes de démonstration créés avec des mots de passe connus. |
| **Workflow Git** | Un dépôt Git, un tag `v0-baseline`, des messages de commit déjà proches de la convention (`feat:`, `fix:`, `docs:`). | Branches d'intégration et de fonctionnalité, pull requests relues, protection de `main`, gabarit de PR, guide de contribution ; historique à un seul auteur (à compléter après exécution). | Aucune relecture : un défaut passe sans filet ; impossible de prouver la contribution de chacun ; un historique très concentré dans le temps rend les indicateurs DORA peu significatifs. |

### Commandes utilisées

```powershell
# Déploiement : fichiers d'industrialisation présents dans le tag
git ls-tree -r --name-only v0-baseline | Select-String -Pattern "Dockerfile|compose|deploy\.sh|^\.github"

# Déploiement : création automatique de la base et données de démonstration
Select-String -Path FixIt.API\Program.cs -Pattern "EnsureCreated|Migrate|DbSeeder"

# Workflow Git : historique du tag
git rev-list --count v0-baseline
git shortlog -sn v0-baseline
git log v0-baseline --format="%ad" --date=short | Sort-Object -Unique
git tag
```

### Résultats bruts

| Mesure | Résultat |
|---|---|
| Dockerfile / `compose.yaml` / `scripts/deploy.sh` / `.github/` | Absents du tag v0-baseline |
| Utilisation de `DbSeeder` dans `Program.cs` | DbSeeder.InitialiserAsync(dbContext, authService) appelé au démarrage (Program.cs:55) ; aucun EnsureCreated ni Migrate dans Program.cs |
| Nombre de commits à `v0-baseline` | 8 |
| Auteurs à `v0-baseline` | 1 |
| Dates distinctes des commits | 2 : 2026-11-27 et 2026-12-05 |

## Annexe D. Audit DevOps de l'existant (Youssef : conteneurisation et gestion des secrets)
 
> Constats faits sur le tag `v0-baseline`, avant toute industrialisation. Les commandes sont rejouables (PowerShell, à la racine du dépôt). Les valeurs des secrets ne sont jamais recopiées : seuls les emplacements sont relevés.
 
| Point | Ce qui existe | Ce qui manque | Ce que cela coûte à l'équipe |
|---|---|---|---|
| **Conteneurisation** | Aucun Dockerfile ni Compose. Le build se fait à la main (`dotnet` pour l'API, `npm` pour le front). PostgreSQL est installé directement sur la machine. | Dockerfile multi-stage, `compose.yaml` (application, base, volume), `.dockerignore`, démarrage en une commande. | Chaque membre doit installer .NET, Node et PostgreSQL à la main. Pas d'environnement identique pour les mesures, le staging et la démonstration. |
| **Gestion des secrets** | Mots de passe hachés (PBKDF2-SHA256) et authentification JWT (HS256). La clé JWT est écrite en dur dans le code (valeur de secours, `AuthService.cs` lignes 14 à 21). Le mot de passe de la base est en clair dans `appsettings.json` (ligne 3) et en valeur de secours dans `Program.cs`. Comptes de démonstration aux mots de passe connus (annexe C de Takoua). | Secrets dans des variables d'environnement, `.env.example`, règle `.gitignore`, détection automatique (Gitleaks). | Toute personne qui lit le dépôt connaît la clé qui signe les jetons de connexion et pourrait en fabriquer de faux. Un secret commité reste dans l'historique Git même après suppression : il faut le changer, pas seulement l'effacer. |
 
### Commandes utilisées
 
```powershell
# 1. Fichiers de conteneurisation
Get-ChildItem -Recurse -Force -Include Dockerfile*,docker-compose*,compose*.y*ml,.dockerignore | Where-Object { $_.FullName -notmatch "node_modules" }
 
# 2. Emplacements des secrets (affiche seulement fichier:ligne, jamais la valeur)
Get-ChildItem -Recurse -File -Include *.json,*.cs | Where-Object { $_.FullName -notmatch "node_modules|\\bin\\|\\obj\\|\.angular" } | Select-String -Pattern "Password=|Pwd=|Jwt|Secret" | ForEach-Object { "$($_.Path):$($_.LineNumber)" }
 
# 3. Présence de .env.example et règles .gitignore
Test-Path .env.example
Select-String -Path .gitignore -Pattern "appsettings|\.env" -ErrorAction SilentlyContinue
 
# 4. Le fichier de configuration est-il suivi par Git ?
git ls-files FixIt.API/appsettings.json
```
 
### Résultats bruts
 
| Mesure | Résultat |
|---|---|
| Dockerfile / `compose.yaml` / `.dockerignore` | aucun |
| Emplacements de secrets potentiels | 25 occurrences dans 6 fichiers : `appsettings.json` (ligne 3), `Program.cs` (lignes 13 à 22), `AuthService.cs` (lignes 14 à 21 et 12 autres), `AuthController.cs`, `SignalementsController.cs`, `package-lock.json` |
| `.env.example` | absent (`False`) |
| `.gitignore` protège `appsettings` ou `.env` | `.env` et `.env.local` : oui ; `appsettings.json` : non |
| `appsettings.json` suivi par Git | oui (`git ls-files` renvoie le fichier) |

## 7. Historique des modifications

| Date | Auteur | Modification | Justification |
|---|---|---|---|
| `<05-12-2026>` | Raja | Création, sections Fiabilité et Efficacité | Phase Define (D3, D4, D5) |
| 05/12/2026 | Nour | Ajout sections Maintenabilité (3.2), Efficience (4.2) et seuils Quality Gate SonarCloud (6) | Phase Define (D4, D5) |
| `<05-12-2026>` | Raja | Ajout de l'annexe A, audit DevOps (tests, supervision) | Phase Define (D6) |
| 05/12/2026 | Nour | Ajout de l'annexe B, audit DevOps (intégration continue, contrôle qualité et documentation) | Phase Define (D6) |
| 05/12/2026 | Nour | Consolidation des valeurs réelles v0 d'Efficience (4.2) à partir du CSV des 19 répondants + analyse D3 (`docs/questionnaire/analyse-nour-d3.md`) | Phase Define (D3, D5) |
| 05/12/2026 | Youssef | Ajout de la section Sécurité (3.3) ; archivage du questionnaire (PDF, calcul du score SUS) et analyse du volet Sécurité (`docs/questionnaire/analyse-youssef-d3.md`) | Phase Define (D2, D3, D4) |
| 06/12/2026 | Takoua | Ajout des sections Efficacité de performance (3.4) et Satisfaction (4.3), seuil Lighthouse du Quality Gate (6) et annexe C, audit DevOps (déploiement et workflow Git) | Phase Define (D4, D5, D6) |
| 06/12/2026 | Youssef | Ajout de la qualité à l'utilisation, Liberté vis-à-vis du risque (4.4), et de l'annexe D, audit DevOps (conteneurisation, gestion des secrets) | Phase Define (D5, D6) |
| 07/12/2026 | Nour | Complétion des valeurs réelles `v0` de Maintenabilité (3.2) issues de l'analyse SonarCloud sur `v0-baseline` (`docs/mesures/v0/sonarqube-iso5055-v0.md`) | Phase Measure (M3) |
| 07/12/2026 | Takoua | Recalibrage des cibles de performance (section 3.4) : TBT ≤ 400 ms (ambition 200 ms), bundle ≤ 445 kB (+1 %), valeurs v0 de performance données en deux mesures | Mesure de contrôle de l'état zéro (docs/mesures/intermediaire) : le même code donne 650 ms de TBT et non 1 076 ms |
