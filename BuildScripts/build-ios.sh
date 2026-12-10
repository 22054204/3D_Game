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

mkdir -p "$PROJECT_ROOT/Logs" "$PROJECT_ROOT/Builds/iOS/XcodeProject"
"$UNITY_BIN" -batchmode -quit -projectPath "$PROJECT_ROOT" \
  -buildTarget iOS \
  -executeMethod ProjectFreedom.Editor.ProjectFreedomBuildMethods.ExportIosXcode \
  -logFile "$PROJECT_ROOT/Logs/build-ios.log"

echo "Xcode project exported to $PROJECT_ROOT/Builds/iOS/XcodeProject. Open Unity-iPhone.xcodeproj in Xcode on macOS to sign and deploy."
