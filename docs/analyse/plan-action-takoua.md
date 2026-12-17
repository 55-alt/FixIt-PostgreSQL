# Plan d'action : Takoua (efficacité de performance et satisfaction)

> Phase Analyze. Les mesures citées viennent de `docs/mesures/v0/` (état zéro), `docs/mesures/intermediaire/` (mesure de contrôle et mesure après correction) et du questionnaire (`docs/questionnaire/`). Lighthouse : profil mobile, médiane de 3 exécutions par page.

| Défaut | Métrique témoin | Cause racine | Action | Cible | Responsable |
|---|---|---|---|---|---|
| **1. Accessibilité insuffisante** | Score Lighthouse : 81 (accueil), 84 (dashboard), 89 (connexion, inscription) ; cible 90 | Deux couleurs trop pâles (contraste 4,09 et 4,01 pour 4,5 requis) copiées 75 fois dans 7 fichiers CSS ; repère `<main>` absent sur 4 pages ; 3 listes sans étiquette ; niveaux de titres sautés à l'accueil. Cause organisationnelle : aucune mesure d'accessibilité, aucune convention de couleurs partagée | Assombrir les 2 couleurs (`#0284c7` → `#0369a1`, `#64829e` → `#506d89`), ajouter `<main>`, étiqueter les filtres, corriger les titres (PR #10) | ≥ 90 sur chaque page. **Atteint : 93 à 100** (mesure intermédiaire) | Takoua |
| **2. Interface gelée au chargement** | TBT du dashboard : 650 ms à la re-mesure (1 076 ms à la première mesure) ; détail : 534 ms ; seuil « bon » de Lighthouse : 200 ms | Calcul des styles et de la mise en page : 1,36 s (dashboard) ; polyfills : 733 ms ; feuilles de style volumineuses et dupliquées (`dashboard.css` 728 lignes) ; API écartée par la mesure (3 à 149 ms). Cause organisationnelle : travail sans revue ni mesure de performance | Mutualiser le CSS dans `styles.css`, alléger le dashboard, évaluer le rôle des polyfills ; mesurer 3 fois après chaque changement | TBT du dashboard **≤ 400 ms** (ambition : 200 ms) ; performance ≥ 80 maintenue sur toutes les pages | Takoua |
| **3. Satisfaction sous le repère** | SUS 60,4 / 100 ; 26 % jugent l'application rapide ; lisibilité 2,63 / 5 | Lisibilité et contrastes (défaut 1), lenteur perçue au chargement (défaut 2) | Corrections des défauts 1 et 2 ; remesure du même questionnaire sur le staging (≥ 5 répondants) | SUS ≥ 68 ; ≥ 50 % jugent l'application rapide ; lisibilité ≥ 3,30 / 5 | Takoua |
| **4. Mesures de performance variables** | Même code : TBT du dashboard 1 076 ms puis 650 ms ; performance 77 puis 84 | Mesures sur un poste personnel, conditions non contrôlées ; une seule exécution insuffisante | 3 exécutions minimum par page, médiane, mesure de contrôle du code d'origine avant toute conclusion | Écart documenté dans `docs/mesures/intermediaire/README.md` ; aucune conclusion tirée d'une seule mesure | Takoua |

## Ce qui est décidé de ne pas traiter maintenant

- **Mode sombre, version mobile dédiée** : demandes du questionnaire, mais ce sont des fonctionnalités nouvelles, donc hors périmètre.
- **`robots.txt` et durée de cache** signalés par Lighthouse : dépendent du serveur de test, pas de FixIt.
- **Page Utilisateurs (rôle Admin)** : non mesurée à l'état zéro ; à ajouter si le temps le permet.
