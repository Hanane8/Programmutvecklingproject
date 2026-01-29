Start-Process powershell "-NoExit kubectl port-forward service/gateway 5000:80"
Start-Process powershell "-NoExit kubectl port-forward service/frontend 8080:80"

Start-Process "http://localhost:8080"
