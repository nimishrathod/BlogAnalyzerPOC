var builder = DistributedApplication.CreateBuilder(args);

//Define external blog service
var blogService = builder.AddExternalService("dotnet-blog",
    "https://www.milanjovanovic.tech/blog"
);

//Define AI model from GitHub models
var aiModel = builder.AddGitHubModel(
    "ai-model",
    "openai/gpt-4o-mini"
);

// Add API project with references to both services
builder.AddProject<Projects.BlogAnalyzer_Api>("api")
    .WithReference(blogService)
    .WithReference(aiModel);

builder.Build().Run();
