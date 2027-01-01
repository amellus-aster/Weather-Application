# 🌤️ MyWeatherApp - Fullstack Weather Application

[![CI Pipeline](https://github.com/amellus-aster/Weather-Application/actions/workflows/ci.yaml/badge.svg)](https://github.com/amellus-aster/Weather-Application/actions/workflows/ci.yaml)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](https://opensource.org/licenses/MIT)
[![Docker](https://img.shields.io/badge/Docker-Supported-blue.svg)](#-quick-start-recommended-with-docker)

A modern, production-ready fullstack application that delivers real-time weather forecasts and insights. Built using **Clean Architecture**, **CQRS with MediatR**, **.NET 10 Web API**, **Blazor Server**, **PostgreSQL**, and containerized end-to-end with **Docker Compose**.

## 🧰 Tech Stack

### 🔹 Backend
- **Framework:** .NET 10 / ASP.NET Core Web API
- **Architecture:** Clean Architecture & CQRS Pattern (via **MediatR**)
- **Database & ORM:** PostgreSQL + Entity Framework Core 10
- **Security:** JWT (JSON Web Tokens) Bearer Authentication
- **External Integration:** [WeatherAPI.com](https://www.weatherapi.com/) via resilient `HttpClient`
- **Logging:** Structured logging with `ILogger` and **Serilog** (Rolling File Sink)
- **API Documentation:** OpenAPI with **Scalar UI**

### 🔹 Frontend
- **Framework:** Blazor Server (.NET 10)
- **UI & State:** Reactive UI components communicating with Backend REST API

### 🔹 DevOps & Testing Ecosystem
- **Containerization:** Docker & Docker Compose
- **Reverse Proxy & Cloud:** Nginx, AWS EC2 (`t3.micro`)
- **CI/CD & Security:** GitHub Actions, GHCR (GitHub Container Registry), Trivy
- **Observability:** Prometheus, Grafana, Loki, Grafana Alloy
- **Testing Frameworks:** xUnit, Moq, MockHttp
- **Integration Testing:** **Testcontainers** for isolated PostgreSQL instances
- **API Mocking & Regression:** WireMock.Net, **Verify.Xunit** (Snapshot Testing)

---

## ✨ Key Features

- 🏗️ **Clean Architecture:** Strict separation of concerns into distinct layers (`Domain`, `Application`, `Infrastructure`, `Presentation`).
- ⚡ **CQRS Pattern:** Decoupled read and write pipelines using **MediatR** to keep controllers lightweight and maintainable.
- 🔐 **Secure Auth:** JWT-based authentication protecting sensitive API endpoints.
- 🐳 **One-Command Setup:** Complete multi-container setup (Backend, Frontend, Postgres) managed effortlessly with **Docker Compose**.
- 🧪 **Enterprise Test Suite:** Automated unit tests, Testcontainers-backed integration tests, external API mocking, and snapshot regression testing.
- 📝 **Automated Logging:** Daily rolling file logs capturing application telemetry without manual overhead.

---

## 🚀 Quick Start (Recommended with Docker)

The easiest way to run the entire stack (Database, API, and Web UI) is using **Docker Compose**.

### Prerequisites
- [Docker Desktop](https://www.docker.com/products/docker-desktop/) or Docker Engine installed.

### 1️⃣ Clone the Repository
```bash
git clone https://github.com/amellus-aster/Weather-Application
cd Weather-Application

```

### 2️⃣ Configure Environment Variables

1. Create a `.env` file in the project root directory (the same folder where `docker-compose.yaml` is located) by copying the template file:

   ```bash
   cp .env.example .env
   ```
2. Open the .env file and replace the placeholder values with your own configurations



> 💡 **Note:** You can register a free account at [WeatherAPI.com](https://www.weatherapi.com/) to get your API key.

### 3️⃣ Launch the Application

Run the following command at the project root:

```bash
docker compose up -d --build

```

Docker Compose will build and spin up all services:

* 🗄️ **PostgreSQL:** `localhost:5432`
* ⚙️ **Backend Web API:** `http://localhost:5000`
* 🖥️ **Blazor Frontend:** `http://localhost:3000` (or configured port)


## 🛠️ Local Development (Without Docker)

If you prefer to run services individually for debugging:

### Prerequisites

* [.NET 10 SDK](https://dotnet.microsoft.com/download)
* Local PostgreSQL instance running on port `5432`

### Backend Setup

1. Copy the example configuration:
```bash
cp src/backend/WeatherAPI/appsettings.Development.json.example src/backend/WeatherAPI/appsettings.Development.json

```


2. Update connection strings and API keys in `appsettings.Development.json`.
3. Apply database migrations:
```bash
dotnet ef database update --project src/backend/MyWeatherApplication.Infrastructure --startup-project src/backend/WeatherAPI

```


4. Run the API:
```bash
cd src/backend/WeatherAPI
dotnet run

```


5. Explore interactive API docs with **Scalar UI** at: `https://localhost:5103/scalar`

## 🔄 CI/CD Pipeline (GitHub Actions)

Defined in `.github/workflows/ci.yaml`, triggered on `push` / `pull_request` to `main`:

1. **`build-and-test`:** Restores, builds (`Release`), and runs all .NET 10 tests.
2. **`docker-and-security`** *(push to `main` only)*: Builds `backend` and `frontend` images, scans with **Trivy** (blocks `HIGH`/`CRITICAL` CVEs), and pushes to **GHCR**.
3. **`deploy`:** Connects to **AWS EC2** via SSH, pulls pre-built images (`docker compose pull`), and updates the running containers.

### Required GitHub Secrets
| Secret | Description |
| :--- | :--- |
| `EC2_HOST` | EC2 Public IPv4 address |
| `EC2_USER` | SSH username (e.g. `ubuntu`) |
| `EC2_SSH_KEY` | Full `.pem` private key contents |

---

## 📊 Observability (Prometheus, Grafana, Loki & Alloy)

- **Nginx:** Acts as the reverse proxy routing public traffic to `frontend` and `backend`.
- **Prometheus:** Scrapes and stores application/container metrics.
- **Loki & Alloy:** **Grafana Alloy** collects and forwards logs to **Loki** for centralized storage.
- **Grafana:** Visualizes both metrics (Prometheus) and logs (Loki) in a single dashboard.

Monitoring ports are kept closed from the public Internet. Access them securely via **SSH Tunnel**:
```bash
ssh -i <path-to-key.pem> -L 3000:localhost:3000 -L 9090:localhost:9090 ubuntu@<EC2_PUBLIC_IP>
```

## 📂 Repository Structure

```text
MyWeatherApplication/
├── .github/
│   └── workflows/
│       └── ci.yaml             # CI/CD pipeline
├── monitoring/                 # Observability stack configs
│   ├── config.alloy            # Grafana Alloy log/metrics collector config
│   ├── loki-config.yaml        # Loki log aggregation config
│   └── prometheus.yaml         # Prometheus scrape config
├── nginx/
│   └── nginx.conf              # Nginx reverse proxy config
├── docker-compose.yaml          # Orchestrates Database, Backend API & Frontend UI
├── .env                        # Local secrets & environment config (ignored by git)
├── .gitignore                  # Git suppression rules for .NET, Docker, and secrets
├── src/
│   ├── backend/                # .NET 10 Web API (Clean Architecture)
│   │   ├── MyWeatherApplication.Domain/             # Core Entities & Business Logic
│   │   ├── MyWeatherApplication.Application/        # CQRS Queries, Commands, MediatR Handlers
│   │   ├── MyWeatherApplication.Infrastructure/     # EF Core, PostgreSQL Persistence, External API Clients
│   │   └── WeatherAPI/         # API Controllers & Presentation Layer          
│   ├── frontend/               # Blazor Web Application
│   |   └── WeatherBlazor/      # UI Components & State Management
│   └── shared/                 # Shared Class Library
│       └── WeatherApplication.Contracts/  # Common DTOs
├── tests/
|   └── WeatherAPI.Tests        # xUnit, Testcontainers, WireMock & Verify Tests
└── README.md

```

---

## 🔗 Main API Endpoints

### 🔑 Authentication

| Method | Endpoint | Description |
| --- | --- | --- |
| `POST` | `/api/auth/register` | Register a new user account |
| `POST` | `/api/auth/login` | Authenticate user and receive JWT bearer token |

### 🌤️ Weather

| Method | Endpoint | Description |
| --- | --- | --- |
| `GET` | `/api/weather/current` | Get real-time weather details for a target location |
| `GET` | `/api/weather/forecast` | Retrieve weather forecast for a target location |

---

## 📄 License

This project is open-source and available under the [MIT License](https://www.google.com/search?q=LICENSE).
