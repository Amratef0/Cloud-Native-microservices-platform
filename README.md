<div align="center">

# 🛒 Rowad E-Commerce Platform

### A production-ready, full-stack e-commerce system built on a polyglot microservices architecture

![React](https://img.shields.io/badge/React-19-61DAFB?style=for-the-badge&logo=react&logoColor=black)
![TypeScript](https://img.shields.io/badge/TypeScript-5-3178C6?style=for-the-badge&logo=typescript&logoColor=white)
![Vite](https://img.shields.io/badge/Vite-646CFF?style=for-the-badge&logo=vite&logoColor=white)
![Node.js](https://img.shields.io/badge/Node.js-Express-339933?style=for-the-badge&logo=nodedotjs&logoColor=white)
![FastAPI](https://img.shields.io/badge/Python-FastAPI-009688?style=for-the-badge&logo=fastapi&logoColor=white)
![.NET](https://img.shields.io/badge/C%23-ASP.NET%20Core-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![Docker](https://img.shields.io/badge/Docker-Compose-2496ED?style=for-the-badge&logo=docker&logoColor=white)
![Prometheus](https://img.shields.io/badge/Prometheus-Grafana-E6522C?style=for-the-badge&logo=prometheus&logoColor=white)

[Project Idea](#-project-idea) •
[Architecture](#️-system-architecture) •
[Quick Start](#-quick-start) •
[Monitoring](#-monitoring) •
[Team](#-team-members) •
[Work Plan](#-work-plan) •
[KPIs](#-kpis)

</div>

---

## 📑 Table of Contents

1. [Project Name](#-project-name)
2. [Project Idea](#-project-idea)
3. [Key Features](#-key-features)
4. [System Architecture](#️-system-architecture)
5. [Tech Stack](#-tech-stack)
6. [Monorepo Structure](#-monorepo-structure)
7. [Quick Start](#-quick-start)
8. [Health Probes](#-health-probes)
9. [DevOps & Deployment](#-devops--deployment)
10. [Monitoring](#-monitoring)
11. [Team Members](#-team-members)
12. [Work Plan](#-work-plan)
13. [Roles & Responsibilities](#-roles--responsibilities)
14. [KPIs](#-kpis)
15. [Instructor](#-instructor)

---

## 🏷️ Project Name

**Rowad E-Commerce Platform** (رواد)

---

## 💡 Project Idea

Rowad is a complete online shopping platform that lets customers browse a product catalog, search, manage a cart, place orders, and pay, all through a fast modern storefront.

The core idea is to show how a real-world e-commerce system can be split into **small, autonomous microservices**, each owned by one responsibility and each written in the language that suits it best:

- **Node.js** for I/O-heavy services (auth, cart, orders)
- **Python FastAPI** for the product catalog and search
- **C# ASP.NET Core** for the payment ledger

Every service has its own database and communicates with the others over REST, which makes the platform easy to scale, deploy, monitor, and maintain independently.

---

## ✨ Key Features

| | Feature | Description |
|:-:|:---|:---|
| 🔐 | **Authentication** | Registration, login, user profile, and JWT-based sessions |
| 🔎 | **Product Search** | Fast catalog browsing and search with interactive Swagger docs |
| 🛍️ | **Smart Cart** | Persistent cart with automatic pricing |
| 📦 | **Order Placement** | Orders validated against the Product and Payment services |
| 💳 | **Payments** | Payment processing backed by a dedicated ledger |
| 🌍 | **Checkout with Country** | Country-aware checkout flow |
| 🔔 | **Notifications** | In-app notifications for user actions |
| 📊 | **Observability** | Metrics, logs, dashboards, and alerts out of the box |

---

## 🏛️ System Architecture

```mermaid
flowchart TD
    FE["🖥️ Frontend<br/>React 19 + TypeScript + Vite<br/>:5173"]

    FE --> AUTH["🔐 Auth Service<br/>Node.js :5001"]
    FE --> PROD["📚 Product Service<br/>Python FastAPI :5002"]
    FE --> CART["🛒 Cart Service<br/>Node.js :5004"]
    FE --> ORDER["📦 Order Service<br/>Node.js :5005"]

    AUTH --> ADB[("Auth DB")]
    PROD --> PDB[("Products DB")]
    CART --> CDB[("Cart DB")]

    ORDER --> PROD
    ORDER --> PAY["💳 Payment Service<br/>C# .NET :5003"]
    PAY --> LDB[("Ledger DB")]
```

<details>
<summary>📟 ASCII version</summary>

```
[ Frontend: React 19 + TypeScript + Vite (:5173) ]
                      │
   ┌──────────────────┼──────────────────┬──────────────────┐
   ▼                  ▼                  ▼                  ▼
[ Auth Service ]  [ Product Service ]  [ Cart Service ]   [ Order Service ]
  Node.js :5001     Python :5002         Node.js :5004      Node.js :5005
        │                  │                   │                  │
        │                  │                   │         ┌────────┴────────┐
        ▼                  ▼                   ▼         ▼                 ▼
   (Auth DB)         (Products DB)         (Cart DB) [ Product :5002 ] [ Payment :5003 ]
                                                                             C# .NET
                                                                                │
                                                                                ▼
                                                                           (Ledger DB)
```

</details>

---

## 🧰 Tech Stack

| Layer | Technology |
|:---|:---|
| **Frontend** | React 19, TypeScript, Vite, Context-based store |
| **Auth / Cart / Order** | Node.js, Express |
| **Product & Search** | Python, FastAPI, Uvicorn |
| **Payment** | C#, ASP.NET Core |
| **Containerization** | Docker, Docker Compose |
| **Monitoring** | Prometheus, Grafana, Loki, Alertmanager |

---

## 📁 Monorepo Structure

```text
rowad-ecommerce-platform/
├── backend/                        # Polyglot Microservices Backend
│   ├── auth-user-service/          # :5001  Auth, user profile & JWT        (Node.js)
│   ├── product-search-service/     # :5002  Product catalog & search        (Python FastAPI)
│   ├── payment-service/            # :5003  Payment processing ledger       (C# .NET)
│   ├── cart-service/               # :5004  Shopping cart & pricing         (Node.js)
│   ├── order-service/              # :5005  Order placement & validation    (Node.js)
│   ├── DEVOPS_HANDOVER.md          # Technical DevOps handover specification
│   └── README.md                   # Backend architecture documentation
│
├── frontend/                       # Storefront Web UI
│   ├── public/                     # Static assets & icons
│   ├── src/
│   │   ├── api/client.ts           # Typed REST client for each microservice
│   │   ├── app/                    # Routes, app shell & central store Context
│   │   ├── components/             # Reusable UI (Header, Notifications)
│   │   └── pages/                  # Home, Product, Cart, Auth, Checkout
│   ├── .env.example                # Sample frontend environment config
│   ├── package.json
│   ├── vite.config.ts
│   └── README.md                   # Frontend documentation
│
├── monitoring/                     # Prometheus, Grafana, Loki, Alertmanager configs
├── docker-compose.yml              # Application stack
├── docker-compose.monitoring.yml   # Monitoring stack
├── .gitignore
└── README.md                       # You are here
```

---

## ⚡ Quick Start

> **Prerequisites:** Node.js 18+, Python 3.10+, .NET SDK, and (optionally) Docker.

### 1️⃣ Run the Backend Microservices

Open one terminal per service.

<details open>
<summary><b>🔐 Auth & User Service — Port 5001</b></summary>

```bash
cd backend/auth-user-service
npm install
npm start
```

</details>

<details open>
<summary><b>📚 Product & Search Service — Port 5002</b></summary>

```bash
cd backend/product-search-service
python -m venv .venv
# Windows: .venv\Scripts\activate | Unix: source .venv/bin/activate
pip install -r requirements.txt
uvicorn app.main:app --host 0.0.0.0 --port 5002
```

</details>

<details open>
<summary><b>💳 Payment Service — Port 5003</b></summary>

```bash
cd backend/payment-service
dotnet run
```

</details>

<details open>
<summary><b>🛒 Cart Service — Port 5004</b></summary>

```bash
cd backend/cart-service
npm install
npm start
```

</details>

<details open>
<summary><b>📦 Order Service — Port 5005</b></summary>

```bash
cd backend/order-service
npm install
npm start
```

</details>

### 2️⃣ Run the Frontend Storefront — Port 5173

```bash
cd frontend
npm install
npm run dev
```

🌐 Open your browser at **http://localhost:5173**

---

## 🩺 Health Probes

| Service | Endpoint |
|:---|:---|
| 🔐 Auth | `GET http://localhost:5001/health` |
| 📚 Product | `GET http://localhost:5002/health` |
| 💳 Payment | `GET http://localhost:5003/health` |
| 🛒 Cart | `GET http://localhost:5004/health` |
| 📦 Order | `GET http://localhost:5005/health` |
| 📖 Interactive API Docs (FastAPI) | `http://localhost:5002/docs` |

---

## 🤝 DevOps & Deployment

For containerization, Dockerfiles, Kubernetes, or deployment automation, see:

👉 [`backend/DEVOPS_HANDOVER.md`](backend/DEVOPS_HANDOVER.md)

---

## 📊 Monitoring

**Prometheus + Grafana + Loki + Alertmanager.**

The monitoring stack lives in `docker-compose.monitoring.yml` and must be started **together with** the app file, because Prometheus reaches the services by their compose names on the shared `backend` network:

```bash
docker compose -f docker-compose.yml -f docker-compose.monitoring.yml up -d --build
```

| Tool | URL | Notes |
|:---|:---|:---|
| 📈 **Grafana** | http://localhost:3000 | Login `admin` / `admin` (or `GRAFANA_ADMIN_PASSWORD` if set). Dashboard: **Dashboards > Rowad > Rowad Services Overview** |
| 🔥 **Prometheus** | http://localhost:9090 | Check **Status > Targets**: all 5 services must be `UP` |
| 🚨 **Alertmanager** | http://localhost:9093 | Alert routing. Set a real SMTP password in `monitoring/alertmanager/alertmanager.yml` locally, **never commit it** |
| 📜 **Loki** | http://localhost:3100/ready | Log storage, queried from Grafana |

Grafana is fully provisioned from files (no clicking needed):

```text
monitoring/grafana/
├── provisioning/datasources/datasources.yml   # Prometheus, Loki, Alertmanager
├── provisioning/dashboards/dashboards.yml     # Tells Grafana to load the JSON below
└── dashboards/rowad-overview.json             # Health, traffic, errors, latency, CPU/RAM, logs
```

> 🔒 All ports are bound to `127.0.0.1`.
>
> 🛑 Stop with:
> ```bash
> docker compose -f docker-compose.yml -f docker-compose.monitoring.yml down
> ```
> Add `-v` to also delete stored metrics, logs, and dashboard edits.

---

## 👥 Team Members

| # | Name | Role | GitHub |
|:-:|:---|:---|:---|
| 1 | _Member Name_ | Team Lead / Project Manager | [@username](https://github.com/username) |
| 2 | _Member Name_ | Frontend Developer | [@username](https://github.com/username) |
| 3 | _Member Name_ | Backend Developer (Node.js) | [@username](https://github.com/username) |
| 4 | _Member Name_ | Backend Developer (Python) | [@username](https://github.com/username) |
| 5 | _Member Name_ | Backend Developer (C# .NET) | [@username](https://github.com/username) |
| 6 | _Member Name_ | DevOps Engineer | [@username](https://github.com/username) |

> ✏️ Replace the placeholders above with the real team information.

---

## 🗓️ Work Plan

| Phase | Timeline | Goals | Deliverables |
|:---|:---:|:---|:---|
| **1. Planning & Analysis** | Week 1 | Define requirements, user stories, and service boundaries | Requirements doc, architecture diagram |
| **2. Design** | Week 2 | API contracts, database schemas, UI wireframes | API specs, ERDs, Figma / wireframes |
| **3. Core Backend** | Weeks 3–4 | Build Auth, Product, and Payment services | Working services with `/health` endpoints |
| **4. Business Backend** | Weeks 5–6 | Build Cart and Order services; integrate with Product and Payment | End-to-end order flow via API |
| **5. Frontend** | Weeks 5–7 | Build storefront pages and connect to services | Home, Product, Cart, Auth, Checkout |
| **6. DevOps & Monitoring** | Week 8 | Dockerize, Compose, set up Prometheus / Grafana / Loki | `docker-compose` stacks, dashboards, alerts |
| **7. Testing & QA** | Week 9 | Integration tests, bug fixing, performance checks | Test report, stable release |
| **8. Documentation & Delivery** | Week 10 | Final docs, demo, and presentation | README, DevOps handover, live demo |

> 📅 Adjust the timeline to match your actual course schedule.

---

## 🎯 Roles & Responsibilities

| Role | Responsibilities |
|:---|:---|
| **🧭 Team Lead / Project Manager** | Plans sprints, tracks progress, coordinates the team, communicates with the instructor, and reviews pull requests |
| **🎨 Frontend Developer** | Builds the React storefront, the typed API client, routing, global state, and UI/UX polish |
| **🟢 Backend Developer (Node.js)** | Owns the Auth, Cart, and Order services, including JWT, pricing logic, and order validation |
| **🐍 Backend Developer (Python)** | Owns the Product & Search service, catalog data, search, and FastAPI documentation |
| **🔷 Backend Developer (C# .NET)** | Owns the Payment service and its ledger, and ensures payment integrity |
| **🛠️ DevOps Engineer** | Maintains Dockerfiles, Compose files, CI/CD, monitoring stack, alerting, and the DevOps handover |
| **🧪 QA / Documentation** _(shared)_ | Writes tests, verifies health probes, and keeps all READMEs accurate |

---

## 📈 KPIs

### ⚙️ Technical KPIs

| KPI | Target |
|:---|:---:|
| Service availability (all 5 services `UP` in Prometheus) | ≥ 99% |
| API response time (p95) | < 500 ms |
| Error rate (5xx responses) | < 1% |
| Health probe coverage | 5 / 5 services |
| Successful end-to-end order flow (browse → cart → order → pay) | 100% |

### 📋 Project KPIs

| KPI | Target |
|:---|:---:|
| Milestones delivered on schedule | ≥ 90% |
| Pull requests reviewed before merge | 100% |
| Documentation completeness (README + service docs) | 100% |
| Open critical bugs at final delivery | 0 |
| Team meetings / stand-ups attended | ≥ 90% |

---

## 👨‍🏫 Instructor

**Ahmed Gamil**

---

<div align="center">



⭐ If you like this project, give it a star!

</div>
