# Mesure Lighthouse reproductible (scripts/mesure-lighthouse)

Mesure la performance, l'accessibilité, les bonnes pratiques et le SEO de FixIt en **profil mobile**, **3 exécutions par page**, valeur retenue = **médiane**. Les pages protégées sont mesurées après connexion automatique.

## Prérequis

- Node 22 ou plus, Google Chrome
- L'API FixIt et le frontend de **production** en marche (voir ci-dessous)

## Préparer l'application à mesurer

1. API : `cd FixIt.API ; dotnet run` (port 5012)
2. Frontend de production : `cd fixit-frontend ; npm run build ; npx serve -s dist/fixit-frontend/browser -l 4200`

## Lancer la mesure

```powershell
cd scripts\mesure-lighthouse
npm install
$env:FIXIT_PASSWORD = "<mot de passe du compte de démonstration, voir le README de FixIt>"
node mesure-lighthouse.mjs --label v0 --base http://localhost:4200 --out ..\..\docs\mesures\v0 --detail-id 1 --full
```

- `--detail-id` : identifiant d'un signalement existant (ouvrir un signalement dans l'application et lire l'adresse `/signalements/<id>`).
- `--full` : conserve les rapports complets dans `docs/mesures/<label>/brut/` (utile pour les causes détaillées ; volumineux, à ne commiter que si nécessaire).
- `--runs` : nombre d'exécutions par page (3 par défaut).
- `CHROME_PATH` : à définir si Chrome n'est pas à l'emplacement habituel.

## Résultats

- `lighthouse-<label>.json` : toutes les exécutions, médianes, minimums, maximums, environnement.
- `lighthouse-<label>.md` : tableau lisible et valeurs retenues pour le contrat (page la moins bonne).

## Pour la comparaison v0 / v1

Même script, mêmes paramètres, même serveur de fichiers statiques, même navigateur. Seule l'étiquette change (`--label v1`).
