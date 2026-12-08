# Mesure de sécurité reproductible (scripts/mesure-securite)

Rejoue les mesures de sécurité de la tâche M8 sur un tag ou un commit, sans toucher à l'arbre de travail : paquets .NET et npm vulnérables, secrets (Gitleaks), Trivy, Semgrep.

## Prérequis

- Git, Node/npm, SDK .NET, Gitleaks
- Docker Desktop démarré (Trivy et Semgrep tournent dans des images fixées par empreinte), ou Trivy et Semgrep installés localement
- Accès réseau (restauration NuGet, bases de failles, règles Semgrep)

## Lancer la mesure

```bash
# Mesure officielle de l'état zéro (écrit dans docs/mesures/v0/securite/)
scripts/mesure-securite/mesure-securite.sh v0-baseline

# Mesure de l'état final (docs/mesures/v1/securite/)
scripts/mesure-securite/mesure-securite.sh v1-final

# Essai sans toucher aux preuves (docs/mesures/test/securite/, ignoré par Git)
scripts/mesure-securite/mesure-securite.sh v0-baseline test
```

Sous Windows, lancer depuis Git Bash ou avec `MSYS_NO_PATHCONV=1`.

## Résultats

Dans `docs/mesures/<label>/securite/` : versions des outils, rapports .NET, npm, Gitleaks (nettoyés : ni valeur ni auteur), Trivy et Semgrep, et un résumé affiché dans le terminal.

## Fichiers

- `mesure-securite.sh` : le script
- `gitleaks.toml` : règles Gitleaks du projet

Le script mesure, il ne fait jamais échouer le pipeline. Le caractère bloquant est posé en I9.