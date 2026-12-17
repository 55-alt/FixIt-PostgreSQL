# Mesures Lighthouse chargement-differe : FixIt

> Genere par `scripts/mesure-lighthouse/mesure-lighthouse.mjs`. Valeurs = **mediane de 3 executions** par page, profil mobile (profil par defaut de Lighthouse), entre parentheses : minimum et maximum observes.

## Environnement

| Element | Valeur |
|---|---|
| Date | 2026-12-08T09:24:50.111Z |
| Commit du depot | 2b85c69 |
| URL mesuree | http://localhost:4200 |
| Lighthouse | 13.7.0 |
| Chrome | Chrome/158.0.8127.108 |
| Node | v26.14.0 |
| Systeme | Windows_NT 10.0.22631 |

## Commande exacte

```
node mesure-lighthouse.mjs --label chargement-differe --base http://localhost:4200 --out <dossier> --detail-id 1 --runs 3
```

## Resultats par page (medianes)

| Page | Performance | Accessibilite | Bonnes pratiques | SEO | LCP (s) | TBT (ms) | CLS |
|---|---|---|---|---|---|---|---|
| accueil | 85 (84-86) | 81 | 100 | 82 | 0.8 | 588 (543-620) | 0.000 |
| login | 91 (86-92) | 89 | 100 | 82 | 0.8 | 382 (358-554) | 0.000 |
| register | 94 (92-95) | 89 | 100 | 82 | 0.8 | 275 (265-340) | 0.000 |
| dashboard | 85 (84-85) | 84 | 100 | 82 | 0.8 | 608 (589-614) | 0.000 |
| nouveau-signalement | 94 (89-96) | 90 | 100 | 82 | 0.8 | 278 (226-460) | 0.000 |
| detail-signalement | 86 (85-87) | 93 | 100 | 82 | 1.7 | 492 (453-542) | 0.069 |

## Valeurs retenues pour le contrat (page la moins bonne)

| Metrique | Valeur vchargement-differe | Seuil vise |
|---|---|---|
| Performance (mobile) | 85 | >= 80 |
| Accessibilite | 81 | >= 90 |
| Bonnes pratiques | 100 | >= 90 |
| LCP | 1.7 s | <= 2,5 s |
| TBT | 608 ms | <= 200 ms |

## Lecture

> Lecture : voir README.md de ce dossier.
