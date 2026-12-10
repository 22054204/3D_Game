#!/usr/bin/env bash
set -euo pipefail

SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
PROJECT_ROOT="$(cd "$SCRIPT_DIR/.." && pwd)"
PINNED_VERSION="$(grep -E '^m_EditorVersion:' "$PROJECT_ROOT/ProjectSettings/ProjectVersion.txt" | awk '{print $2}' | tr -d '\r')"
UNITY_BIN="${UNITY_PATH:-/Applications/Unity/Hub/Editor/$PINNED_VERSION/Unity.app/Contents/MacOS/Unity}"

if [[ ! -x "$UNITY_BIN" ]]; then
  echo "ERROR: Unity executable not found at $UNITY_BIN." >&2
  exit 1
fi

mkdir -p "$PROJECT_ROOT/Logs" "$PROJECT_ROOT/Builds/macOS"
"$UNITY_BIN" -batchmode -quit -projectPath "$PROJECT_ROOT" \
  -buildTarget OSXUniversal \
  -executeMethod ProjectFreedom.Editor.ProjectFreedomBuildMethods.BuildMacOS \
  -logFile "$PROJECT_ROOT/Logs/build-macos.log"

APP_PATH="$PROJECT_ROOT/Builds/macOS/ProjectFreedom.app"
if [[ ! -d "$APP_PATH" ]]; then
  echo "ERROR: Missing macOS .app bundle at $APP_PATH" >&2
  exit 1
fi

ditto -c -k --sequesterRsrc --keepParent "$APP_PATH" "$PROJECT_ROOT/Builds/ProjectFreedom-macOS.zip"
echo "macOS build packaged at $PROJECT_ROOT/Builds/ProjectFreedom-macOS.zip"
