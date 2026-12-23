#!/usr/bin/env bash
# =============================================================================
# scripts/deploy.sh — Déploiement staging FixIt (I12, Raja)
#
# Rôle : tirer l'image GHCR taguée (API_IMAGE_TAG) et déployer le staging avec
# Docker Compose (compose.yaml + compose.staging.yaml + .env.staging).
# Le smoke test /health est exécuté par l'étape suivante du workflow CD.
#
# Variables attendues :
#   API_IMAGE_TAG    tag de l'image GHCR (ex. sha court du commit)
#   GHCR_USER        utilisateur GitHub (github.actor)
#   GHCR_TOKEN       jeton GitHub (GITHUB_TOKEN) pour tirer l'image privée
#   STAGING_ENV_FILE chemin vers le .env staging (par défaut .env.staging)
# =============================================================================
set -euo pipefail

API_IMAGE_TAG="${API_IMAGE_TAG:-latest}"
GHCR_USER="${GHCR_USER:-}"
GHCR_TOKEN="${GHCR_TOKEN:-}"
STAGING_ENV_FILE="${STAGING_ENV_FILE:-.env.staging}"
COMPOSE_FILE="${COMPOSE_FILE:-compose.yaml}"
COMPOSE_STAGING_FILE="${COMPOSE_STAGING_FILE:-compose.staging.yaml}"
IMAGE_REPO="${IMAGE_REPO:-ghcr.io/55-alt/fixit-api}"

export API_IMAGE_TAG

echo "=== Déploiement staging : ${IMAGE_REPO}:${API_IMAGE_TAG} ==="

if [ -n "$GHCR_TOKEN" ]; then
  echo "$GHCR_TOKEN" | docker login ghcr.io -u "$GHCR_USER" --password-stdin
fi

if [ ! -f "$STAGING_ENV_FILE" ]; then
  echo "❌ Fichier d'environnement staging introuvable : $STAGING_ENV_FILE"
  exit 1
fi

docker compose \
  -f "$COMPOSE_FILE" \
  -f "$COMPOSE_STAGING_FILE" \
  --env-file "$STAGING_ENV_FILE" \
  up -d --remove-orphans

echo "✅ Déploiement staging terminé (image ${IMAGE_REPO}:${API_IMAGE_TAG})."
echo "→ Smoke test /health exécuté par l'étape suivante du workflow CD."