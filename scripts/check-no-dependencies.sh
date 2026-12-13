#!/usr/bin/env bash
# Packs the package and fails if its nuspec declares any dependency: it promises to need nothing
# but the base class library. Run from anywhere.
set -euo pipefail

root="$(cd "$(dirname "$0")/.." && pwd)"
feed="$root/artifacts/check"
project="$(find "$root/src" -mindepth 2 -maxdepth 2 -name '*.csproj' | head -n 1)"
id="$(basename "$project" .csproj)"

rm -rf "$feed"
dotnet pack "$project" --configuration Release --output "$feed" -v quiet

nuspec="$(unzip -p "$feed/$id".*[0-9].nupkg '*.nuspec')"
if grep -q '<dependency ' <<<"$nuspec"; then
  echo "$id declares a dependency:" >&2
  grep '<dependency ' <<<"$nuspec" >&2
  exit 1
fi
echo "$id has no dependencies."
