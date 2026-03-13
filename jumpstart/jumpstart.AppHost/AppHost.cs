var builder = DistributedApplication.CreateBuilder(args);

var postgres = builder.AddPostgres("postgres")
    .WithPgAdmin().WithLifetime(ContainerLifetime.Persistent);
    
var postgresdb = postgres.AddDatabase("postgresdb");

var apiService = builder.AddProject<Projects.jumpstart_ApiService>("apiservice")
    .WaitFor(postgresdb)
    .WithReference(postgresdb)
    .WithHttpHealthCheck("/health");


builder.AddProject<Projects.jumpstart_Web>("webfrontend")
    .WithExternalHttpEndpoints()
    .WithHttpHealthCheck("/health")
    .WithReference(apiService)
    .WaitFor(apiService);

builder.Build().Run();
