# Mesures Lighthouse v0-controle : FixIt

> Genere par `scripts/mesure-lighthouse/mesure-lighthouse.mjs`. Valeurs = **mediane de 3 executions** par page, profil mobile (profil par defaut de Lighthouse), entre parentheses : minimum et maximum observes.

## Environnement

| Element | Valeur |
|---|---|
| Date | 2026-12-07T12:31:58.369Z |
| Commit du depot | 6a15fd5 |
| URL mesuree | http://localhost:4200 |
| Lighthouse | 13.7.0 |
| Chrome | Chrome/158.0.8127.108 |
| Node | v26.14.0 |
| Systeme | Windows_NT 10.0.22631 |

## Commande exacte

```
node mesure-lighthouse.mjs --label v0-controle --base http://localhost:4200 --out <dossier> --detail-id 1 --runs 3
```

## Resultats par page (medianes)

| Page | Performance | Accessibilite | Bonnes pratiques | SEO | LCP (s) | TBT (ms) | CLS |
|---|---|---|---|---|---|---|---|
| accueil | 88 (85-89) | 81 | 100 | 82 | 0.8 | 472 (459-596) | 0.000 |
| login | 86 (85-91) | 89 | 100 | 82 | 0.8 | 550 (379-602) | 0.000 |
| register | 94 (92-96) | 89 | 100 | 82 | 0.8 | 298 (221-340) | 0.000 |
| dashboard | 84 (83-84) | 84 | 100 | 82 | 0.8 | 651 (616-676) | 0.000 |
| nouveau-signalement | 95 (91-96) | 90 | 100 | 82 | 0.8 | 254 (242-390) | 0.000 |
| detail-signalement | 85 (85-86) | 93 | 100 | 82 | 1.7 | 534 (489-534) | 0.069 |

## Valeurs retenues pour le contrat (page la moins bonne)

| Metrique | Valeur v0-controle | Seuil vise |
|---|---|---|
| Performance (mobile) | 84 | >= 80 |
| Accessibilite | 81 | >= 90 |
| Bonnes pratiques | 100 | >= 90 |
| LCP | 1.7 s | <= 2,5 s |
| TBT | 651 ms | <= 200 ms |

## Lecture

> Lecture : voir README.md de ce dossier.
