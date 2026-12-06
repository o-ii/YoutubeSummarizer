# Deploy to Azure Container Apps

This app uses the Aspire CLI deployment pipeline. Do not use `azd up` for deployment.

## Prerequisites

- .NET 11 SDK
- Aspire CLI 17
- Docker Desktop running
- An Azure subscription with permission to create Container Apps, a container registry, managed identities, role assignments, and Log Analytics resources
- Azure Developer CLI authenticated with `azd auth login`

## Configure deployment values

Run these commands from the repository root. Aspire stores these values outside the repository, separately for each environment.

```bash
aspire secret set Azure:CredentialSource AzureDeveloperCli --apphost AspireYouTubeSummariser/AspireYouTubeSummariser.AppHost/AspireYouTubeSummariser.AppHost.csproj --environment Production
aspire secret set Azure:Location westus3 --apphost AspireYouTubeSummariser/AspireYouTubeSummariser.AppHost/AspireYouTubeSummariser.AppHost.csproj --environment Production
aspire secret set Parameters:openai-endpoint "https://<your-openai-endpoint>" --apphost AspireYouTubeSummariser/AspireYouTubeSummariser.AppHost/AspireYouTubeSummariser.AppHost.csproj --environment Production
aspire secret set Parameters:openai-deployment-name "<your-model-deployment-name>" --apphost AspireYouTubeSummariser/AspireYouTubeSummariser.AppHost/AspireYouTubeSummariser.AppHost.csproj --environment Production
```

Set the API key with a hidden prompt so it is not saved in shell history:

```bash
aspire secret set Parameters:openai-api-key --apphost AspireYouTubeSummariser/AspireYouTubeSummariser.AppHost/AspireYouTubeSummariser.AppHost.csproj --environment Production
```

## Deploy

```bash
aspire deploy --apphost AspireYouTubeSummariser/AspireYouTubeSummariser.AppHost/AspireYouTubeSummariser.AppHost.csproj --environment Production
```

Aspire prompts for any missing Azure subscription or resource group settings. Deployment provisions Azure resources and may incur charges. The command prints the deployed app endpoints when it completes.
