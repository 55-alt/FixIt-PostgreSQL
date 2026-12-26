# Tableau de bord qualité — FixIt



**Responsable :** Takoua  

**Périmètre :** Efficacité de performance et satisfaction utilisateur  

**Version de référence :** `v0-baseline`  

**Dernière campagne technique :** 26/12/2026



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

