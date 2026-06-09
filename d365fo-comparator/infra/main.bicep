@description('Base name for all resources')
param baseName string = 'd365comparator'

@description('Azure region')
param location string = resourceGroup().location

@description('SKU for App Service Plan')
param appServiceSku string = 'D2'

module kv 'keyvault.bicep' = {
  name: 'keyvault'
  params: {
    baseName: baseName
    location: location
  }
}

module sql 'sql.bicep' = {
  name: 'sql'
  params: {
    baseName: baseName
    location: location
  }
}

resource appServicePlan 'Microsoft.Web/serverfarms@2023-01-01' = {
  name: '${baseName}-plan'
  location: location
  sku: { name: appServiceSku }
  properties: { reserved: false }
}

resource apiApp 'Microsoft.Web/sites@2023-01-01' = {
  name: '${baseName}-api'
  location: location
  identity: { type: 'SystemAssigned' }
  properties: {
    serverFarmId: appServicePlan.id
    siteConfig: {
      appSettings: [
        { name: 'KeyVault__VaultUri', value: kv.outputs.vaultUri }
        { name: 'ASPNETCORE_ENVIRONMENT', value: 'Production' }
      ]
    }
  }
}

// Grant API app access to Key Vault
resource kvAccessPolicy 'Microsoft.KeyVault/vaults/accessPolicies@2023-07-01' = {
  name: '${baseName}-kv/add'
  properties: {
    accessPolicies: [
      {
        tenantId: subscription().tenantId
        objectId: apiApp.identity.principalId
        permissions: { secrets: [ 'get', 'list' ] }
      }
    ]
  }
}

output apiUrl string = 'https://${apiApp.properties.defaultHostName}'
output kvUri string = kv.outputs.vaultUri
