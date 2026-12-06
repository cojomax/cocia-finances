#!/usr/bin/env bash
# Creates a branch named bc/{type}/{xxx}-{description}, where {xxx} is the next
# free three-digit number for that type (see "Branching" in CLAUDE.md).
#
# The number is worked out from every branch name the repo has ever used:
#   - local branches
#   - remote branches (after a fetch)
#   - head branches of all GitHub pull requests, open, merged or closed, so
#     branches deleted after merge still count
#
# Usage:
#   scripts/new-branch.sh <type> <description>     create and switch to the branch
#   scripts/new-branch.sh -n <type> <description>  print the name only
#   scripts/new-branch.sh -l                        list the last number per type
set -euo pipefail

usage() {
  sed -n '2,15p' "${BASH_SOURCE[0]}" | sed 's/^# \{0,1\}//' >&2
  exit 1
}

dry_run=false
list=false
while getopts ":nlh" opt; do
  case "$opt" in
    n) dry_run=true ;;
    l) list=true ;;
    *) usage ;;
  esac
done
shift $((OPTIND - 1))

# Every branch name known locally, on the remote, or from GitHub PRs.
all_branch_names() {
  git fetch --quiet --prune origin 2>/dev/null || echo "warning: git fetch failed; using cached remote branches" >&2
  git for-each-ref --format='%(refname:lstrip=2)' refs/heads
  git for-each-ref --format='%(refname:lstrip=3)' refs/remotes/origin
  if command -v gh > /dev/null; then
    gh pr list --state all --limit 1000 --json headRefName --jq '.[].headRefName' 2>/dev/null \
      || echo "warning: gh pr list failed; deleted branches from past PRs are not counted" >&2
  else
    echo "warning: gh not installed; deleted branches from past PRs are not counted" >&2
  fi
}

# Prints "<type> <number>" for every bc/<type>/<NNN>-... name.
numbered() {
  all_branch_names | sed -nE 's#^bc/([a-z]+)/([0-9]{3})(-.*)?$#\1 \2#p' | sort -u
}

if $list; then
  numbered | awk '{ n = $2 + 0; if (n > max[$1]) max[$1] = n } END { for (t in max) printf "%-10s %03d\n", t, max[t] }' | sort
  exit 0
fi

[[ $# -eq 2 ]] || usage
type="$1"
description="$2"

if [[ ! "$type" =~ ^[a-z]+$ ]]; then
  echo "Type must be lowercase letters, e.g. chore, docs, feat, fix, bug." >&2
  exit 1
fi
if [[ ! "$description" =~ ^[a-z0-9]+(-[a-z0-9]+)*$ ]]; then
  echo "Description must be kebab-case, e.g. setup-docker." >&2
  exit 1
fi

last="$(numbered | awk -v t="$type" '$1 == t { n = $2 + 0; if (n > max) max = n } END { print max + 0 }')"
branch="$(printf 'bc/%s/%03d-%s' "$type" $((last + 1)) "$description")"

if $dry_run; then
  echo "$branch"
  exit 0
fi

git switch -c "$branch"
