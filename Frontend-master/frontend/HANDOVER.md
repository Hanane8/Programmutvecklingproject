# Handover — Frontend CI/CD

Kort checklist för drift och vidare hantering av frontend CI/CD.

- **Repo-filer att känna till**: `.gitea/workflows/frontend-ci.yml`, `deploy/deploy.sh`, `deploy/rollback.sh`, `deploy/nginx/viskanna-frontend.conf`, `DEPLOY-README.md`.
- **Secrets (läggs i Gitea repo secrets)**:
  - `DEPLOY_HOST`, `DEPLOY_USER`, `DEPLOY_PATH`, `DEPLOY_SSH_KEY` (private key, base64 eller raw).
- **Server — one-time setup**:
  1. Skapa deploy-path och sätt ägare (byt `ubuntu` vid behov):

     ```bash
     sudo mkdir -p /var/www/viskanna-frontend
     sudo chown -R ubuntu:ubuntu /var/www/viskanna-frontend
     ```

  2. Lägg deploy-public-key i deploy-användarens `~/.ssh/authorized_keys` och sätt rätt behörigheter.
  3. Installera nginx och kopiera `deploy/nginx/viskanna-frontend.conf` till `/etc/nginx/sites-available/`.

- **(Rekommenderat)** tillåt icke-interaktiv reload av nginx för deploy-användaren genom att lägga till `/etc/sudoers.d/deploy-nginx` med:

  ```text
  deploy-user ALL=(root) NOPASSWD: /bin/systemctl reload nginx
  ```

- **Manuell deploy/test**:

  ```bash
  # på devmaskin med repo
  DEPLOY_HOST=1.2.3.4 DEPLOY_USER=ubuntu DEPLOY_PATH=/var/www/viskanna-frontend DEPLOY_SSH_KEY="$(cat ~/.ssh/id_rsa | base64)" ./deploy/deploy.sh
  ```

- **Rollback**: kör `deploy/rollback.sh` med samma `DEPLOY_*`-envs eller kör `ln -sfn <previous_release> current` på servern.

- **Verifiering**: CI injicerar en `<!-- deploy-check TIMESTAMP -->` i `index.html` — kontrollera med `curl` mot site-root.

- **Kontakt / support**: Om något går fel, kolla CI-jobbloggar i Gitea samt remote `/var/www/viskanna-frontend/releases` och `current` symlink.

Kort och gott: allt är satt upp — lägg till secrets och kör en ny push på `master` för automatisk deploy.
