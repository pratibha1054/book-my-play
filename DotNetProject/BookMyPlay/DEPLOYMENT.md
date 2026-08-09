# BookMyPlay - AWS EC2 Ubuntu Deployment Guide

This guide describes how to deploy the **BookMyPlay** .NET backend and React frontend to your AWS EC2 Ubuntu instance using the assigned Elastic IP `13.205.249.172`.

---

## 1. Update Frontend API Endpoint URLs

Before building, we need to update all instances of `http://localhost:8080` in the React frontend source code to point to your EC2 instance's IP: `http://13.205.249.172:8080`.

Open your local terminal (PowerShell or Bash) at the root of your project and run **one** of the following commands:

### Using PowerShell (Windows):
```powershell
Get-ChildItem -Path ".\frontend\bookmyplay\src" -Filter *.js -Recurse | ForEach-Object { (Get-Content $_.FullName) -replace 'http://localhost:8080', 'http://13.205.249.172:8080' | Set-Content $_.FullName }
Get-ChildItem -Path ".\frontend\bookmyplay\src" -Filter *.jsx -Recurse | ForEach-Object { (Get-Content $_.FullName) -replace 'http://localhost:8080', 'http://13.205.249.172:8080' | Set-Content $_.FullName }
```

### Using Bash (macOS/Linux):
```bash
find ./frontend/bookmyplay/src -type f \( -name "*.js" -o -name "*.jsx" \) -exec sed -i 's|http://localhost:8080|http://13.205.249.172:8080|g' {} +
```

---

## 2. Configure AWS Security Group

Ensure your EC2 Security Group allows the following **Inbound Rules**:

| Port Range | Protocol | Source | Description |
| :--- | :--- | :--- | :--- |
| `22` | TCP | `0.0.0.0/0` (or your IP) | SSH access |
| `80` | TCP | `0.0.0.0/0` | Web traffic (React Frontend via Nginx) |
| `8080` | TCP | `0.0.0.0/0` | ASP.NET Core Web API (Backend) |

---

## 3. Connect to your EC2 Instance

Use the provided SSH key `KeyPair.pem` located at the root of your project:

```bash
# Secure the key file permissions (Linux/macOS only)
chmod 400 KeyPair.pem

# SSH into the instance
ssh -i KeyPair.pem ubuntu@13.205.249.172
```

---

## 4. Install Dependencies on Ubuntu

Once logged into your EC2 instance, run the following commands to install .NET 8, MySQL Server, and Nginx.

### A. Install .NET 8 SDK
```bash
sudo apt-get update
sudo apt-get install -y dotnet-sdk-8.0
```

### B. Install and Configure MySQL
```bash
sudo apt-get install -y mysql-server

# Log in to MySQL to set up the database and user credentials
sudo mysql

# Run these SQL statements inside the MySQL command prompt:
CREATE DATABASE bookmyplay_dotnet;
CREATE USER 'root'@'localhost' IDENTIFIED BY 'root';
GRANT ALL PRIVILEGES ON bookmyplay_dotnet.* TO 'root'@'localhost';
FLUSH PRIVILEGES;
EXIT;
```

### C. Clean up Old Database Image Paths (If migrating existing database)
If you are importing database records that contain `http://localhost:8080` for profile pictures, log in to MySQL and run:
```sql
USE bookmyplay_dotnet;
UPDATE Users SET ProfilePicture = REPLACE(ProfilePicture, 'http://localhost:8080', '');
```
*(The backend now automatically handles relative URLs correctly!)*

---

## 5. Build and Deploy the Backend (.NET Core)

### A. Publish Locally
On your local machine, navigate to the project directory and publish the backend:
```bash
dotnet publish backend/bookmyplay.API/bookmyplay.API/bookmyplay.API.csproj -c Release -o ./publish-backend
```

### B. Upload Build to EC2
Copy the published files to the EC2 server:
```bash
scp -r -i KeyPair.pem ./publish-backend ubuntu@13.205.249.172:/home/ubuntu/bookmyplay-backend
```

### C. Run the Backend as a Daemon Service
On the EC2 instance, create a systemd service file to keep the backend running persistently:
```bash
sudo nano /etc/systemd/system/bookmyplay-backend.service
```

Paste the following configuration:
```ini
[Unit]
Description=BookMyPlay ASP.NET Core API
After=network.target

[Service]
WorkingDirectory=/home/ubuntu/bookmyplay-backend
ExecStart=/usr/bin/dotnet bookmyplay.API.dll
Restart=always
RestartSec=10
KillSignal=SIGINT
SyslogIdentifier=bookmyplay-backend
User=ubuntu
Environment=ASPNETCORE_ENVIRONMENT=Production

[Install]
WantedBy=multi-user.target
```

Save and exit (`Ctrl+O`, `Enter`, `Ctrl+X`). Start the service:
```bash
sudo systemctl daemon-reload
sudo systemctl enable bookmyplay-backend
sudo systemctl start bookmyplay-backend

# Check service status (it should show "active (running)")
sudo systemctl status bookmyplay-backend
```

---

## 6. Build and Deploy the Frontend (React)

### A. Build Locally
On your local machine, build the production version of the frontend:
```bash
cd frontend/bookmyplay
npm install
npm run build
cd ../..
```

### B. Upload Build to EC2
Upload the `build` directory containing static HTML/JS/CSS assets to EC2:
```bash
scp -r -i KeyPair.pem ./frontend/bookmyplay/build ubuntu@13.205.249.172:/home/ubuntu/bookmyplay-frontend
```

### C. Configure Nginx to Serve the Frontend
On the EC2 instance, install and configure Nginx:
```bash
sudo apt-get install -y nginx
sudo nano /etc/nginx/sites-available/default
```

Replace the contents of the file with the following configuration:
```nginx
server {
    listen 80 default_server;
    listen [::]:80 default_server;

    root /home/ubuntu/bookmyplay-frontend;
    index index.html index.htm;

    server_name _;

    location / {
        try_files $uri $uri/ /index.html;
    }
}
```

Save and exit. Test Nginx and restart:
```bash
sudo nginx -t
sudo systemctl restart nginx
```

---

## 7. Verify Your Deployment

Open your browser and navigate to:
- **Frontend:** `http://13.205.249.172`
- **Backend Swagger API Docs:** `http://13.205.249.172:8080/swagger`

Both should load and connect seamlessly!
