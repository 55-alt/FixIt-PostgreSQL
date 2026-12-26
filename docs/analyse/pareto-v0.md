# Pareto des violations de l'état zéro (A1)

> Phase Analyze, action **A1** (Youssef). Les comptages viennent de `docs/mesures/v0/` : `sonar-issues-v0.json` (SonarCloud), `metriques-oo-v0.md` (Lizard), `lighthouse-v0.md`, `tests-v0.md` et `securite/securite-v0.md`. Figure : `docs/analyse/pareto-v0.png`.

## Méthode

1. **Unité : le constat.** Un constat est une valeur relevée par un outil qui franchit un seuil du contrat de qualité (une issue SonarCloud, une fonction à CCN ≥ 10, une page sous un seuil Lighthouse, une détection Gitleaks, une faille npm, etc.).
2. **Regroupement par motif.** Les constats sont regroupés par motif récurrent (même cause technique), comme l'énoncé le demande (3.1).
3. **Gravité unitaire de 0 à 4**, reprise de l'échelle de l'outil quand elle existe, sinon décidée par la conséquence :

| Gravité | Sens | Exemples |
|---|---|---|
| 0 | Information, 0 minute de dette | `CA1862` (8 avis INFO) |
| 1 | Mineure | `S7773` |
| 2 | Moyenne | Sonar MAJOR à impact moyen, Lighthouse « à améliorer », npm modérée, CCN 10 à 20 |
| 3 | Haute | npm haute, TBT supérieur à 600 ms (« mauvais » pour Lighthouse), mot de passe de la base, validation du mot de passe, absence de tests exécutables |
| 4 | Critique | npm critique, clé de signature des jetons (permet de fabriquer de faux jetons) |

4. **Poids d'un motif = somme des gravités de ses constats** (fréquence × gravité). Le Pareto classe les motifs par poids décroissant.
5. **Pas de double comptage.** La vulnérabilité SonarCloud `S2068` (`appsettings.json` L3) est la même ligne que la détection Gitleaks n°1 : elle est comptée dans « Secrets en clair ». Les 44 issues Sonar se répartissent donc ainsi : 33 (champs sans libellé) + 10 (autres) + 1 (secret).

## Résultat

| Rang | Motif | Constats | Détail du poids | Poids | Part | Cumul |
|---|---|---|---|---|---|---|
| 1 | Champs de formulaire sans libellé associé | 33 | 21 bugs `InputWithoutLabelCheck` + 12 `S6853`, tous MAJOR : 33 × 2 | 66 | 36,1 % | 36,1 % |
| 2 | Failles npm des outils de développement | 20 | 1 critique × 4 + 4 hautes × 3 + 15 modérées × 2 | 46 | 25,1 % | 61,2 % |
| 3 | Mesures Lighthouse sous le seuil du contrat | 12 | TBT > 600 ms : 2 × 3 ; TBT 200 à 600 ms : 4 × 2 ; accessibilité < 90 : 4 × 2 ; performance < 80 : 2 × 2 | 26 | 14,2 % | 75,4 % |
| 4 | Secrets en clair (code, configuration, documentation) | 6 | clé JWT : 1 × 4 ; mot de passe de la base : 5 × 3 | 19 | 10,4 % | **85,8 %** |
| 5 | Fonctions à CCN ≥ 10 | 7 | 6 en C#, 1 en TypeScript : 7 × 2 | 14 | 7,7 % | 93,4 % |
| 6 | Absence de tests exécutables | 2 | backend sans test, suite Angular non compilable : 2 × 3 | 6 | 3,3 % | 96,7 % |
| 7 | Autres signalements Sonar | 10 | `S6966` × 2 + `S7773` × 1 + `CA1862` (8 INFO) × 0 | 3 | 1,6 % | 98,4 % |
| 8 | Politique de mot de passe (`MinLength(6)`) | 1 | 1 × 3 | 3 | 1,6 % | 100 % |
| | **Total** | **91** | | **183** | | |

## Lecture

- **Quatre motifs sur huit font 86 % du poids** : champs sans libellé (36 %), failles npm de développement (25 %), Lighthouse (14 %), secrets en clair (10 %). C'est le « petit nombre vital » de l'énoncé.
- **Un seul motif, 33 constats sur 44 issues SonarCloud (75 %)** : un champ de formulaire sans libellé associé, répété dans 3 pages (`detail-signalement.html` 15, `utilisateurs.html` 14, `dashboard.html` 4).
- **Pourquoi pondérer.** En fréquence seule, les 10 « autres signalements Sonar » (dont 8 avis INFO à 0 minute de dette) entreraient dans le groupe dominant à la place des secrets, qui n'ont que 6 constats mais portent le défaut le plus grave.
- **Les failles npm pèsent lourd sans être livrées.** Elles sont toutes dans des outils de développement ; `npm audit --omit=dev` en production donne 0. Elles se traitent par la surveillance en CI, pas par une montée de version majeure.

## Robustesse du classement

| Variante | Motifs du groupe dominant (≥ 80 %) |
|---|---|
| Barème ci-dessus | champs sans libellé, npm, Lighthouse, secrets (86 %) |
| Poids npm divisé par 2 (non livrés) | champs sans libellé, Lighthouse, npm, secrets (84 %) |
| Poids des secrets doublé | champs sans libellé, npm, secrets, Lighthouse (87 %) |
| Fréquence seule | champs sans libellé, npm, Lighthouse, **autres Sonar** (82 %) : les secrets sortent |

Les quatre mêmes motifs dominent dans les trois variantes pondérées ; seul leur ordre change.

## Points à faire valider par l'équipe

- **Le barème de gravité** est une convention de l'équipe : à valider avec Nour (Sonar, CCN) et Takoua (Lighthouse).
- **Constats sans propriétaire.** Nour renvoie les 21 bugs `InputWithoutLabelCheck` à la fiabilité (Raja), mais le plan d'action de Raja, pas encore déposé sur GitHub, ne les contient pas dans sa version actuelle, et celui de Takoua traite les contrastes, pas les libellés. Un contrôle approximatif sur `develop` (champs sans attribut `id`) en trouve encore 4 dans `dashboard.html`, 4 dans `utilisateurs.html` et 1 dans `detail-signalement.html` ; la PR #21 a corrigé les 12 libellés `S6853`, et on ignore si elle a aussi couvert ces champs. À re-mesurer avec SonarCloud, puis à affecter.
- **Limites.** Le Pareto mélange des outils qui ne comptent pas la même chose ; la gravité de Lighthouse est lue par page. Les failles npm sont celles de M8 (20) ; le rejeu M9 en trouve 24 parce que la base d'avis npm évolue.
