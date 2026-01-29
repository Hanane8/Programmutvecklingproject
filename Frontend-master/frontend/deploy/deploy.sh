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

# Ensure remote parent dirs exist then rsync local dist to remote release dir
ssh ${SSH_OPTS[*]} ${DEPLOY_USER}@${DEPLOY_HOST} "mkdir -p '${DEPLOY_PATH}/releases' '${RELEASE_DIR}'"
rsync -az --delete -e "ssh ${SSH_OPTS[*]}" dist/ "${DEPLOY_USER}@${DEPLOY_HOST}:${RELEASE_DIR}/"

echo "Switching symlink to new release"
# Capture previous target
PREV=$(ssh ${SSH_OPTS[*]} "${DEPLOY_USER}@${DEPLOY_HOST}" "readlink -f '${DEPLOY_PATH}/current' 2>/dev/null || true") || PREV=

# Switch symlink to new release
ssh ${SSH_OPTS[*]} "${DEPLOY_USER}@${DEPLOY_HOST}" "mkdir -p '${DEPLOY_PATH}/releases' && ln -sfn '${RELEASE_DIR}' '${DEPLOY_PATH}/current'"

# Remove any legacy top-level index.html that could be served by older site config
ssh ${SSH_OPTS[*]} "${DEPLOY_USER}@${DEPLOY_HOST}" "if [ -f '${DEPLOY_PATH}/index.html' ]; then rm -f '${DEPLOY_PATH}/index.html' || true; fi || true"

echo "Waiting briefly for server to serve new release..."
sleep 2

# Inject a deploy-check marker into the deployed index.html so HTTP reflects deploy time
DEPLOY_MARK="<!-- deploy-check $(date -u '+%Y-%m-%d %H:%M UTC') -->"
echo "Injecting deploy marker: $DEPLOY_MARK"
ssh ${SSH_OPTS[*]} ${DEPLOY_USER}@${DEPLOY_HOST} "if [ -f '${DEPLOY_PATH}/current/index.html' ]; then if grep -q 'deploy-check' '${DEPLOY_PATH}/current/index.html'; then sed -i.bak -E \"s/<!-- deploy-check.*-->/$(echo \"${DEPLOY_MARK}\" | sed 's/[\\\"\&/]/\\&/g')/\" '${DEPLOY_PATH}/current/index.html'; else echo \"${DEPLOY_MARK}\" >> '${DEPLOY_PATH}/current/index.html'; fi; fi"

# Try to reload nginx to ensure new config / content is picked up. Non-interactive sudo may fail in CI; that's OK.
echo "Attempting to reload nginx (non-interactive sudo) on remote host"
ssh ${SSH_OPTS[*]} ${DEPLOY_USER}@${DEPLOY_HOST} "sudo -n systemctl reload nginx 2>/dev/null || echo 'NGINX_RELOAD_FAILED'"

echo "Health check: http://${DEPLOY_HOST}${HEALTH_PATH}"
if curl -sS --max-time 10 "http://${DEPLOY_HOST}${HEALTH_PATH}" | grep -q deploy-check; then
  echo "Health check passed"
  # cleanup old releases
  echo "Cleaning up old releases (keeping ${KEEP_RELEASES})"
  ssh ${SSH_OPTS[*]} "${DEPLOY_USER}@${DEPLOY_HOST}" "cd '${DEPLOY_PATH}/releases' && ls -1dt */ 2>/dev/null | tail -n +$((KEEP_RELEASES+1)) | xargs -r rm -rf || true"
  exit 0
else
  echo "Health check failed, attempting rollback"
  # Try one reload and re-check once before rolling back
  echo "Retrying: attempt remote nginx reload and re-checking health"
  ssh ${SSH_OPTS[*]} ${DEPLOY_USER}@${DEPLOY_HOST} "sudo -n systemctl reload nginx 2>/dev/null || echo 'NGINX_RELOAD_FAILED'"
  if curl -sS --max-time 10 "http://${DEPLOY_HOST}${HEALTH_PATH}" | grep -q deploy-check; then
    echo "Health check passed after reload"
    echo "Cleaning up old releases (keeping ${KEEP_RELEASES})"
    ssh ${SSH_OPTS[*]} "${DEPLOY_USER}@${DEPLOY_HOST}" "cd '${DEPLOY_PATH}/releases' && ls -1dt */ 2>/dev/null | tail -n +$((KEEP_RELEASES+1)) | xargs -r rm -rf || true"
    exit 0
  fi
  if [ -n "$PREV" ]; then
    echo "Reverting to previous release: $PREV"
    ssh ${SSH_OPTS[*]} "${DEPLOY_USER}@${DEPLOY_HOST}" "ln -sfn '$PREV' '${DEPLOY_PATH}/current'"
    echo "Rollback executed"
  else
    echo "No previous release to roll back to"
  fi
  exit 2
fi
