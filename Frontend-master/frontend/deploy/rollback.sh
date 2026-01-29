#!/usr/bin/env bash
set -euo pipefail

DEPLOY_HOST=${DEPLOY_HOST:-}
DEPLOY_USER=${DEPLOY_USER:-}
DEPLOY_PATH=${DEPLOY_PATH:-}

if [ -z "$DEPLOY_HOST" ] || [ -z "$DEPLOY_USER" ] || [ -z "$DEPLOY_PATH" ]; then
  echo "Missing DEPLOY_HOST/DEPLOY_USER/DEPLOY_PATH"
  exit 1
fi

SSH_OPTS=( -i ~/.ssh/deploy_key -o StrictHostKeyChecking=no -o BatchMode=yes -o ConnectTimeout=10 )

echo "Connecting to ${DEPLOY_USER}@${DEPLOY_HOST} to perform rollback"

# Find the second-most-recent release and point current at it
ssh ${SSH_OPTS[*]} ${DEPLOY_USER}@${DEPLOY_HOST} "cd '${DEPLOY_PATH}/releases' && PREV_DIR=\$(ls -1dt */ 2>/dev/null | sed -n '2p' | sed 's:/$::') || PREV_DIR=\"\"; if [ -n \"\$PREV_DIR\" ]; then ln -sfn '${DEPLOY_PATH}/releases/\$PREV_DIR' '${DEPLOY_PATH}/current' && echo 'Rolled back to '\$PREV_DIR; else echo 'No previous release to roll back to'; fi"
