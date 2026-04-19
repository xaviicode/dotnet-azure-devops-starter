<div align="center">

# 🚀 .NET Azure DevOps Starter Kit

[![.NET 8](https://img.shields.io/badge/.NET-8.0-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)](https://dotnet.microsoft.com)
[![.NET Framework](https://img.shields.io/badge/.NET_Framework-4.8-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)](https://dotnet.microsoft.com)
[![Azure DevOps](https://img.shields.io/badge/Azure_DevOps-0078D7?style=for-the-badge&logo=azure-devops&logoColor=white)](https://dev.azure.com)
[![Docker](https://img.shields.io/badge/Docker-2496ED?style=for-the-badge&logo=docker&logoColor=white)](https://docker.com)
[![Bicep](https://img.shields.io/badge/Bicep-IaC-0089D6?style=for-the-badge&logo=microsoftazure&logoColor=white)](https://learn.microsoft.com/bicep)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow?style=for-the-badge)](LICENSE)

<br/>

> **Template de CI/CD listo para usar** con dos escenarios reales:
> `.NET Framework 4.8` (legacy empresarial) y `.NET 8 + Docker` (proyectos modernos).

<br/>

![Legacy](https://img.shields.io/badge/Escenario_1-.NET_Framework_4.8_|_MSBuild_|_Windows_Agent-blue?style=flat-square)
![Modern](https://img.shields.io/badge/Escenario_2-.NET_8_|_Docker_|_ACR_|_Linux_Agent-brightgreen?style=flat-square)

</div>

---

## ¿Por qué dos escenarios?

La mayoría de empresas en Latam tiene **código legacy en .NET Framework 4.8** y quiere migrar gradualmente a .NET moderno. Este repo muestra cómo manejar los dos mundos con Azure DevOps, ideal para equipos en transición.

| | .NET Framework 4.8 | .NET 8 Moderno |
|---|---|---|
| **Agente** | Windows (`windows-latest`) | Linux (`ubuntu-latest`) |
| **Build** | MSBuild + NuGet | dotnet CLI |
| **Deploy** | Azure Web App (Windows) | Docker → ACR → Web App for Containers |
| **Tests** | MSTest / NUnit | xUnit + coverlet |
| **Velocidad** | Media | Rápida |
| **Costo agente** | Mayor | Menor |

---

## 🗂️ Estructura del proyecto

```
dotnet-azure-devops-starter/
│
├── 📋 pipelines/
│   ├── azure-pipelines-net48.yml     ← CI/CD para .NET Framework 4.8
│   └── azure-pipelines-net8.yml      ← CI/CD para .NET 8 + Docker
│
├── 🐳 docker/
│   └── Dockerfile                    ← Multi-stage build para .NET 8
│
├── 🏗️ infra/
│   └── main.bicep                    ← App Service Plan + Web App (ambos runtimes)
│
├── 📦 apps/
│   ├── legacy-net48/
│   │   └── src/LegacyApi/            ← Web API .NET 4.8 (Products CRUD)
│   └── modern-net8/
│       ├── src/ModernApi/            ← Minimal API .NET 8 (Products CRUD)
│       └── tests/ModernApi.Tests/    ← Tests unitarios xUnit
│
└── 📄 docs/
    └── variables-guide.md            ← Guía de variables Azure DevOps
```

---

## 🔄 Flujo CI/CD

```mermaid
flowchart TD
    PR[📥 Pull Request] -->|trigger| CI

    subgraph CI["CI — Build & Test"]
        direction LR
        B1[restore] --> B2[build] --> B3[test] --> B4[coverage]
    end

    CI -->|merge a develop| S1

    subgraph S1["Stage: Staging"]
        NET48S[🪟 .NET 4.8\nAzure Web App\nWindows]
        NET8S[🐧 .NET 8\nDocker → ACR\nWeb App Container]
    end

    S1 -->|approval gate| S2

    subgraph S2["Stage: Production"]
        NET48P[🪟 .NET 4.8\nProducción]
        NET8P[🐧 .NET 8\nProducción]
    end
```

---

## 🐳 Docker — Multi-stage Build

```dockerfile
# Stage 1: Build con SDK completo
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
# ...compila y publica

# Stage 2: Runtime mínimo (imagen final ~200MB vs ~700MB con SDK)
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
# ...solo el runtime + tu dll
```

**Buenas prácticas aplicadas:**
- ✅ Multi-stage build (imagen de producción sin SDK)
- ✅ Usuario no-root por seguridad
- ✅ Cache de capas (`.csproj` antes del código fuente)
- ✅ Puerto configurable via `ASPNETCORE_URLS`

---

## ⚙️ Pipelines en detalle

<details>
<summary><b>📋 Pipeline .NET Framework 4.8 — azure-pipelines-net48.yml</b></summary>

**Agente:** `windows-latest`

| Stage | Qué hace |
|-------|---------|
| `Build` | NuGet restore → MSBuild Release → publica artefacto `.zip` |
| `DeployStaging` | Deploy a Azure Web App (Windows) en staging |
| `DeployProd` | Deploy a producción con approval gate |

**Variables requeridas:**
- `AZURE_SERVICE_CONNECTION`
- `WEBAPP_NAME_STAGING`
- `WEBAPP_NAME_PROD`

</details>

<details>
<summary><b>📋 Pipeline .NET 8 — azure-pipelines-net8.yml</b></summary>

**Agente:** `ubuntu-latest`

| Stage | Qué hace |
|-------|---------|
| `BuildAndTest` | dotnet restore → build → test → coverage → publica resultados |
| `DockerBuild` | Build imagen Docker → push a Azure Container Registry |
| `DeployStaging` | Deploy contenedor a Azure Web App for Containers (staging) |
| `DeployProd` | Deploy a producción con approval gate |

**Variables requeridas:**
- `AZURE_SERVICE_CONNECTION`
- `ACR_NAME` + `ACR_SERVICE_CONNECTION`
- `WEBAPP_NAME_STAGING` + `WEBAPP_NAME_PROD`

Ver [`docs/variables-guide.md`](docs/variables-guide.md) para instrucciones completas.

</details>

---

## 🏗️ Infraestructura como Código (Bicep)

```bash
# Desplegar Web App para .NET 8 en ambiente dev
az deployment group create \
  --resource-group rg-myapp-dev \
  --template-file infra/main.bicep \
  --parameters appName=myapp environment=dev runtimeType=net8-container

# Desplegar Web App para .NET 4.8 en staging
az deployment group create \
  --resource-group rg-myapp-staging \
  --template-file infra/main.bicep \
  --parameters appName=myapp environment=staging runtimeType=net48
```

---

## 🚀 Inicio rápido

### .NET 8 — Local con Docker

```bash
# Build y run con Docker
docker build -f docker/Dockerfile -t modern-api .
docker run -p 8080:8080 modern-api

# Abrir Swagger UI
# http://localhost:8080/swagger
```

### .NET 8 — Sin Docker

```bash
cd apps/modern-net8/src/ModernApi
dotnet run
# API disponible en https://localhost:5001
```

### Ejecutar tests

```bash
cd apps/modern-net8
dotnet test tests/ModernApi.Tests/ --collect:"XPlat Code Coverage"
```

---

## 📡 Endpoints de la API

| Método | Endpoint | Descripción |
|--------|----------|-------------|
| `GET` | `/health` | Health check + versión del framework |
| `GET` | `/api/products` | Lista productos activos |
| `GET` | `/api/products/{id}` | Obtiene producto por ID |
| `POST` | `/api/products` | Crea nuevo producto |

*(Mismos endpoints en ambos escenarios — misma API, diferente runtime)*

---

<div align="center">

## 👨‍💻 Autor

**Oscar López** — DevOps Engineer

[![GitHub](https://img.shields.io/badge/GitHub-xaviicode-181717?style=for-the-badge&logo=github)](https://github.com/xaviicode)
[![LinkedIn](https://img.shields.io/badge/LinkedIn-Oscar_López-0A66C2?style=for-the-badge&logo=linkedin)](https://www.linkedin.com/in/oscar-javier-l%C3%B3pez-g%C3%B3mez-08a355a3/)
[![Salesforce Demo](https://img.shields.io/badge/Demo_1-Salesforce_CI/CD-00A1E0?style=for-the-badge&logo=salesforce)](https://github.com/xaviicode/salesforce-cicd-azure-devops)

<br/>

*¿Necesitas configurar CI/CD para tu proyecto .NET o migrar de 4.8 a .NET moderno?*
*→ [Contáctame en LinkedIn](https://www.linkedin.com/in/oscar-javier-l%C3%B3pez-g%C3%B3mez-08a355a3/)*

<br/>

![MIT License](https://img.shields.io/badge/License-MIT-green?style=flat-square)
![PRs Welcome](https://img.shields.io/badge/PRs-Welcome-brightgreen?style=flat-square)

</div>
