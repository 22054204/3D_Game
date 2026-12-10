#!/usr/bin/env bash
set -euo pipefail

SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
PROJECT_ROOT="$(cd "$SCRIPT_DIR/.." && pwd)"
PINNED_VERSION="$(grep -E '^m_EditorVersion:' "$PROJECT_ROOT/ProjectSettings/ProjectVersion.txt" | awk '{print $2}' | tr -d '\r')"
UNITY_BIN="${UNITY_PATH:-/Applications/Unity/Hub/Editor/$PINNED_VERSION/Unity.app/Contents/MacOS/Unity}"

if [[ ! -x "$UNITY_BIN" ]]; then
  echo "ERROR: Unity executable not found at $UNITY_BIN. Set UNITY_PATH env var." >&2
  exit 1
fi

mkdir -p "$PROJECT_ROOT/Logs"
"$UNITY_BIN" -batchmode -quit -projectPath "$PROJECT_ROOT" \
  -executeMethod ProjectFreedom.Editor.ProjectFreedomProjectGenerator.GenerateAllFromBatchmode \
  -logFile "$PROJECT_ROOT/Logs/setup-mac.log"

echo "Project setup & generation succeeded."
