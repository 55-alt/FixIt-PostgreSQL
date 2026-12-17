#!/usr/bin/env bash
# scripts/mesure-metriques-oo.sh
# Tâche M10 : rejoue les mesures orientées objet (Lizard + règles d'analyseur
# Roslyn CA1501, CA1502, CA1505, CA1506) sur un tag ou un commit donné, sans
# toucher à l'arbre de travail (extraction par `git archive` dans un dossier
# temporaire).
#
# Usage : scripts/mesure-metriques-oo.sh [REF] [LABEL]
#   REF   : tag ou commit à mesurer          (défaut : v0-baseline)
#   LABEL : sous-dossier de docs/mesures/    (défaut : déduit de REF,
#           v0-baseline -> v0, v1-final -> v1)
#
# Prérequis : git, tar, Python + Lizard (pip install lizard), SDK .NET (dotnet)
# avec accès réseau pour la restauration NuGet.
# Fins de ligne : ce fichier doit rester en LF (voir .gitattributes).

set -euo pipefail

REF="${1:-v0-baseline}"
LABEL="${2:-${REF%%-*}}"

API_DIR="FixIt.API"            # projet backend C#
WEB_DIR="fixit-frontend/src"   # sources du frontend TypeScript
CCN_SEUIL_LIZARD=9             # lizard -C 9 signale CCN >= 10 (contrat : CCN < 10)

ROOT="$(git rev-parse --show-toplevel)"
cd "$ROOT"
OUT="docs/mesures/$LABEL"

git rev-parse --verify --quiet "${REF}^{commit}" >/dev/null \
  || { echo "Référence introuvable : $REF" >&2; exit 1; }
SHA="$(git rev-parse "${REF}^{commit}")"

# --- Outils ---------------------------------------------------------------
if command -v lizard >/dev/null 2>&1; then
  LIZARD=(lizard)
elif command -v python3 >/dev/null 2>&1; then
  LIZARD=(python3 -m lizard)
elif command -v python >/dev/null 2>&1; then
  LIZARD=(python -m lizard)
else
  echo "Lizard introuvable (pip install lizard)" >&2; exit 1
fi
command -v dotnet >/dev/null 2>&1 || { echo "dotnet introuvable (SDK .NET requis)" >&2; exit 1; }
LIZARD_VERSION="$("${LIZARD[@]}" --version 2>&1 | head -1)"
DOTNET_VERSION="$(dotnet --version)"

# --- Extraction propre de la référence ------------------------------------
WORK="$(mktemp -d)"
trap 'rm -rf "$WORK"' EXIT
mkdir -p "$OUT"
git archive "$SHA" | tar -x -C "$WORK"
[ -d "$WORK/$API_DIR" ] || { echo "Dossier $API_DIR absent de $REF" >&2; exit 1; }

echo "Mesure de $REF (commit $SHA) -> $OUT"

# --- Environnement --------------------------------------------------------
{
  echo "date_utc=$(date -u +%Y-%m-%dT%H:%M:%SZ)"
  echo "ref=$REF"
  echo "commit=$SHA"
  echo "lizard=$LIZARD_VERSION"
  echo "dotnet_sdk=$DOTNET_VERSION"
  echo "systeme=$(uname -s)"
} > "$OUT/environnement-$LABEL.txt"

# --- Comptage des tests (avant tout build, pour ne pas voir bin/obj) -----
(
  cd "$WORK"
  {
    echo "ref=$REF commit=$SHA"
    echo "fichiers_cs=$(find . -name '*.cs' -not -path '*/bin/*' -not -path '*/obj/*' -not -path '*/node_modules/*' | wc -l | tr -d ' ')"
    echo "fact_theory=$(grep -rEh '\[(Fact|Theory)\]' --include='*.cs' . 2>/dev/null | wc -l | tr -d ' ')"
    echo "projets_test_csproj=$(find . -name '*Test*.csproj' -not -path '*/node_modules/*' | wc -l | tr -d ' ')"
    echo "fichiers_spec_ts=$(find "$WEB_DIR" -name '*.spec.ts' 2>/dev/null | wc -l | tr -d ' ')"
    echo "it_dans_spec_ts=$(grep -rEoh '\bit\(' --include='*.spec.ts' "$WEB_DIR" 2>/dev/null | wc -l | tr -d ' ')"
  } > "$ROOT/$OUT/tests-comptage-$LABEL.txt"
)

