#!/usr/bin/env bash
set -euo pipefail

DEPLOY_HOST=${DEPLOY_HOST:-}
DEPLOY_USER=${DEPLOY_USER:-}
DEPLOY_PATH=${DEPLOY_PATH:-}
HEALTH_PATH=${HEALTH_PATH:-/}
KEEP_RELEASES=${KEEP_RELEASES:-5}

if [ -z "$DEPLOY_HOST" ] || [ -z "$DEPLOY_USER" ] || [ -z "$DEPLOY_PATH" ]; then
  echo "Missing DEPLOY_HOST/DEPLOY_USER/DEPLOY_PATH"
  exit 1
fi

SSH_OPTS=( -i ~/.ssh/deploy_key -o StrictHostKeyChecking=no -o BatchMode=yes -o ConnectTimeout=10 )

TS=$(date -u +%Y%m%d%H%M%S)
RELEASE_DIR="$DEPLOY_PATH/releases/$TS"

echo "Deploying to ${DEPLOY_USER}@${DEPLOY_HOST}:${RELEASE_DIR}"

ssh ${SSH_OPTS[*]} ${DEPLOY_USER}@${DEPLOY_HOST} "mkdir -p '${DEPLOY_PATH}/releases' '${RELEASE_DIR}'"

if [ -d "dist" ]; then
  rsync -az --delete -e "ssh ${SSH_OPTS[*]}" dist/ "${DEPLOY_USER}@${DEPLOY_HOST}:${RELEASE_DIR}/"
  PREV=$(ssh ${SSH_OPTS[*]} "${DEPLOY_USER}@${DEPLOY_HOST}" "readlink -f '${DEPLOY_PATH}/current' 2>/dev/null || true") || PREV=
  ssh ${SSH_OPTS[*]} "${DEPLOY_USER}@${DEPLOY_HOST}" "mkdir -p '${DEPLOY_PATH}/releases' && ln -sfn '${RELEASE_DIR}' '${DEPLOY_PATH}/current'"
  echo "Deployed dist to ${RELEASE_DIR}"
  exit 0
else
  echo "No 'dist' directory found. See README or implement docker image pull on server."
  exit 0
fi
