#!/usr/bin/env bash
# Builds the sample repo, with its git history, from the plain files in sample-repo/.
# Usage: create-sample-repo.sh <sample-repo folder> <target folder>
set -euo pipefail
src=$(cd "$1" && pwd)
dst=$2

mkdir -p "$dst"
cp -R "$src/main/." "$dst/"
cd "$dst"
git init -q -b main
git add -A
git commit -q -m "Sample order service"

# ORD-2 starts half-way: the design is written, the plan is ready, there is no code yet.
git switch -q -c feature/ORD-2-free-shipping-design
cp -R "$src/ORD-2-design/." .
git add -A
git commit -q -m "Design ORD-2: free shipping"
git switch -q main

mkdir -p .megapowers/plans
echo '*' > .megapowers/.gitignore
cp "$src/ORD-2-plan/feature-ORD-2-free-shipping.md" .megapowers/plans/
