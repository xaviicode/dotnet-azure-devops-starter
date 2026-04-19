# Variables requeridas en Azure DevOps

Crea un **Variable Group** llamado `DotNet_CICD_Variables` en:
**Azure DevOps → Pipelines → Library → + Variable group**

## Variables comunes (ambos pipelines)

| Variable | Descripción | Secreto |
|----------|-------------|---------|
| `AZURE_SERVICE_CONNECTION` | Nombre del Service Connection a tu suscripción Azure | No |
| `WEBAPP_NAME_STAGING` | Nombre del Azure Web App de staging | No |
| `WEBAPP_NAME_PROD` | Nombre del Azure Web App de producción | No |

## Solo pipeline .NET 8 (contenedores)

| Variable | Descripción | Secreto |
|----------|-------------|---------|
| `ACR_NAME` | Nombre del Azure Container Registry (sin .azurecr.io) | No |
| `ACR_SERVICE_CONNECTION` | Service Connection de tipo Docker Registry hacia tu ACR | No |

## Crear el Service Connection

1. **Azure DevOps → Project Settings → Service connections → New**
2. Tipo: **Azure Resource Manager**
3. Autenticación: **Service Principal (automatic)**
4. Scope: tu suscripción o resource group específico
5. Nombre: el mismo que pusiste en `AZURE_SERVICE_CONNECTION`

## Crear el ACR Service Connection (solo .NET 8)

1. **Service connections → New → Docker Registry**
2. Registry type: **Azure Container Registry**
3. Selecciona tu ACR
4. Nombre: el mismo que pusiste en `ACR_SERVICE_CONNECTION`
