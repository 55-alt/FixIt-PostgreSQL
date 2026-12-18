#!/usr/bin/env bash
# scripts/mesure-sonar.sh
# Tâche M10 (Nour Khemissi) : rejoue l'analyse statique SonarCloud (ISO/IEC 5055)
# sur un tag ou commit donné (ex: v0-baseline, v1-final) sans modifier l'arbre de
# travail, puis exporte les métriques brutes JSON depuis l'API SonarCloud.
#
# Référence officielle :
# - SonarScanner for .NET : https://docs.sonarsource.com/sonarcloud/advanced-setup/ci-based-analysis/sonarscanner-for-dotnet/
#
# Usage :
#   SONAR_TOKEN=<votre_token> scripts/mesure-sonar.sh [REF] [LABEL]
#   REF   : tag ou commit à analyser         (défaut : v0-baseline)
#   LABEL : sous-dossier de docs/mesures/    (défaut : déduit de REF, ex: v0, v1)
#
# Prérequis : git, tar, curl, java 17+, dotnet SDK 10, node 20+, dotnet-sonarscanner.
# Variable requise : SONAR_TOKEN (jamais en clair dans le dépôt).

set -euo pipefail

REF="${1:-v0-baseline}"
LABEL="${2:-${REF%%-*}}"

SONAR_ORG="${SONAR_ORG:-55-alt}"
SONAR_PROJECT_KEY="${SONAR_PROJECT_KEY:-55-alt_FixIt-PostgreSQL}"
SONAR_HOST_URL="${SONAR_HOST_URL:-https://sonarcloud.io}"

ROOT="$(git rev-parse --show-toplevel)"
cd "$ROOT"
OUT="docs/mesures/$LABEL"

git rev-parse --verify --quiet "${REF}^{commit}" >/dev/null \
  || { echo "Référence Git introuvable : $REF" >&2; exit 1; }
SHA="$(git rev-parse "${REF}^{commit}")"

if [ -z "${SONAR_TOKEN:-}" ]; then
  echo "Erreur : définissez la variable d'environnement SONAR_TOKEN avant de lancer ce script." >&2
  exit 1
fi

command -v dotnet >/dev/null 2>&1 || { echo "dotnet introuvable (SDK .NET 10 requis)" >&2; exit 1; }
command -v java >/dev/null 2>&1 || { echo "java introuvable (Java 17+ requis par SonarScanner)" >&2; exit 1; }
command -v curl >/dev/null 2>&1 || { echo "curl introuvable" >&2; exit 1; }

if ! command -v dotnet-sonarscanner >/dev/null 2>&1; then
  export PATH="$HOME/.dotnet/tools:$PATH"
fi
command -v dotnet-sonarscanner >/dev/null 2>&1 \
  || { echo "dotnet-sonarscanner introuvable (installez-le via : dotnet tool install --global dotnet-sonarscanner)" >&2; exit 1; }

WORK="$(mktemp -d)"
trap 'rm -rf "$WORK"' EXIT
mkdir -p "$OUT"

git archive "$SHA" | tar -x -C "$WORK"
[ -f "$WORK/FixIt.API/FixIt.API.csproj" ] || { echo "FixIt.API introuvable dans $REF" >&2; exit 1; }

echo "=== Analyse SonarCloud de $REF (commit $SHA) -> $OUT ==="

(
  cd "$WORK"
  dotnet-sonarscanner begin \
    /o:"$SONAR_ORG" \
    /k:"$SONAR_PROJECT_KEY" \
    /d:sonar.host.url="$SONAR_HOST_URL" \
    /d:sonar.token="$SONAR_TOKEN" \
    /d:sonar.exclusions="**/bin/**,**/obj/**,**/node_modules/**,**/dist/**,**/*.spec.ts,docs/**,scripts/**" \
    /d:sonar.coverage.exclusions="**/Program.cs,**/Data/DbSeeder.cs,**/Migrations/**" \
    /d:sonar.scanner.scanAll=true

  dotnet build FixIt.API/FixIt.API.csproj --no-incremental

  dotnet-sonarscanner end /d:sonar.token="$SONAR_TOKEN"
)

echo "Attente du traitement côté SonarCloud (10s)..."
sleep 10

METRICS="ncloc,files,classes,functions,complexity,cognitive_complexity,code_smells,bugs,vulnerabilities,security_hotspots,sqale_index,sqale_debt_ratio,sqale_rating,reliability_rating,security_rating,duplicated_lines,duplicated_lines_density,duplicated_blocks,coverage"

curl -fsSL \
  -H "Authorization: Bearer $SONAR_TOKEN" \
  "${SONAR_HOST_URL}/api/measures/component?component=${SONAR_PROJECT_KEY}&metricKeys=${METRICS}" \
  -o "$OUT/sonar-metrics-${LABEL}.json"

echo "Export JSON enregistré : $OUT/sonar-metrics-${LABEL}.json"
