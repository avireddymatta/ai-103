@description('Globally unique; becomes the custom subdomain (required for Entra auth).')
param foundryName string
param projectName string = 'rigops-dev'
param location string = resourceGroup().location
@description('Deployment name your code calls (not the model name).')
param chatDeploymentName string = 'chat-mini'
param chatModelName string            // e.g. a current mini model — check: az cognitiveservices account list-models
param chatModelVersion string
@minValue(1)
param chatCapacityKTpm int = 20       // 20 = 20,000 TPM

var foundryUserRoleId = '53ca6127-db72-4b80-b1b0-d745d6d5456d' // Foundry User (use GUIDs: names are being renamed)

resource apiIdentity 'Microsoft.ManagedIdentity/userAssignedIdentities@2023-01-31' = {
  name: 'id-rigops-api'
  location: location
}

resource foundry 'Microsoft.CognitiveServices/accounts@2025-06-01' = {
  name: foundryName
  location: location
  kind: 'AIServices'
  sku: { name: 'S0' }
  identity: { type: 'SystemAssigned' }
  properties: {
    customSubDomainName: foundryName
    allowProjectManagement: true
    disableLocalAuth: true          // keys off from day one
    publicNetworkAccess: 'Enabled'  // lean-SaaS default; see §8.3
  }
}

resource project 'Microsoft.CognitiveServices/accounts/projects@2025-06-01' = {
  parent: foundry
  name: projectName
  location: location
  identity: { type: 'SystemAssigned' }
  properties: {
    displayName: 'RigOpsAI dev'
    description: 'Module 1 reference project'
  }
}

resource chat 'Microsoft.CognitiveServices/accounts/deployments@2025-06-01' = {
  parent: foundry
  name: chatDeploymentName
  sku: { name: 'GlobalStandard', capacity: chatCapacityKTpm }
  properties: {
    model: { format: 'OpenAI', name: chatModelName, version: chatModelVersion }
    versionUpgradeOption: 'NoAutoUpgrade'   // a model upgrade is a release: run evals first
    raiPolicyName: 'Microsoft.DefaultV2'
  }
}

// The API's identity may CALL models (data action) — and nothing else.
resource apiCanCallModels 'Microsoft.Authorization/roleAssignments@2022-04-01' = {
  name: guid(foundry.id, apiIdentity.id, foundryUserRoleId)
  scope: foundry
  properties: {
    principalId: apiIdentity.properties.principalId
    principalType: 'ServicePrincipal'
    roleDefinitionId: subscriptionResourceId('Microsoft.Authorization/roleDefinitions', foundryUserRoleId)
  }
}

output openAIEndpoint string = 'https://${foundryName}.openai.azure.com/openai/v1/'
output projectEndpoint string = 'https://${foundryName}.services.ai.azure.com/api/projects/${projectName}'
output apiIdentityClientId string = apiIdentity.properties.clientId
