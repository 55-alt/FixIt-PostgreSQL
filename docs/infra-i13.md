
# Infrastructure as Code — I13

## 1. Prérequis

- Docker Desktop installé et démarré.
- Docker Compose disponible.
- Fichier `.env` créé à partir de `.env.example`.
- Ne jamais versionner les fichiers `.env` contenant des secrets.

## 2. Démarrage local

Depuis la racine du projet :

```powershell
docker compose config -q
docker compose build
docker compose up -d
docker compose ps
```

## 3. Vérification de l'API

Vérifier que l'API répond correctement :

```powershell
Invoke-RestMethod http://localhost:8080/health
```

Résultat attendu : `Healthy`.

## 4. Arrêt des conteneurs

```powershell
docker compose down
```

Pour supprimer également les volumes :

```powershell
docker compose down -v
```

Attention : cette dernière commande supprime les données PostgreSQL persistées.

## 5. Configuration staging

Le staging utilise :

- `compose.yaml`
- `compose.staging.yaml`
- `.env.staging`
- Une image Docker publiée sur GitHub Container Registry (GHCR).

La configuration de déploiement CD est gérée dans le cadre de I12.

## 6. Procédure de rollback

Le script `scripts/infra/rollback-staging.sh` permet de redéployer une version antérieure de l'API à partir d'une image GHCR déjà publiée.

Exemple d'utilisation :

```bash
PREVIOUS_API_IMAGE_TAG=<ancien-tag-valide> bash scripts/infra/rollback-staging.sh
```

L'image correspondant au tag précédent doit exister sur GHCR et les accès au registre doivent être configurés.

## 7. État des validations

Les vérifications suivantes ont été réalisées en environnement local :

- Validation de la configuration Docker Compose.
- Construction de l'image API.
- Démarrage des conteneurs API et PostgreSQL.
- Vérification de l'état des conteneurs.
- Vérification de l'endpoint `/health`, avec réponse `Healthy`.

Les validations suivantes restent à effectuer :

- Déploiement sur un environnement staging persistant.
- Test réel du rollback avec une ancienne image publiée.
- Reproduction complète sur une machine propre.

