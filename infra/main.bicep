// =============================================================================
// Infraestructura mínima — Azure Web App
// Despliega: App Service Plan + Web App (Windows para .NET 4.8 / Linux para .NET 8)
// =============================================================================

@description('Nombre base del proyecto (ej: myapp-dev)')
param appName string

@description('Región de Azure')
param location string = resourceGroup().location

@description('Ambiente de despliegue')
@allowed(['dev', 'staging', 'prod'])
param environment string = 'dev'

@description('Tipo de runtime: "net48" para legacy, "net8-container" para moderno')
@allowed(['net48', 'net8-container'])
param runtimeType string = 'net8-container'

// Variables internas
var planName = '${appName}-plan-${environment}'
var webAppName = '${appName}-${environment}'
var isLinux = runtimeType == 'net8-container'
var skuName = environment == 'prod' ? 'S1' : 'B1'

// =============================================================================
// App Service Plan
// =============================================================================
resource appServicePlan 'Microsoft.Web/serverfarms@2023-01-01' = {
  name: planName
  location: location
  sku: {
    name: skuName
    tier: environment == 'prod' ? 'Standard' : 'Basic'
  }
  kind: isLinux ? 'linux' : 'windows'
  properties: {
    reserved: isLinux
  }
}

// =============================================================================
// Web App — .NET 4.8 (Windows)
// =============================================================================
resource webAppNet48 'Microsoft.Web/sites@2023-01-01' = if (runtimeType == 'net48') {
  name: webAppName
  location: location
  properties: {
    serverFarmId: appServicePlan.id
    siteConfig: {
      netFrameworkVersion: 'v4.8'
      use32BitWorkerProcess: false
      alwaysOn: environment == 'prod'
      appSettings: [
        { name: 'ASPNET_ENV', value: environment }
      ]
    }
    httpsOnly: true
  }
}

// =============================================================================
// Web App — .NET 8 Container (Linux)
// =============================================================================
resource webAppNet8 'Microsoft.Web/sites@2023-01-01' = if (runtimeType == 'net8-container') {
  name: webAppName
  location: location
  properties: {
    serverFarmId: appServicePlan.id
    siteConfig: {
      linuxFxVersion: 'DOCKER|mcr.microsoft.com/dotnet/samples:aspnetapp'
      alwaysOn: environment == 'prod'
      appSettings: [
        { name: 'ASPNETCORE_ENVIRONMENT', value: environment }
        { name: 'WEBSITES_PORT', value: '8080' }
      ]
    }
    httpsOnly: true
  }
}

// =============================================================================
// Outputs
// =============================================================================
output webAppUrl string = 'https://${webAppName}.azurewebsites.net'
output webAppName string = webAppName
output planName string = planName
