#!/usr/bin/env bash
# Copies the local Postgres settings from .env into .NET user secrets
# (ConnectionStrings:Default). Re-run whenever .env changes.
# The API and Worker share one UserSecretsId, so setting it once covers both.
set -euo pipefail

repo_root="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
env_file="$repo_root/.env"

if [[ ! -f "$env_file" ]]; then
  echo "No .env file found. Run: cp .env.example .env; then set POSTGRES_PASSWORD" >&2
  exit 1
fi

# Load .env and export every variable it assigns. This runs in the script's own
# process, so nothing leaks into the calling shell.
set -a
# shellcheck source=/dev/null
. "$env_file"
set +a

: "${POSTGRES_PASSWORD:?POSTGRES_PASSWORD is empty in .env}"

connection_string="Host=localhost;Port=5432;Database=${POSTGRES_DB:-cocia};Username=${POSTGRES_USER:-cocia};Password=${POSTGRES_PASSWORD}"

dotnet user-secrets set "ConnectionStrings:Default" "$connection_string" \
  --project "$repo_root/apps/api/Cocia.Api" > /dev/null

echo "Set ConnectionStrings:Default in user secrets (shared by Cocia.Api and Cocia.Worker)."
