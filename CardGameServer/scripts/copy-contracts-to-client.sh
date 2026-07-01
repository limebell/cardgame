#!/usr/bin/env bash
set -euo pipefail

SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
REPO_ROOT="$(cd "$SCRIPT_DIR/.." && pwd)"
PROJECT_PATH="$REPO_ROOT/CardGame.Contracts/CardGame.Contracts.csproj"
TARGET_DIR="$REPO_ROOT/../CardGameClient/Assets/Plugins"

CONFIGURATION="Debug"
SKIP_BUILD=false

usage() {
  cat <<'EOF'
Usage: copy-contracts-to-client.sh [options]

Build CardGame.Contracts and copy the output to CardGameClient/Assets/Plugins.

Options:
  -c, --configuration <Debug|Release>  Build configuration (default: Debug)
  --no-build                           Skip build and copy existing artifacts
  -h, --help                           Show this help message
EOF
}

while [[ $# -gt 0 ]]; do
  case "$1" in
    -c|--configuration)
      CONFIGURATION="${2:-}"
      shift 2
      ;;
    --no-build)
      SKIP_BUILD=true
      shift
      ;;
    -h|--help)
      usage
      exit 0
      ;;
    *)
      echo "Unknown option: $1" >&2
      usage >&2
      exit 1
      ;;
  esac
done

SOURCE_DIR="$REPO_ROOT/CardGame.Contracts/bin/$CONFIGURATION/netstandard2.1"
ARTIFACTS=(
  "CardGame.Contracts.dll"
  "CardGame.Contracts.pdb"
  "CardGame.Contracts.deps.json"
)

if [[ "$SKIP_BUILD" == false ]]; then
  echo "Building CardGame.Contracts ($CONFIGURATION)..."
  dotnet build "$PROJECT_PATH" --configuration "$CONFIGURATION" --no-restore 2>/dev/null \
    || dotnet build "$PROJECT_PATH" --configuration "$CONFIGURATION"
fi

if [[ ! -d "$TARGET_DIR" ]]; then
  echo "Target directory not found: $TARGET_DIR" >&2
  exit 1
fi

for artifact in "${ARTIFACTS[@]}"; do
  source_file="$SOURCE_DIR/$artifact"
  if [[ ! -f "$source_file" ]]; then
    echo "Build artifact not found: $source_file" >&2
    exit 1
  fi

  cp "$source_file" "$TARGET_DIR/$artifact"
  echo "Copied $artifact"
done

echo "Done. Artifacts copied to: $TARGET_DIR"
