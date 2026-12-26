# Mesures Lighthouse apres-optimisation-statistiques : FixIt

> Genere par `scripts/mesure-lighthouse/mesure-lighthouse.mjs`. Valeurs = **mediane de 3 executions** par page, profil mobile (profil par defaut de Lighthouse), entre parentheses : minimum et maximum observes.

## Environnement

| Element | Valeur |
|---|---|
| Date | 2026-12-26T03:43:10.836Z |
| Commit du depot | 8883106 |
| URL mesuree | http://localhost:4200 |
| Lighthouse | 13.7.0 |
| Chrome | Chrome/159.0.8154.113 |
| Node | v26.14.0 |
| Systeme | Windows_NT 10.0.22631 |

## Commande exacte

```
node mesure-lighthouse.mjs --label apres-optimisation-statistiques --base http://localhost:4200 --out <dossier> --detail-id 1 --runs 3
```

## Resultats par page (medianes)

| Page | Performance | Accessibilite | Bonnes pratiques | SEO | LCP (s) | TBT (ms) | CLS |
|---|---|---|---|---|---|---|---|
| accueil | 99 (97-100) | 94 | 100 | 82 | 0.6 | 110 (66-207) | 0.000 |
| login | 100 (99-100) | 100 | 100 | 82 | 0.7 | 77 (65-108) | 0.000 |
| register | 100 (97-100) | 100 | 100 | 82 | 0.6 | 78 (60-189) | 0.000 |
| dashboard | 96 (96-96) | 95 | 100 | 82 | 0.8 | 222 (219-230) | 0.000 |
| nouveau-signalement | 100 (99-100) | 100 | 100 | 82 | 0.6 | 54 (43-148) | 0.000 |
| detail-signalement | 98 (95-98) | 93 | 100 | 82 | 1.7 | 111 (93-215) | 0.069 |

## Valeurs retenues pour le contrat (page la moins bonne)

| Metrique | Valeur après optimisation statistiques | Seuil vise |
|---|---|---|
| Performance (mobile) | 96 | >= 80 |
| Accessibilite | 93 | >= 90 |
| Bonnes pratiques | 100 | >= 90 |
| LCP | 1.7 s | <= 2,5 s |
| TBT | 222 ms | <= 200 ms |

## Lecture

- Les six pages atteignent un score Performance compris entre 96 et 100 et un score Accessibilité entre 93 et 100. Les seuils du contrat (Performance >= 80, Accessibilité >= 90, Bonnes pratiques >= 90) sont respectés.
- Le LCP maximal est de 1,7 s, inférieur au seuil de 2,5 s.
- Le TBT médian maximal est de 222 ms sur le dashboard. Le seuil de 200 ms n'est donc pas atteint sur cette page (dépassement de 22 ms). Les cinq autres pages respectent ce seuil.
- Par rapport à la campagne apres-accessibilite, le TBT médian du dashboard passe de 240 à 222 ms (-18 ms, soit -7,5 %). Cette évolution est observée après la simplification du calcul des statistiques, mais ne prouve pas à elle seule que cette modification en est la cause.
- Le bundle initial reste à 297,77 kB (84,23 kB transférés). Le calcul des statistiques parcourt désormais la liste une seule fois au lieu de 11 filtrages successifs.
- Limites : campagne locale, profil mobile, trois exécutions par page et utilisateur connecté dont la liste visible comporte un seul signalement. Le commit affiché est 8883106 ; la modification de dashboard.ts mesurée n'est pas encore committée.
- Les audits d'accessibilité sont réalisés via Lighthouse et son intégration d'axe-core.
