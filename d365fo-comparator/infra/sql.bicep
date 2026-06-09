param baseName string
param location string

@secure()
param adminPassword string = newGuid()

resource sqlServer 'Microsoft.Sql/servers@2023-05-01-preview' = {
  name: '${baseName}-sql'
  location: location
  properties: {
    administratorLogin: 'comparatoradmin'
    administratorLoginPassword: adminPassword
    minimalTlsVersion: '1.2'
  }
}

resource sqlDb 'Microsoft.Sql/servers/databases@2023-05-01-preview' = {
  parent: sqlServer
  name: 'ComparatorDB'
  location: location
  sku: { name: 'Basic', tier: 'Basic' }
}

output sqlServerFqdn string = sqlServer.properties.fullyQualifiedDomainName
