# 🍽️ MealHub – .NET 8 Microservices Project

MealHub is a **full-stack .NET 8 microservices application** that demonstrates modern distributed system design — complete with independent APIs, a Blazor web front-end, containerized PostgreSQL databases, and end-to-end observability.

It was built as a guided learning project through a series of hands-on labs exploring how real-world microservice ecosystems are designed, developed, and deployed.

---

## 🧩 Architecture Overview

┌──────────────────┐
│  web-frontend    │  ← Blazor Server UI
│ (C#, Razor)      │
└────────┬─────────┘
         │ HTTP
         ▼
┌──────────────────┐
│  planner-api     │  ← .NET 8 Minimal API
│  (Meal plans)    │
└────────┬─────────┘
         │ Typed HttpClient
         ▼
┌──────────────────┐
│  recipes-api     │  ← .NET 8 Minimal API
│  (Recipes store) │
└──────────────────┘

Both APIs connect to independent PostgreSQL databases and expose REST endpoints.
Docker Compose orchestrates the services, while OpenTelemetry, Prometheus, Grafana, and Jaeger provide observability.

---

## 🚀 Features

### 🧱 Microservices
- **Recipes API** – CRUD service for recipes and ingredients  
- **Planner API** – weekly meal planning, referencing recipes  
- **Blazor Web Front-End** – interactive SPA to view plans, meals, and ingredients

### 🗃️ Data Layer
- Independent PostgreSQL databases per service
- EF Core migrations and seed data
- Separate domains with contract-based DTOs

### ⚙️ Infrastructure
- **Docker Compose** orchestration
- Built-in **health checks** and **readiness probes**
- **Service discovery** via Docker internal networking

### 🔍 Observability
- **Serilog** for structured logging
- **OpenTelemetry** for tracing and metrics
- **Prometheus** metrics endpoint (`/metrics`)
- **Grafana** dashboards for visualization
- **Jaeger** for distributed tracing

---

## 🧠 Technologies Used

| Category | Tools / Frameworks |
|-----------|--------------------|
| **Backend** | .NET 8, C#, Minimal APIs, EF Core |
| **Frontend** | Blazor Server |
| **Database** | PostgreSQL 16 |
| **Containerization** | Docker, Docker Compose |
| **Logging / Monitoring** | Serilog, OpenTelemetry, Prometheus, Grafana, Jaeger |
| **Health Checks** | AspNetCore.HealthChecks.Npgsql |

---

## ⚙️ Running the Stack

### 1️⃣ Prerequisites
- [.NET 8 SDK](https://dotnet.microsoft.com/en-us/download)
- [Docker Desktop](https://www.docker.com/products/docker-desktop/)
- [Git](https://git-scm.com/)
- (Optional) [Azure CLI](https://learn.microsoft.com/en-us/cli/azure/install-azure-cli) for cloud deployment

### 2️⃣ Build and Run
Clone and navigate into the project:
```bash
git clone https://github.com/OakCityCode/MealHubPub.git
cd MealHubPub
```

Start all services:
```bash
docker compose up --build
```

This will launch:
- `recipes-api` → http://localhost:5042/swagger  
- `planner-api` → http://localhost:5043/swagger  
- `web-frontend` → http://localhost:5080  
- `Prometheus` → http://localhost:9090  
- `Grafana` → http://localhost:3000 (user: admin / pass: admin)  
- `Jaeger` → http://localhost:16686  

---

## 📊 Observability Overview

### **Prometheus Metrics**
- Every API exposes `/metrics` (via `prometheus-net`).
- Prometheus scrapes metrics and Grafana visualizes them.

### **Jaeger Tracing**
- OpenTelemetry automatically instruments each service.
- Use Jaeger UI to view request traces from planner → recipes.

### **Grafana Dashboards**
- Pre-configured dashboards show HTTP latency, request rate, and DB performance.
- Accessible at http://localhost:3000 (login: `admin` / `admin`).

---

## 🧰 Project Structure

MealHubPub/
│
├── src/
│   ├── contracts/              # Shared DTOs between services
│   ├── recipes-api/            # Recipes microservice
│   ├── planner-api/            # Planner microservice
│   └── web-frontend/           # Blazor front-end
│
├── observability/
│   ├── otel-collector.yml      # OpenTelemetry config
│   └── prometheus.yml          # Prometheus scrape config
│
├── gateway/
│   └── nginx.conf              # Optional reverse proxy
│
├── docker-compose.yml          # Multi-service orchestration
└── MealHub_Labs_Summary.md     # Learning journey documentation

---

## 💡 Learning Outcomes

You learned to:
- Design domain-driven microservices with separate data stores
- Implement contract-based communication (DTOs, typed clients)
- Use dependency injection and async programming effectively
- Build and debug with Docker Compose
- Add health checks, telemetry, and distributed tracing
- Create a full-stack app (APIs + Blazor) with real observability

---

## ☁️ (Optional) Azure Deployment
MealHub can be deployed to:
- **Azure Container Apps** for APIs and front-end
- **Azure Database for PostgreSQL (Flexible Server)** for persistence
- **Azure Monitor** for logging and metrics

---

## 🧾 License
This project is licensed under the [MIT License](LICENSE).

---

### 🌟 Acknowledgment
Built as part of a guided learning series exploring modern .NET 8 microservices, observability, and cloud-native architecture — one lab at a time.
