var builder = DistributedApplication.CreateBuilder(args);

var apiService = builder.AddProject<Projects.DocGen_ApiService>("apiservice");

builder.AddProject<Projects.DocGen_Web>("webfrontend")
    .WithExternalHttpEndpoints()
    .WithReference(apiService)
    .WaitFor(apiService);

builder.Build().Run();
