#!/usr/bin/env bash
set -euo pipefail

REPO_ROOT="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
export DOTNET_ROOT="$REPO_ROOT/.dotnet"
export PATH="$DOTNET_ROOT:$PATH"

echo "DOTNET_ROOT=$DOTNET_ROOT"
dotnet --version
