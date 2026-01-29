# Frontend CI/CD — Deployment instructions

This project uses the CI workflow `.gitea/workflows/frontend-ci.yml` to build and (optionally) deploy the `dist/` output to a server via `rsync` over SSH.

What you must do to finish CI/CD

- Add these **repository secrets** in Gitea (Repository → Settings → Actions → Secrets):
  - `DEPLOY_HOST` — target host IP or hostname (e.g. `172.31.31.32`)
  - `DEPLOY_USER` — user on target host with write access to the deploy path (e.g. `ubuntu`)
  - `DEPLOY_PATH` — full path where `dist/` should be copied (e.g. `/var/www/viskanna-frontend`)
  - `DEPLOY_SSH_KEY` — **private SSH key** for the `DEPLOY_USER` (PEM/openssh private key text)

Recommended sudo configuration for non-interactive reloads (optional)

If you want CI to be able to reload `nginx` on the remote host without an interactive password prompt, allow the deploy user to run the specific command without a password. On the target host (run as root or with sudo) add a file in `/etc/sudoers.d/` such as `/etc/sudoers.d/deploy-nginx` with the following content (replace `deploy-user`):

```text
deploy-user ALL=(root) NOPASSWD: /bin/systemctl reload nginx
```

This is more secure than allowing full passwordless sudo. The workflow / `deploy/deploy.sh` will attempt a non-interactive reload (`sudo -n systemctl reload nginx`) and will continue gracefully if it's not allowed.

Server-side one-time setup (on the target host)

1. Create the deploy directory and set ownership:

```sh
sudo mkdir -p /var/www/viskanna-frontend
sudo chown -R <deploy-user>:<deploy-user> /var/www/viskanna-frontend
```

2. Place the deploy user's public key (corresponding to `DEPLOY_SSH_KEY`) into `~/.ssh/authorized_keys` for the deploy user.

3. Install and enable a web server (nginx recommended) and use the example config in `deploy/nginx/viskanna-frontend.conf`.

Example nginx steps:

```sh
sudo apt update
sudo apt install -y nginx
sudo mkdir -p /var/www/viskanna-frontend
sudo chown -R <deploy-user>:<deploy-user> /var/www/viskanna-frontend
sudo cp deploy/nginx/viskanna-frontend.conf /etc/nginx/sites-available/viskanna-frontend.conf
sudo ln -s /etc/nginx/sites-available/viskanna-frontend.conf /etc/nginx/sites-enabled/
sudo nginx -t && sudo systemctl reload nginx
```

CI behavior

- The workflow builds on every push to `master` and `dev` branches. On `master` pushes the build job will attempt to deploy (it will skip if secrets are missing).
- The deploy step uses `rsync` over SSH and performs a simple health check that `index.html` exists on the remote path.

Optional improvements

- Keep previous releases (timestamped directories) and symlink `current` → `release` to allow quick rollbacks.
- Add a more comprehensive health check (HTTP status + content) and a retry/backoff strategy in the workflow.
- Use a secure artifact store (S3 or internal) + separate deploy job if you need build/deploy separation on GHES.

If you want, I can add a small `deploy/rollback.sh` script and a more advanced health-check step. Tell me which option you prefer.
