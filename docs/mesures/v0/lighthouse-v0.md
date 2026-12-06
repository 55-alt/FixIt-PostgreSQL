# Mesures Lighthouse v0 : FixIt

> Genere par `scripts/mesure-lighthouse/mesure-lighthouse.mjs`. Valeurs = **mediane de 3 executions** par page, profil mobile (profil par defaut de Lighthouse), entre parentheses : minimum et maximum observes.

## Environnement

| Element | Valeur |
|---|---|
| Date | 2026-12-06T18:46:54.938Z |
| Application mesurée | tag v0-baseline (commit dde70f7), build de production (npm run build) servi par « npx serve -s » depuis une copie locale ; API locale avec PostgreSQL 17 |
| URL mesuree | http://localhost:4200 |
| Lighthouse | 13.7.0 |
| Chrome | Chrome/158.0.8127.108 |
| Node | v26.14.0 |
| Systeme | Windows_NT 10.0.22631 |
| Limite | mesures faites sur un poste personnel Windows, sans contrôle des autres programmes en arrière-plan

## Commande exacte

```
node mesure-lighthouse.mjs --label v0 --base http://localhost:4200 --out <dossier> --detail-id 1 --runs 3
```

## Resultats par page (medianes)

| Page | Performance | Accessibilite | Bonnes pratiques | SEO | LCP (s) | TBT (ms) | CLS |
|---|---|---|---|---|---|---|---|
| accueil | 88 (82-90) | 81 | 100 | 82 | 0.8 | 470 (428-728) | 0.000 |
| login | 88 (77-88) | 89 | 100 | 82 | 0.8 | 481 (474-1132) | 0.000 |
| register | 90 (90-92) | 89 | 100 | 82 | 0.8 | 399 (363-425) | 0.000 |
| dashboard | 77 (77-79) | 84 | 100 | 82 | 0.8 | 1076 (897-1134) | 0.000 |
| nouveau-signalement | 89 (88-91) | 90 | 100 | 82 | 0.8 | 451 (388-486) | 0.000 |
| detail-signalement | 79 (78-80) | 93 | 100 | 82 | 2.0 | 842 (771-959) | 0.000 |

## Valeurs retenues pour le contrat (page la moins bonne)

| Metrique | Valeur v0 | Seuil vise |
|---|---|---|
| Performance (mobile) | 77 | >= 80 |
| Accessibilite | 81 | >= 90 |
| Bonnes pratiques | 100 | >= 90 |
| LCP | 2.0 s | <= 2,5 s |
| TBT | 1076 ms | <= 200 ms |

## Lecture

- **Pages sous le seuil de performance (< 80)** : dashboard (77) et detail-signalement (79), les deux pages qui chargent des données de l'API. Les autres pages sont entre 88 et 90.
- **Le défaut est le blocage du fil principal, pas le temps d'affichage** : le LCP est de 2,0 s au pire (seuil 2,5 s) mais le TBT va de 399 ms à 1 076 ms (seuil 200 ms). Sur le dashboard, Lighthouse relève 2,7 s de travail du fil principal.
- **Accessibilité sous le seuil de 90** : accueil 81, dashboard 84, login 89, register 89. Causes relevées : contraste insuffisant (6 pages sur 6), absence de repère `<main>` (4 pages), liste déroulante sans étiquette (dashboard), ordre des titres (accueil).
- **Variabilité** : la page login varie de 77 à 88 sur 3 exécutions, d'où le choix de la médiane.
- **Limites** : « robots.txt invalide » et « durées de cache » dépendent du serveur de test (`serve`), pas de FixIt ; mesures faites sur un poste personnel Windows, sans contrôle des autres programmes en arrière-plan.
- **Actions liées** : A2 (performance) et A3 (accessibilité et lisibilité).
