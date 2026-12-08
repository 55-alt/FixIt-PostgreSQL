#!/usr/bin/env bash
# scripts/mesure-securite/mesure-securite.sh
# Tâche M10 (Youssef) : rejoue les mesures de sécurité de la tâche M8
# (paquets .NET et npm vulnérables, secrets Gitleaks, Trivy, Semgrep) sur un tag
# ou un commit donné, sans toucher à l'arbre de travail (extraction par
# `git archive` dans un dossier temporaire).
#
# Usage : scripts/mesure-securite/mesure-securite.sh [REF] [LABEL]
#   REF   : tag ou commit à mesurer          (défaut : v0-baseline)
#   LABEL : sous-dossier de docs/mesures/    (défaut : déduit de REF,
#           v0-baseline -> v0, v1-final -> v1)
#
# Résultats : docs/mesures/<LABEL>/securite/
#
# Prérequis : git, tar, node/npm, SDK .NET (dotnet), gitleaks.
#   Trivy et Semgrep : binaire local s'il existe, sinon docker (images fixées
#   par empreinte sha256 : `:latest` changerait la mesure).
# Accès réseau requis : restauration NuGet, bases de failles, règles Semgrep.
# Fins de ligne : ce fichier doit rester en LF (voir .gitattributes).
#
# Ce script MESURE : il ne fait jamais échouer le pipeline sur un résultat.
# Le caractère bloquant (seuils du contrat) est posé en I9 et en phase Control.
# Windows (Git Bash) : lancer avec MSYS_NO_PATHCONV=1 pour les montages docker.

set -euo pipefail

REF="${1:-v0-baseline}"
LABEL="${2:-${REF%%-*}}"

API_DIR="FixIt.API"
WEB_DIR="fixit-frontend"
GITLEAKS_CONFIG="scripts/mesure-securite/gitleaks.toml"
# Mêmes empreintes que la mesure M8 (docs/mesures/v0/securite-v0.md)
TRIVY_IMAGE="${TRIVY_IMAGE:-aquasec/trivy@sha256:6c905f47039ccead7e05e9c452b9a880e02d5a410d7eb6b70fa71fd9f7f54a36}"
SEMGREP_IMAGE="${SEMGREP_IMAGE:-semgrep/semgrep@sha256:0c8dfa7aa1ca8c50233ec9110e8cd88d139dedd603d56507493f74c6f4b3e062}"

have() { command -v "$1" >/dev/null 2>&1; }

ROOT="$(git rev-parse --show-toplevel)"
cd "$ROOT"
OUT="docs/mesures/$LABEL/securite"

git rev-parse --verify --quiet "${REF}^{commit}" >/dev/null \
  || { echo "Référence introuvable : $REF" >&2; exit 1; }
SHA="$(git rev-parse "${REF}^{commit}")"

# --- Outils ---------------------------------------------------------------
have dotnet   || { echo "dotnet introuvable (SDK .NET requis)" >&2; exit 1; }
have npm      || { echo "npm introuvable (Node requis)" >&2; exit 1; }
have node     || { echo "node introuvable" >&2; exit 1; }
have gitleaks || { echo "gitleaks introuvable (nécessaire en local : il lit l'historique Git)" >&2; exit 1; }
[ -f "$GITLEAKS_CONFIG" ] || { echo "Règles Gitleaks absentes : $GITLEAKS_CONFIG" >&2; exit 1; }
{ have trivy || have docker; }   || { echo "Ni trivy ni docker disponibles" >&2; exit 1; }
{ have semgrep || have docker; } || { echo "Ni semgrep ni docker disponibles" >&2; exit 1; }

# --- Extraction propre de la référence ------------------------------------
WORK="$(mktemp -d)"
# Rapport Gitleaks brut : contient des noms d'auteurs, il ne doit JAMAIS entrer
# dans le dépôt. Il reste dans ce dossier temporaire, supprimé en sortie.
RAW="$(mktemp -d)"
trap 'rm -rf "$WORK" "$RAW"' EXIT
# Git Bash (Windows) : les programmes Windows (dotnet, node, docker) veulent des
# chemins de type C:/..., pas /tmp/... (voir MSYS_NO_PATHCONV).
if have cygpath; then
  WORK="$(cygpath -m "$WORK")"
  RAW="$(cygpath -m "$RAW")"
  ROOT="$(cygpath -m "$ROOT")"
fi
mkdir -p "$OUT"
git archive "$SHA" | tar -x -C "$WORK"
[ -d "$WORK/$API_DIR" ] || { echo "Dossier $API_DIR absent de $REF" >&2; exit 1; }
[ -d "$WORK/$WEB_DIR" ] || { echo "Dossier $WEB_DIR absent de $REF" >&2; exit 1; }

echo "Mesure de sécurité de $REF (commit $SHA) -> $OUT"

# --- Environnement --------------------------------------------------------
{
  echo "date_utc=$(date -u +%Y-%m-%dT%H:%M:%SZ)"
  echo "ref=$REF"
  echo "commit=$SHA"
  echo "gitleaks=$(gitleaks version 2>&1 | head -1)"
  echo "dotnet_sdk=$(dotnet --version)"
  echo "node=$(node --version)"
  echo "npm=$(npm --version)"
  echo "trivy_image=$TRIVY_IMAGE"
  echo "semgrep_image=$SEMGREP_IMAGE"
  echo "systeme=$(uname -s)"
} > "$OUT/environnement-securite-$LABEL.txt"

