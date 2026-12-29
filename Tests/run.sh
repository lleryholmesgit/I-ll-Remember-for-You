#!/bin/bash
set -euo pipefail
cd "$(dirname "$0")/.."
unity="${UNITY_ROOT:-/Applications/Unity/Hub/Editor/6000.3.24f1/Unity.app/Contents}"
mono="$unity/Resources/Scripting/MonoBleedingEdge"
out="$(mktemp -d)/Routes.exe"
"$mono/bin/mono" "$mono/lib/mono/4.5/csc.exe" -nologo -langversion:8.0 -optimize+ \
 -r:System.Numerics.dll -define:PORCH_CHECKS -out:"$out" Assets/Scripts/Game/*.cs Tests/*.cs
"$mono/bin/mono" "$out" "$@"
