# 🧪 MealHub Labs Summary

This document summarizes each lab completed during the development of the **MealHub .NET 8 Microservices Project** — outlining goals, focus areas, and outcomes.  
Each lab builds upon the previous one to form a full, containerized, observable microservices environment with APIs, databases, and a Blazor front-end.

---

## **Lab 0 – Environment Setup & Fundamentals**

**Objective:**  
Establish a modern .NET development environment and understand the technologies that will be used in the project.

**Key Concepts:**
- Installation and verification of the .NET 8 SDK, Visual Studio Code, Git, and Docker.
- Introduction to essential web technologies:
  - **Vite** – a fast build tool for modern front-end frameworks.
  - **JSX** – JavaScript syntax extension used by React for declarative UI.
  - **React** – a JavaScript library for building component-based UIs.
  - **Blazor** – .NET’s SPA framework that runs C# in the browser via WebAssembly.
- Overview of single-page application (SPA) architecture.

**Outcome:**  
A working development setup ready for .NET, front-end builds, and Docker integration.

---

## **Lab 1 – Solution Scaffolding**

**Objective:**  
Create the initial structure for a multi-project .NET solution representing microservices.

**Key Concepts:**
- Creating a root `MealHub` solution and subprojects for:
  - `recipes-api`
  - `planner-api`
  - `contracts` (shared DTO library)
- Introduction to Minimal APIs in .NET 8.
- Understanding solution layout and inter-project references.

**Outcome:**  
A clean, maintainable .NET 8 solution prepared for modular microservice development.

---

## **Lab 2 – Recipes API**

**Objective:**  
Build and test the first functional microservice: the **Recipes API**.

**Key Concepts:**
- Creating an EF Core `RecipesDbContext` with migrations.
- Implementing CRUD endpoints for recipe entities.
- Using PostgreSQL via Docker containerized database.
- Configuring health checks and Swagger for API documentation.

**Outcome:**  
A fully functional Recipes microservice exposing RESTful endpoints with persistence.

---

## **Lab 3 – Planner API and Service Integration**

**Objective:**  
Develop the **Planner API**, integrate it with the Recipes API, and enable inter-service communication.

**Key Concepts:**
- Creating `PlannerDbContext` and domain models for meal plans.
- Introducing **Typed HttpClient** for internal API calls.
- Implementing service registration and dependency injection.
- Handling asynchronous requests and data transformation via shared contracts.

**Outcome:**  
Two independent services communicating reliably within a Docker network.

---

## **Lab 4 – Containerization and Docker Compose**

**Objective:**  
Containerize both APIs and orchestrate them with Docker Compose.

**Key Concepts:**
- Writing individual `Dockerfile`s for each service.
- Defining services, dependencies, and environment variables in `docker-compose.yml`.
- Establishing network communication via service discovery.
- Using `depends_on` and health checks for startup ordering.

**Outcome:**  
Both APIs and databases run concurrently in Docker with automatic orchestration and connectivity.

---

## **Lab 5 – Health Checks and Service Diagnostics**

**Objective:**  
Enhance reliability and operational insight with health checks and diagnostics.

**Key Concepts:**
- Implementing `AspNetCore.HealthChecks` packages.
- Creating `/health/live` and `/health/ready` endpoints.
- Monitoring startup dependencies such as database availability.
- Integrating health checks into Docker container lifecycle management.

**Outcome:**  
Production-grade readiness and liveness monitoring for all services.

---

## **Lab 6 – Blazor Web Front-End**

**Objective:**  
Develop a **Blazor Server** front-end that consumes both APIs and presents interactive meal planning features.

**Key Concepts:**
- Building Razor components for recipe and meal plan views.
- Injecting and using typed API clients (`RecipesClient`, `PlannerClient`).
- Managing asynchronous API calls and UI updates.
- Integrating with the running backend services in Docker.

**Outcome:**  
A functional Blazor front-end providing a unified interface over multiple backend microservices.

---

## **Lab 6.5 – Health Monitoring & Diagnostics Extension**

**Objective:**  
Add runtime health diagnostics and monitoring layers across all services.

**Key Concepts:**
- Extending health check coverage for PostgreSQL and HTTP clients.
- Surfacing service health data in Docker logs and dashboards.
- Applying configuration-driven health monitoring policies.

**Outcome:**  
Enhanced visibility and runtime diagnostics for all microservices.

---

## **Lab 7 – (Optional) React Front-End**

**Objective:**  
Prototype an alternate front-end using React and Vite for comparison with Blazor.

**Key Concepts:**
- Setting up a Vite + React + TypeScript environment.
- Calling .NET APIs from a JavaScript SPA.
- Comparing build, deploy, and performance tradeoffs versus Blazor.

**Outcome:**  
An optional alternative front-end for exploring SPA patterns in JavaScript.

---

## **Lab 8 – Observability Stack (Serilog, OpenTelemetry, Prometheus, Grafana, Jaeger)**

**Objective:**  
Instrument the microservices with end-to-end observability and tracing.

**Key Concepts:**
- Integrating **Serilog** for structured logging.
- Adding **OpenTelemetry** instrumentation for HTTP, EF Core, and runtime metrics.
- Exporting telemetry to **Prometheus** and visualizing in **Grafana**.
- Tracing distributed calls between Planner and Recipes APIs in **Jaeger**.

**Outcome:**  
Comprehensive observability setup enabling deep insight into performance, latency, and request flow.

---

## **Lab 9 – Azure Cloud Deployment**

**Objective:**  
Deploy MealHub to the cloud using Azure services.

**Key Concepts:**
- Provisioning Azure resources:
  - Resource Group
  - Azure Container Apps for services
  - Azure Database for PostgreSQL (Flexible Server)
- Using Azure CLI and Bicep templates for automation.
- Configuring connection strings and environment variables for cloud-based operation.
- Discussing CI/CD integration using GitHub Actions.

**Outcome:**  
A cloud-ready deployment model for containerized microservices using Azure native services.

---

## **Conclusion**

The MealHub labs collectively demonstrate the complete lifecycle of a modern .NET microservices system:
- Independent domain-driven services  
- Cross-service communication  
- Container orchestration and networking  
- Full observability and diagnostics  
- Front-end integration via Blazor  
- Cloud deployment readiness  

The final environment represents a complete learning platform for understanding microservice design, resilience, and monitoring in production-grade .NET ecosystems.