export DOTNET_CLI_UI_LANGUAGE=en DOTNET_NOLOGO=1 DOTNET_CLI_TELEMETRY_OPTOUT=1 VSLANG=1033

# --- 1. Paquets .NET vulnérables (y compris indirects) --------------------
# `dotnet list package` exige une restauration préalable.
dotnet restore "$WORK/$API_DIR/$API_DIR.csproj" > "$WORK/restore.txt" 2>&1 \
  || { tail -20 "$WORK/restore.txt" >&2; echo "Restauration NuGet en échec" >&2; exit 1; }
dotnet list "$WORK/$API_DIR/$API_DIR.csproj" package --vulnerable --include-transitive \
  > "$OUT/dotnet-vulnerable-$LABEL.txt" 2>&1 || true

# --- 2 et 3. Paquets npm : production, puis tous les paquets --------------
# npm audit retourne un code non nul dès qu'il trouve une faille : normal.
npm --prefix "$WORK/$WEB_DIR" audit --omit=dev       > "$OUT/npm-audit-prod-$LABEL.txt" 2>&1 || true
npm --prefix "$WORK/$WEB_DIR" audit --audit-level=high > "$OUT/npm-audit-$LABEL.txt"     2>&1 || true

# --- 4 et 5. Secrets : Gitleaks sur l'historique jusqu'à REF --------------
# Limité à REF (et non --all) : la mesure officielle de l'état zéro ne doit pas
# lire les commits postérieurs (voir securite-v0.md, section Limites).
# Gitleaks retourne 1 quand il détecte des secrets : on contrôle le rapport.
nettoyer_gitleaks() {  # $1 = rapport brut, $2 = rapport versionnable
  node -e '
    const fs = require("fs");
    const [src, dst] = process.argv.slice(1);
    const brut = JSON.parse(fs.readFileSync(src, "utf8") || "[]") || [];
    const champs = ["RuleID","Description","StartLine","EndLine","StartColumn","EndColumn","File","Commit","Entropy","Fingerprint"];
    const net = brut.map(d => Object.fromEntries(champs.map(c => [c, d[c]])));
    fs.writeFileSync(dst, JSON.stringify(net, null, 2) + "\n");
  ' "$1" "$2"
}

gitleaks detect --source "$ROOT" --log-opts="$REF" --redact \
  --report-format json --report-path "$RAW/gitleaks-defaut.json" > /dev/null 2>&1 || true
gitleaks detect --source "$ROOT" --config "$GITLEAKS_CONFIG" --log-opts="$REF" --redact \
  --report-format json --report-path "$RAW/gitleaks-projet.json" > /dev/null 2>&1 || true
for f in gitleaks-defaut gitleaks-projet; do
  [ -f "$RAW/$f.json" ] || { echo "Rapport Gitleaks manquant : $f" >&2; exit 1; }
done
nettoyer_gitleaks "$RAW/gitleaks-defaut.json" "$OUT/gitleaks-$LABEL.json"
nettoyer_gitleaks "$RAW/gitleaks-projet.json" "$OUT/gitleaks-regles-fixit-$LABEL-redacted.json"

# --- 6. Trivy : failles dans les fichiers de dépendances ------------------
if have trivy; then
  ( cd "$WORK" && trivy fs --no-progress --output "$ROOT/$OUT/trivy-fs-$LABEL.txt" . ) || true
else
  docker run --rm -v "$WORK:/src" -v "$ROOT/$OUT:/results" "$TRIVY_IMAGE" \
    fs --no-progress --output "/results/trivy-fs-$LABEL.txt" /src || true
fi

# --- 7. Semgrep : règles OWASP Top Ten ------------------------------------
if have semgrep; then
  ( cd "$WORK" && semgrep scan --config p/owasp-top-ten --metrics=off --json \
      --output "$ROOT/$OUT/semgrep-owasp-top-ten-$LABEL.json" . ) || true
else
  docker run --rm --volume "$WORK:/src" --volume "$ROOT/$OUT:/results" "$SEMGREP_IMAGE" \
    semgrep scan --config p/owasp-top-ten --metrics=off --json \
    --output "/results/semgrep-owasp-top-ten-$LABEL.json" /src || true
fi
for f in trivy-fs-$LABEL.txt semgrep-owasp-top-ten-$LABEL.json; do
  [ -s "$OUT/$f" ] || { echo "Rapport manquant ou vide : $OUT/$f" >&2; exit 1; }
done

# --- Résumé ---------------------------------------------------------------
compter() { node -e '
  const j = JSON.parse(require("fs").readFileSync(process.argv[1], "utf8"));
  console.log(Array.isArray(j) ? j.length : (j.results || []).length);' "$1"; }

echo "--- Résumé ($REF) ---"
echo "Gitleaks, règles par défaut : $(compter "$OUT/gitleaks-$LABEL.json") détection(s)"
echo "Gitleaks, règles du projet  : $(compter "$OUT/gitleaks-regles-fixit-$LABEL-redacted.json") détection(s)"
echo "Semgrep OWASP Top Ten       : $(compter "$OUT/semgrep-owasp-top-ten-$LABEL.json") finding(s)"
echo "npm audit (tous paquets)    : $(grep -E '^[0-9]+ vulnerabilities' "$OUT/npm-audit-$LABEL.txt" || echo 'voir le rapport')"
echo "Fichiers produits dans $OUT :"
ls -1 "$OUT" | sed 's/^/  /'
