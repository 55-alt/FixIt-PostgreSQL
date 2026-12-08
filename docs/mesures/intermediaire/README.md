# Mesures intermédiaires (accessibilité) et contrôle de l'état zéro

| Mesure | Version mesurée | Fichiers |
|---|---|---|
| intermediaire-1 | Construction de production de la branche refactor/performance-accessibilite-frontend (commit 6a15fd5), servie par `npx serve -s` | lighthouse-intermediaire-1.* |
| v0-controle | Même construction de production que l'état zéro (tag v0-baseline), remesurée le 07/12/2026, mêmes paramètres | lighthouse-v0-controle.* |

## Constats
- Accessibilité : de 81-93 (état zéro) à 93-100 sur les six pages. Cible 90 atteinte.
- Performance : la re-mesure de l'état zéro donne les mêmes scores que la version corrigée (dashboard 84 contre 84) : les corrections de couleurs n'agissent pas sur la performance. L'écart avec la première mesure (77) vient de la variabilité.
- Variabilité observée : jusqu'à 11 points de performance et 426 ms de TBT sur une même page et un même code.
- Bundle : 440,53 kB (état zéro) contre 440,75 kB (+0,05 %).
- Limite : mesures faites sur un poste personnel Windows.
## Chargement différé des pages (branche refactor/chargement-differe-routes)

| Mesure | Version mesurée | Fichiers |
|---|---|---|
| chargement-differe | Construction de production avec chargement différé des 8 pages, mesurée le 08/12/2026 | lighthouse-chargement-differe.*, bundle-apres-2.txt |

- JavaScript initial : 440,75 kB → 297,51 kB (−32,5 %) ; transfert : 108,24 → 83,97 kB (−22 %). Mesure déterministe.
- Lighthouse, comparé à la re-mesure de l'état zéro : performance 85 à 94, TBT du dashboard 608 ms contre 650 ms. Les écarts restent dans la variabilité observée : aucun gain de performance Lighthouse n'est démontré.
- Hypothèse : le coût principal du chargement est le calcul des styles et les polyfills, pas le téléchargement du JavaScript sur un serveur local.
