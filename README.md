<div align="center">

# ☁️ Cloud-Native Microservices Platform

### Rowad E-Commerce: a polyglot microservices system delivered with a complete DevOps toolchain

![Terraform](https://img.shields.io/badge/Terraform-IaC-7B42BC?style=for-the-badge&logo=terraform&logoColor=white)
![AWS](https://img.shields.io/badge/AWS-EC2%20%2B%20S3-FF9900?style=for-the-badge&logo=amazonaws&logoColor=white)
![Ansible](https://img.shields.io/badge/Ansible-Config-EE0000?style=for-the-badge&logo=ansible&logoColor=white)
![Kubernetes](https://img.shields.io/badge/Kubernetes-k3s-326CE5?style=for-the-badge&logo=kubernetes&logoColor=white)
![Jenkins](https://img.shields.io/badge/Jenkins-CI%2FCD-D24939?style=for-the-badge&logo=jenkins&logoColor=white)
![Docker](https://img.shields.io/badge/Docker-Compose-2496ED?style=for-the-badge&logo=docker&logoColor=white)
![Prometheus](https://img.shields.io/badge/Prometheus-Metrics-E6522C?style=for-the-badge&logo=prometheus&logoColor=white)
![Grafana](https://img.shields.io/badge/Grafana-Dashboards-F46800?style=for-the-badge&logo=grafana&logoColor=white)

![React](https://img.shields.io/badge/React-19-61DAFB?style=flat-square&logo=react&logoColor=black)
![Node.js](https://img.shields.io/badge/Node.js-Express-339933?style=flat-square&logo=nodedotjs&logoColor=white)
![FastAPI](https://img.shields.io/badge/Python-FastAPI-009688?style=flat-square&logo=fastapi&logoColor=white)
![.NET](https://img.shields.io/badge/C%23-.NET%209-512BD4?style=flat-square&logo=dotnet&logoColor=white)
![MongoDB](https://img.shields.io/badge/MongoDB-7-47A248?style=flat-square&logo=mongodb&logoColor=white)

[Idea](#-project-idea) •
[Architecture](#️-system-architecture) •
[DevOps Toolchain](#️-devops-toolchain) •
[Quick Start](#-quick-start) •
[CI/CD](#-cicd-pipeline-jenkins) •
[Monitoring](#-monitoring--observability) •
[Team](#-team-members) •
[KPIs](#-kpis)

</div>

---

## 📑 Table of Contents

1. [Project Name](#-project-name)
2. [Project Idea](#-project-idea)
3. [System Architecture](#️-system-architecture)
4. [DevOps Toolchain](#️-devops-toolchain)
5. [Repository Structure](#-repository-structure)
6. [Quick Start](#-quick-start)
7. [Infrastructure as Code: Terraform + Ansible](#️-infrastructure-as-code-terraform--ansible)
8. [Kubernetes (k3s)](#️-kubernetes-k3s)
9. [CI/CD Pipeline (Jenkins)](#-cicd-pipeline-jenkins)
10. [Monitoring & Observability](#-monitoring--observability)
11. [Security Notes & Roadmap](#-security-notes--roadmap)
12. [Team Members](#-team-members)
13. [Work Plan](#-work-plan)
14. [Roles & Responsibilities](#-roles--responsibilities)
15. [KPIs](#-kpis)
16. [Instructor](#-instructor)
17. [Project Files](#-project-files)

---

## 🏷️ Project Name

**Cloud-Native Microservices Platform** (Rowad E-Commerce)

---

## 💡 Project Idea

Rowad is an online store (browse, search, cart, orders, payments) built as **five independent microservices** in three languages, plus a React storefront.

The real goal of the project is **how it is delivered**: the whole system is containerized with Docker, provisioned on **AWS with Terraform**, configured with **Ansible**, deployed on **Kubernetes (k3s)** through a **Jenkins CI/CD pipeline** with smoke tests and automatic rollback, and observed with **Prometheus, Grafana, Loki, and Alertmanager**.

| Service | Stack | Port | Data |
|:---|:---|:---:|:---|
| 🔐 Auth & User | Node.js (Express) | 5001 | MongoDB |
| 📚 Product & Search | Python (FastAPI) | 5002 | MongoDB |
| 💳 Payment | C# ASP.NET Core 9 | 5003 | SQLite (persistent volume) |
| 🛒 Cart | Node.js (Express) | 5004 | MongoDB |
| 📦 Order | Node.js (Express) | 5005 | MongoDB |
| 🖥️ Frontend | React 19 + Nginx | 80 | n/a |

---

## 🏛️ System Architecture

### Application

```mermaid
flowchart TD
    USER["🌐 Browser"] --> NGINX["🖥️ Frontend<br/>React 19 + Nginx :80<br/>reverse proxy for /api/*"]

    NGINX -->|/api/auth, /api/users| AUTH["🔐 Auth Service :5001"]
    NGINX -->|/api/products, /api/categories| PROD["📚 Product Service :5002"]
    NGINX -->|/api/payment| PAY["💳 Payment Service :5003"]
    NGINX -->|/api/cart| CART["🛒 Cart Service :5004"]
    NGINX -->|/api/orders| ORDER["📦 Order Service :5005"]

    CART --> PROD
    ORDER --> PROD
    ORDER --> PAY
    ORDER --> CART

    AUTH --> MONGO[("🍃 MongoDB 7<br/>one database per service")]
    PROD --> MONGO
    CART --> MONGO
    ORDER --> MONGO
    PAY --> SQLITE[("💾 SQLite ledger<br/>persistent volume")]
```

### Cloud Delivery

```mermaid
flowchart LR
    DEV["👨‍💻 Developer<br/>git push"] --> JEN["🏗️ Jenkins"]
    JEN -->|build + push<br/>6 images in parallel| HUB["🐳 Docker Hub"]
    JEN -->|kubectl apply -k| K3S

    subgraph AWS["☁️ AWS (eu-north-1)"]
        TF["🟣 Terraform"] --> EC2["🖥️ EC2 t3.small<br/>Ubuntu 24.04"]
        TF --> S3[("🪣 S3 bucket<br/>versioned, private")]
        ANS["🔴 Ansible"] -->|Docker + k3s| EC2
        EC2 --- K3S["☸️ k3s cluster<br/>namespace: rowad-ecommerce"]
    end

    HUB -->|pull images| K3S
    JEN -.smoke test + auto rollback.-> K3S
```

---

## 🛠️ DevOps Toolchain

| Area | Tool | What it does in this project |
|:---|:---|:---|
| **Containers** | Docker (multi-stage builds) | One image per service, with `HEALTHCHECK` and non-root runtime where applicable |
| **Local orchestration** | Docker Compose | Full stack with MongoDB health-gated startup, one shared `backend` network, ports bound to `127.0.0.1` |
| **Infrastructure as Code** | Terraform (AWS provider ~> 6.0) | EC2 server, key pair, security group, private versioned S3 bucket, auto-generated Ansible inventory |
| **Configuration management** | Ansible | Installs Docker and k3s on the new server |
| **Orchestration** | Kubernetes (k3s) + Kustomize | 12 manifests: namespace, secrets, configmaps, PVCs, MongoDB, 5 services, frontend, ingress |
| **CI/CD** | Jenkins (`Jenkinsfile`) | Parallel image builds, push to Docker Hub, deploy to k3s, smoke tests, automatic rollback |
| **Metrics** | Prometheus | Scrapes `/metrics` from all 5 services every 15s |
| **Logs** | Loki + Promtail | Centralized container logs |
| **Dashboards** | Grafana (provisioned from files) | `rowad-overview` dashboard, no manual setup |
| **Alerting** | Alertmanager | Email alerts for downtime, errors, and latency |

---

## 📁 Repository Structure

```text
Cloud-Native-microservices-platform/
├── backend/
│   ├── auth-user-service/          # Node.js  :5001
│   ├── product-search-service/     # FastAPI  :5002
│   ├── payment-service/            # .NET 9   :5003
│   ├── cart-service/               # Node.js  :5004
│   ├── order-service/              # Node.js  :5005
│   ├── DEVOPS_HANDOVER.md          # Service contracts, env vars, ports
│   └── README.md
├── frontend/                       # React 19 + Vite, served by Nginx (Dockerfile + nginx.conf)
│
├── infra/                          # ☁️ Infrastructure as Code
│   ├── main.tf                     #   EC2, security group, key pair, S3, inventory generation
│   ├── variables.tf                #   allowed_ips (validated CIDRs), ssh_public_key_path
│   └── ansible/
│       ├── playbook.yml            #   Docker + k3s installation
│       └── inventory.tftpl         #   Inventory template filled by Terraform
│
├── k8s/                            # ☸️ Kubernetes manifests (Kustomize)
│   ├── 00-namespace.yaml … 11-ingress.yaml
│   ├── kustomization.yaml
│   ├── deploy.sh / deploy.ps1
│   ├── build-and-push.sh / build-and-push.ps1
│   └── README.md
│
├── monitoring/                     # 📊 Observability configs
│   ├── alerts.yml                  #   Prometheus alert rules
│   ├── alertmanager/alertmanager.yml
│   ├── loki/loki.yml
│   ├── promtail/promtail.yml
│   └── grafana/                    #   Provisioned datasources + dashboard JSON
│
├── .github/workflows/main.yaml     # GitHub Actions workflow (currently disabled)
├── Jenkinsfile                     # 🏗️ Active CI/CD pipeline
├── docker-compose.yml              # Application stack
├── docker-compose.monitoring.yml   # Monitoring stack
├── prometheus.yml                  # Scrape configuration
├── start-all.bat / stop-all.bat    # Windows helpers
└── README.md
```

---

## ⚡ Quick Start

### Option A: Docker Compose (local, one command)

```bash
docker compose up -d --build
```

Open **http://localhost** (Nginx serves the React app and proxies `/api/*` to the services).

Optional environment variables: `JWT_SECRET`, `BREVO_SMTP_USER`, `BREVO_SMTP_PASS`, `DOCKERHUB_USER`, `IMAGE_TAG`.

```bash
docker compose ps                        # status
docker compose logs -f order-service     # follow logs
docker compose down                      # stop
```

### Option B: Compose + full monitoring stack

```bash
docker compose -f docker-compose.yml -f docker-compose.monitoring.yml up -d --build
```

### Option C: Kubernetes

```bash
./k8s/deploy.sh                          # or .\k8s\deploy.ps1 on Windows
# or
kubectl apply -k k8s/
kubectl port-forward svc/frontend 8080:80 -n rowad-ecommerce
```

### Option D: Full cloud deployment on AWS

```bash
# 1. Provision the server and S3 bucket
cd infra
terraform init
terraform apply -var='allowed_ips=["YOUR.IP.ADDRESS/32"]'

# 2. Configure it (Docker + k3s); Terraform already wrote ansible/inventory.ini
cd ansible
ansible-playbook -i inventory.ini playbook.yml

# 3. Push images and deploy (or let Jenkins do it)
cd ../..
./k8s/build-and-push.sh <dockerhub_user> latest
kubectl apply -k k8s/
```

### 🩺 Health probes

| Service | Endpoint |
|:---|:---|
| Auth | `GET :5001/health` |
| Product | `GET :5002/health` (Swagger: `:5002/docs`) |
| Payment | `GET :5003/health` |
| Cart | `GET :5004/health` |
| Order | `GET :5005/health` |
| Frontend (Nginx) | `GET /nginx-health` |

---

## ☁️ Infrastructure as Code: Terraform + Ansible

### Terraform (`infra/main.tf`)

| Resource | Details |
|:---|:---|
| **Provider** | AWS, region `eu-north-1`, provider version `~> 6.0` |
| **AMI** | Latest Ubuntu 24.04, resolved automatically through AWS SSM |
| **EC2 instance** | `t3.small`, 20 GB `gp3` root volume, tagged `rowad-server` |
| **Key pair** | `rowad-key`, public key read from a variable |
| **Security group** | SSH (22) and Kubernetes API (6443) **only from `allowed_ips`**; HTTP (80) open to the public |
| **S3 bucket** | Name made unique with the AWS account ID, **all public access blocked**, **versioning enabled** |
| **Outputs** | `server_ip`, `bucket_name` |
| **Generated file** | `ansible/inventory.ini`, written automatically with the new server IP |

Input validation: every value in `allowed_ips` must be a valid CIDR (for example `1.2.3.4/32`), otherwise `terraform plan` fails with a clear message.

State and secrets are excluded from Git (`.terraform/`, `*.tfstate*`, `*.tfvars`, `inventory.ini`).

### Ansible (`infra/ansible/playbook.yml`)

1. Update apt cache
2. Install `docker.io`, `curl`, `git`
3. Enable and start Docker, add the `ubuntu` user to the `docker` group
4. Install **k3s** (idempotent), with kubeconfig readable, bundled Traefik disabled, and the server IP added as a TLS SAN so `kubectl` works remotely

---

## ☸️ Kubernetes (k3s)

All resources live in the `rowad-ecommerce` namespace and deploy with a single `kubectl apply -k k8s/`.

| Manifest | Resources |
|:---|:---|
| `00-namespace` | Namespace |
| `01-secrets` | JWT secret and Brevo SMTP credentials |
| `02-configmaps` | Backend config and the frontend Nginx proxy config |
| `03-storage` | PVCs: **5Gi** for MongoDB, **1Gi** for the payment ledger |
| `04-mongodb` | MongoDB 7, `Recreate` strategy, exec liveness/readiness probes |
| `05` – `09` | Payment, Auth, Product, Cart, Order deployments and services |
| `10-frontend` | React + Nginx, `LoadBalancer` service on port 80 |
| `11-ingress` | NGINX Ingress path routing for every `/api/*` route |

Production-minded details already in the manifests:

- ✅ Readiness and liveness probes on every workload
- ✅ CPU and memory requests/limits
- ✅ `initContainer` that waits for MongoDB before each service starts
- ✅ Config separated from code (ConfigMaps and Secrets)
- ✅ Persistent volumes for stateful data
- ✅ Standard `app.kubernetes.io/*` labels

---

## 🏗️ CI/CD Pipeline (Jenkins)

Defined in the root [`Jenkinsfile`](Jenkinsfile).

```mermaid
flowchart LR
    A["📥 Checkout"] --> B["🔑 Docker Hub login"]
    B --> C["🐳 Build & push<br/>6 images in parallel"]
    C --> D["🚀 Deploy to k3s<br/>(main branch only)"]
    D --> E["🩺 Smoke test"]
    E -->|pass| OK["✅ Done"]
    D -->|fail| R["⏪ Auto rollback"]
    E -->|fail| R
    R --> LO["🔒 Docker logout"]
    OK --> LO
```

| Stage | What happens |
|:---|:---|
| **Checkout** | Pulls the source |
| **Docker Hub login** | Uses Jenkins credentials (`dockerhub-credentials`), password via stdin |
| **Build and Push** | Auth, Product, Cart, Order, Payment, and Frontend images build **in parallel**; each is tagged with `BUILD_NUMBER` and `latest` |
| **Deploy to k3s** | Copies `k8s/`, rewrites `:latest` to `:<BUILD_NUMBER>` so every release is traceable, runs `kubectl apply -k`, then waits for `rollout status` on all 6 deployments (180s timeout). Runs only on `main`. Uses the `k3s-kubeconfig` secret file credential |
| **Smoke test** | Checks `/nginx-health`, calls `/health` on all 5 services, and verifies `/api/products/` returns data |
| **Post: failure** | If the deploy stage started, runs `kubectl rollout undo` on every deployment |
| **Post: always** | `docker logout` |

> ℹ️ A GitHub Actions workflow (`.github/workflows/main.yaml`) is kept in the repo for reference but is currently commented out. **Jenkins is the active pipeline.**

---

## 📊 Monitoring & Observability

Started with `docker-compose.monitoring.yml` (always together with `docker-compose.yml`, so Prometheus can reach services by name).

| Tool | URL | Role |
|:---|:---|:---|
| 📈 **Grafana** 11.3 | http://localhost:3000 | Login `admin` / `GRAFANA_ADMIN_PASSWORD` (default `admin`, change it). Home dashboard: **Rowad Services Overview** |
| 🔥 **Prometheus** 2.55 | http://localhost:9090 | Scrapes the 5 services every 15s. Check **Status > Targets** |
| 🚨 **Alertmanager** 0.27 | http://localhost:9093 | Routes alerts to email (SMTP via Brevo) |
| 📜 **Loki** 3.2 + **Promtail** | http://localhost:3100/ready | Collects Docker container logs |

Every backend exposes `/metrics` with `http_requests_total` and `http_request_duration_seconds` (plus default runtime metrics).

### Alert rules (`monitoring/alerts.yml`)

| Alert | Condition | For | Severity |
|:---|:---|:---:|:---:|
| **ServiceDown** | `up == 0` | 1 min | 🔴 critical |
| **HighErrorRate** | 5xx responses above **5%** of requests | 5 min | 🟠 warning |
| **HighLatency** | p95 response time above **1 second** | 5 min | 🟠 warning |

Grafana is provisioned entirely from files (datasources, dashboard provider, dashboard JSON), so a fresh clone gives you the same dashboards with no clicking.

```bash
# Stop the stack (add -v to also delete metrics, logs and dashboard edits)
docker compose -f docker-compose.yml -f docker-compose.monitoring.yml down
```

---

## 🔒 Security Notes & Roadmap

**Already in place**

- Terraform security group restricts SSH and the Kubernetes API to the team's IPs
- S3 bucket blocks all public access and keeps object versions
- Terraform state, `.tfvars`, and generated inventory are git-ignored
- Compose ports are bound to `127.0.0.1` (only the frontend is public)
- Jenkins uses stored credentials, never plaintext, and logs out of Docker Hub after each run
- Automatic rollback when a deployment or smoke test fails

**Roadmap**

- [ ] Replace the placeholder JWT secret in `k8s/01-secrets.yaml` with a generated value injected at deploy time (or AWS Secrets Manager)
- [ ] Set a real SMTP password for Alertmanager locally and keep it out of Git
- [ ] Change the default Grafana password
- [ ] Move Terraform state to a remote backend (S3 + locking)
- [ ] Enable HTTPS/TLS on the ingress
- [ ] Re-enable the GitHub Actions workflow for pull-request checks
- [ ] Add Prometheus and Grafana to the Kubernetes cluster
- [ ] Run more than one replica per service with resource-based autoscaling

---

## 👥 Team Members

| # | Name | Role | GitHub |
|:-:|:---|:---|:---|
| 1 | _Member Name_ | Team Lead / Project Manager | [@username](https://github.com/username) |
| 2 | _Member Name_ | Frontend Developer | [@username](https://github.com/username) |
| 3 | _Member Name_ | Backend Developer (Node.js) | [@username](https://github.com/username) |
| 4 | _Member Name_ | Backend Developer (Python / .NET) | [@username](https://github.com/username) |
| 5 | _Member Name_ | DevOps Engineer (Containers, CI/CD) | [@username](https://github.com/username) |
| 6 | _Member Name_ | DevOps Engineer (Cloud, Kubernetes, Monitoring) | [@username](https://github.com/username) |

> ✏️ Replace the placeholders with the real team information.

---

## 🗓️ Work Plan

| Phase | Timeline | Goals | Deliverables |
|:---|:---:|:---|:---|
| **1. Planning & Analysis** | Week 1 | Requirements, service boundaries, tool selection | Architecture diagram, DevOps toolchain plan |
| **2. Design** | Week 2 | API contracts, database design, cloud and network design | API specs, `DEVOPS_HANDOVER.md` |
| **3. Microservices Development** | Weeks 3–5 | Build the 5 services and the React storefront | Working services with `/health` and `/metrics` |
| **4. Containerization** | Week 5 | Dockerfiles, health checks, Docker Compose | Images for all 6 components, `docker-compose.yml` |
| **5. Infrastructure as Code** | Week 6 | Provision AWS with Terraform, configure with Ansible | `infra/` (EC2, SG, S3, k3s) |
| **6. Kubernetes** | Week 7 | Manifests, storage, probes, ingress, Kustomize | `k8s/` and deploy scripts |
| **7. CI/CD** | Week 8 | Jenkins pipeline: build, push, deploy, smoke test, rollback | `Jenkinsfile` |
| **8. Monitoring & Alerting** | Week 9 | Prometheus, Loki, Grafana dashboards, alert rules | `monitoring/`, `docker-compose.monitoring.yml` |
| **9. Testing & Hardening** | Week 10 | End-to-end tests, failure drills, security review | Test report, security roadmap |
| **10. Documentation & Delivery** | Week 11 | Final docs, demo, presentation | README, live demo |

> 📅 Adjust the timeline to match your actual course schedule.

---

## 🎯 Roles & Responsibilities

| Role | Responsibilities |
|:---|:---|
| **🧭 Team Lead / Project Manager** | Plans sprints, tracks progress, coordinates the team, communicates with the instructor, reviews pull requests |
| **🎨 Frontend Developer** | Builds the React storefront, API client, routing, and state; maintains the Nginx config |
| **🟢 Backend Developer (Node.js)** | Owns Auth, Cart, and Order services: JWT, pricing, order validation, idempotency |
| **🐍🔷 Backend Developer (Python / .NET)** | Owns the Product & Search and Payment services, catalog seeding, and the payment ledger |
| **🐳 DevOps Engineer: Containers & CI/CD** | Dockerfiles, Compose stacks, Docker Hub images, the Jenkins pipeline, smoke tests, and rollback logic |
| **☁️ DevOps Engineer: Cloud & Observability** | Terraform and Ansible, k3s and Kubernetes manifests, secrets handling, Prometheus / Grafana / Loki / Alertmanager, alert rules |

---

## 📈 KPIs

### 🛠️ DevOps KPIs

| KPI | Target | How it is measured |
|:---|:---:|:---|
| Services containerized | 6 / 6 | Images built by Jenkins |
| Services with health probes (`/health`) | 5 / 5 | Smoke test stage |
| Prometheus targets in `UP` state | 5 / 5 | Prometheus **Status > Targets** |
| Time to detect a down service | ≤ 1 min | `ServiceDown` alert (`for: 1m`) |
| Error rate (5xx) | < 5% | `HighErrorRate` alert threshold |
| p95 latency | < 1 s | `HighLatency` alert threshold |
| Deployments with automatic rollback on failure | 100% | Jenkins `post { failure }` |
| Release traceability (image tag = build number) | 100% | Deploy stage |
| Infrastructure created from code (no manual console work) | 100% | `terraform apply` + Ansible |
| Secrets committed to Git | 0 | Security roadmap items closed |
| Clean-machine local startup | ≤ 10 min | `docker compose up -d --build` |

### 📋 Project KPIs

| KPI | Target |
|:---|:---:|
| Milestones delivered on schedule | ≥ 90% |
| Pull requests reviewed before merge | 100% |
| Documentation completeness | 100% |
| Open critical bugs at final delivery | 0 |

---

## 👨‍🏫 Instructor

**Ahmed Gamil**

---

## 📂 Project Files

**Track: Software Development.** All project files are uploaded directly inside this repository.

| Path | Description |
|:---|:---|
| [`backend/`](backend/) | Auth, Product, Payment, Cart, and Order microservices |
| [`frontend/`](frontend/) | React 19 storefront with Nginx Dockerfile |
| [`infra/`](infra/) | Terraform (AWS) and Ansible (Docker + k3s) |
| [`k8s/`](k8s/) | Kubernetes manifests, Kustomize, deploy scripts |
| [`monitoring/`](monitoring/) | Prometheus alerts, Alertmanager, Loki, Promtail, Grafana provisioning |
| [`Jenkinsfile`](Jenkinsfile) | CI/CD pipeline |
| [`docker-compose.yml`](docker-compose.yml) | Application stack |
| [`docker-compose.monitoring.yml`](docker-compose.monitoring.yml) | Monitoring stack |
| [`backend/DEVOPS_HANDOVER.md`](backend/DEVOPS_HANDOVER.md) | DevOps handover specification |

---

<div align="center">


⭐ If you like this project, give it a star!

</div>
