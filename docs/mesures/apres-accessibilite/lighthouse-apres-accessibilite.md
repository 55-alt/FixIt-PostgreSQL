# Mesures Lighthouse apres-accessibilite : FixIt

> Genere par `scripts/mesure-lighthouse/mesure-lighthouse.mjs`. Valeurs = **mediane de 3 executions** par page, profil mobile (profil par defaut de Lighthouse), entre parentheses : minimum et maximum observes.

## Environnement

| Element | Valeur |
|---|---|
| Date | 2026-12-26T03:25:41.124Z |
| Commit du depot | 8883106 |
| URL mesuree | http://localhost:4200 |
| Lighthouse | 13.7.0 |
| Chrome | Chrome/159.0.8154.113 |
| Node | v26.14.0 |
| Systeme | Windows_NT 10.0.22631 |

## Commande exacte

```
node mesure-lighthouse.mjs --label apres-accessibilite --base http://localhost:4200 --out <dossier> --detail-id 1 --runs 3
```

## Resultats par page (medianes)

| Page | Performance | Accessibilite | Bonnes pratiques | SEO | LCP (s) | TBT (ms) | CLS |
|---|---|---|---|---|---|---|---|
| accueil | 100 (93-100) | 94 | 100 | 82 | 0.7 | 57 (56-319) | 0.000 |
| login | 97 (93-99) | 100 | 100 | 82 | 0.7 | 204 (109-305) | 0.000 |
| register | 99 (97-100) | 100 | 100 | 82 | 0.6 | 117 (88-181) | 0.000 |
| dashboard | 96 (95-99) | 95 | 100 | 82 | 0.6 | 240 (137-268) | 0.000 |
| nouveau-signalement | 100 (100-100) | 100 | 100 | 82 | 0.6 | 75 (74-83) | 0.000 |
| detail-signalement | 98 (94-98) | 93 | 100 | 82 | 1.8 | 122 (118-252) | 0.069 |

## Valeurs retenues pour le contrat (page la moins bonne)

| Metrique | Valeur vapres-accessibilite | Seuil vise |
|---|---|---|
| Performance (mobile) | 96 | >= 80 |
| Accessibilite | 93 | >= 90 |
| Bonnes pratiques | 100 | >= 90 |
| LCP | 1.8 s | <= 2,5 s |
| TBT | 240 ms | <= 200 ms |

## Lecture

> A completer a la main : quelles pages sont sous les seuils, causes principales relevees dans les rapports (voir le dossier `brut/` avec l'option `--full`), lien avec les actions A2 et A3.
