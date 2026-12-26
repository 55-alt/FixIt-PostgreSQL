#!/usr/bin/env bash
# Rollback staging FixIt — I13
# Utilisation : PREVIOUS_API_IMAGE_TAG=<tag> bash scripts/infra/rollback-staging.sh

set -euo pipefail

PREVIOUS_API_IMAGE_TAG="${PREVIOUS_API_IMAGE_TAG:?Définir PREVIOUS_API_IMAGE_TAG}"
STAGING_ENV_FILE="${STAGING_ENV_FILE:-.env.staging}"

if [ ! -f "$STAGING_ENV_FILE" ]; then
  echo "Fichier staging introuvable : $STAGING_ENV_FILE"
  exit 1
fi

export API_IMAGE_TAG="$PREVIOUS_API_IMAGE_TAG"

echo "Rollback vers ghcr.io/55-alt/fixit-api:${API_IMAGE_TAG}"

docker compose -f compose.yaml -f compose.staging.yaml \
  --env-file "$STAGING_ENV_FILE" pull api

docker compose -f compose.yaml -f compose.staging.yaml \
  --env-file "$STAGING_ENV_FILE" up -d --no-build api

for attempt in $(seq 1 15); do
  if curl --fail --silent http://localhost:8080/health | grep -q "Healthy"; then
    echo "Rollback réussi : API Healthy."
    exit 0
  fi
  sleep 2
done

echo "Échec : l'API n'est pas Healthy après le rollback."
exit 1