# --- Lizard ---------------------------------------------------------------
# Lizard retourne un code non nul quand il signale des fonctions : on contrôle
# donc la présence du résumé plutôt que le code de sortie.
cd "$WORK"
run_lizard() {  # $1 = fichier de sortie, puis arguments de lizard
  local out="$1"; shift
  "${LIZARD[@]}" "$@" > "$ROOT/$out" || true
}
run_lizard "$OUT/lizard-cs-ccn9.txt" "$API_DIR" -l csharp -C "$CCN_SEUIL_LIZARD"
run_lizard "$OUT/lizard-cs.csv"      "$API_DIR" -l csharp --csv
run_lizard "$OUT/lizard-ts-ccn9.txt" "$WEB_DIR" -l typescript -x "*.spec.ts" -C "$CCN_SEUIL_LIZARD"
run_lizard "$OUT/lizard-ts.csv"      "$WEB_DIR" -l typescript -x "*.spec.ts" --csv
grep -q "file analyzed" "$ROOT/$OUT/lizard-cs-ccn9.txt" \
  || { echo "Sortie Lizard C# inattendue" >&2; exit 1; }
grep -q "file analyzed" "$ROOT/$OUT/lizard-ts-ccn9.txt" \
  || { echo "Sortie Lizard TypeScript inattendue" >&2; exit 1; }

# --- Roslyn : règles d'analyseur du SDK -----------------------------------
# Les seuils sont volontairement abaissés pour que chaque symbole soit signalé
# avec sa valeur : ce ne sont PAS les seuils du contrat qualité.
export DOTNET_CLI_UI_LANGUAGE=en DOTNET_NOLOGO=1 DOTNET_CLI_TELEMETRY_OPTOUT=1 VSLANG=1033
cd "$WORK/$API_DIR"
CSPROJ="$(basename "$API_DIR").csproj"

printf 'CA1501: 0\nCA1502: 1\nCA1505: 101\nCA1506(Type): 1\nCA1506(Method): 1\n' > CodeMetricsConfig.txt
printf 'root = true\n[*.cs]\ndotnet_diagnostic.CA1501.severity = warning\ndotnet_diagnostic.CA1502.severity = warning\ndotnet_diagnostic.CA1505.severity = warning\ndotnet_diagnostic.CA1506.severity = warning\n' > .editorconfig
sed -i 's#</Project>#  <ItemGroup><AdditionalFiles Include="CodeMetricsConfig.txt" /></ItemGroup>\n</Project>#' "$CSPROJ"

if ! dotnet build --no-incremental > "$WORK/build.txt" 2>&1; then
  tail -30 "$WORK/build.txt" >&2
  echo "Build en échec : mesure Roslyn impossible" >&2
  exit 1
fi
cp "$WORK/build.txt" "$ROOT/$OUT/roslyn-build-complet-$LABEL.txt"

# Extraction des valeurs entre apostrophes (indépendante de la langue du message).
# CA1501 : symbole, profondeur, seuil, classe de base
# CA1502 : symbole, CCN, seuil
# CA1505 : symbole, indice de maintenabilité, seuil
# CA1506 : symbole, types couplés, espaces de noms, seuil
{
  echo '"regle","fichier","symbole","v1","v2","v3"'
  grep -E 'warning CA(1501|1502|1505|1506):' "$WORK/build.txt" | tr -d '\r' | sort -u | awk '
    {
      line = $0
      match(line, /warning CA[0-9]+/)
      rule = substr(line, RSTART + 8, RLENGTH - 8)
      pre = line
      sub(/\([0-9]+,[0-9]+\):.*/, "", pre)
      n = split(pre, parts, /[\\\/]/)
      file = parts[n]
      split(line, q, "\047")
      printf "\"%s\",\"%s\",\"%s\",\"%s\",\"%s\",\"%s\"\n", rule, file, q[2], q[4], q[6], q[8]
    }'
} > "$ROOT/$OUT/roslyn-regles-$LABEL.csv"

# --- Résumé ---------------------------------------------------------------
cd "$ROOT"
echo "--- Résumé ($REF) ---"
echo "Lizard $LIZARD_VERSION, SDK .NET $DOTNET_VERSION"
for r in CA1501 CA1502 CA1505 CA1506; do
  printf '%s : %s lignes\n' "$r" "$(grep -c "^\"$r\"" "$OUT/roslyn-regles-$LABEL.csv" || true)"
done
echo "Fichiers produits dans $OUT :"
ls -1 "$OUT" | sed 's/^/  /'
