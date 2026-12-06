var builder = DistributedApplication.CreateBuilder(args);

builder.AddAzureContainerAppEnvironment("youtube-summarizer-env");

var openAiEndpoint = builder.AddParameter("openai-endpoint");
var openAiApiKey = builder.AddParameter("openai-api-key", secret: true);
var openAiDeploymentName = builder.AddParameter("openai-deployment-name");

var apiapp = builder.AddDotnetProject("apiapp", "../../backend/AspireYouTubeSummariser.ApiApp/AspireYouTubeSummariser.ApiApp.csproj")
                    .WithExternalHttpEndpoints()
                    .WithEnvironment("OpenAI__Endpoint", openAiEndpoint)
                    .WithEnvironment("OpenAI__ApiKey", openAiApiKey)
                    .WithEnvironment("OpenAI__DeploymentName", openAiDeploymentName);

builder.AddDotnetProject("webapp", "../../frontend/AspireYouTubeSummariser.WebApp/AspireYouTubeSummariser.WebApp.csproj")
       .WithExternalHttpEndpoints()
       .WithReference(apiapp);

builder.Build().Run();
