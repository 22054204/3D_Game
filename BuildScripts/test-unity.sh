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

mkdir -p "$PROJECT_ROOT/Logs" "$PROJECT_ROOT/TestResults"
for MODE in EditMode PlayMode; do
  "$UNITY_BIN" -batchmode -projectPath "$PROJECT_ROOT" -runTests -testPlatform "$MODE" \
    -testResults "$PROJECT_ROOT/TestResults/$MODE-results.xml" \
    -logFile "$PROJECT_ROOT/Logs/test-$MODE-mac.log"
done
echo "All EditMode and PlayMode tests passed."
