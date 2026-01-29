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
  echo "Switching symlink to new release"
  PREV=$(ssh ${SSH_OPTS[*]} "${DEPLOY_USER}@${DEPLOY_HOST}" "readlink -f '${DEPLOY_PATH}/current' 2>/dev/null || true") || PREV=
  ssh ${SSH_OPTS[*]} "${DEPLOY_USER}@${DEPLOY_HOST}" "mkdir -p '${DEPLOY_PATH}/releases' && ln -sfn '${RELEASE_DIR}' '${DEPLOY_PATH}/current'"
  echo "Injected deploy marker"
  DEPLOY_MARK="<!-- deploy-check $(date -u '+%Y-%m-%d %H:%M UTC') -->"
  ssh ${SSH_OPTS[*]} ${DEPLOY_USER}@${DEPLOY_HOST} "if [ -f '${DEPLOY_PATH}/current/index.html' ]; then if grep -q 'deploy-check' '${DEPLOY_PATH}/current/index.html'; then sed -i.bak -E \"s/<!-- deploy-check.*-->/$(echo \"${DEPLOY_MARK}\" | sed 's/[\\"\&/]/\\&/g')/\" '${DEPLOY_PATH}/current/index.html'; else echo \"${DEPLOY_MARK}\" >> '${DEPLOY_PATH}/current/index.html'; fi; fi"
  echo "Health check: http://${DEPLOY_HOST}${HEALTH_PATH}"
  if curl -sS --max-time 10 "http://${DEPLOY_HOST}${HEALTH_PATH}" | grep -q deploy-check; then
    echo "Health check passed"
    ssh ${SSH_OPTS[*]} "${DEPLOY_USER}@${DEPLOY_HOST}" "cd '${DEPLOY_PATH}/releases' && ls -1dt */ 2>/dev/null | tail -n +$((KEEP_RELEASES+1)) | xargs -r rm -rf || true"
    exit 0
  else
    echo "Health check failed after deploy"
    if [ -n "$PREV" ]; then
      echo "Reverting to previous release: $PREV"
      ssh ${SSH_OPTS[*]} "${DEPLOY_USER}@${DEPLOY_HOST}" "ln -sfn '$PREV' '${DEPLOY_PATH}/current'"
      exit 2
    fi
    exit 2
  fi

else
  echo "No 'dist' directory found. This deploy script is a safe template."
  echo "If you want automatic docker-based deploys, add a script to build/push images or implement server-side pull."
  echo "Example manual steps: build image, push to registry, ssh to host and run 'docker pull' + 'docker-compose up -d'."
  exit 0
fi
