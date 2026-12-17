# Mesures Lighthouse intermediaire-1 : FixIt

> Genere par `scripts/mesure-lighthouse/mesure-lighthouse.mjs`. Valeurs = **mediane de 3 executions** par page, profil mobile (profil par defaut de Lighthouse), entre parentheses : minimum et maximum observes.

## Environnement

| Element | Valeur |
|---|---|
| Date | 2026-12-07T12:17:39.479Z |
| Commit du depot | 6a15fd5 |
| URL mesuree | http://localhost:4200 |
| Lighthouse | 13.7.0 |
| Chrome | Chrome/158.0.8127.108 |
| Node | v26.14.0 |
| Systeme | Windows_NT 10.0.22631 |

## Commande exacte

```
node mesure-lighthouse.mjs --label intermediaire-1 --base http://localhost:4200 --out <dossier> --detail-id 1 --runs 3
```

## Resultats par page (medianes)

| Page | Performance | Accessibilite | Bonnes pratiques | SEO | LCP (s) | TBT (ms) | CLS |
|---|---|---|---|---|---|---|---|
| accueil | 86 (80-90) | 94 | 100 | 82 | 0.8 | 563 (419-865) | 0.000 |
| login | 89 (88-92) | 100 | 100 | 82 | 0.8 | 455 (357-464) | 0.000 |
| register | 94 (94-95) | 100 | 100 | 82 | 0.8 | 286 (268-300) | 0.000 |
| dashboard | 84 (82-84) | 95 | 100 | 82 | 0.8 | 661 (626-717) | 0.000 |
| nouveau-signalement | 93 (93-96) | 100 | 100 | 82 | 0.8 | 314 (244-318) | 0.000 |
| detail-signalement | 85 (84-87) | 93 | 100 | 82 | 1.7 | 557 (480-570) | 0.069 |

## Valeurs retenues pour le contrat (page la moins bonne)

| Metrique | Valeur vintermediaire-1 | Seuil vise |
|---|---|---|
| Performance (mobile) | 84 | >= 80 |
| Accessibilite | 93 | >= 90 |
| Bonnes pratiques | 100 | >= 90 |
| LCP | 1.7 s | <= 2,5 s |
| TBT | 661 ms | <= 200 ms |

## Lecture

> Lecture : voir README.md de ce dossier.
