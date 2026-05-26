var builder = DistributedApplication.CreateBuilder(args);

var cache = builder.AddRedis("cache");

var postgres = builder.AddPostgres("postgres")
    .WithPgAdmin();

var database = postgres.AddDatabase("RentalDb");

var apiService = builder
    .AddProject<Projects.LocationApp_ApiService>("apiservice")
    .WithHttpHealthCheck("/health")
    .WithReference(database);

builder.AddProject<Projects.LocationApp_Web>("webfrontend")
    .WithExternalHttpEndpoints()
    .WithHttpHealthCheck("/health")
    .WithReference(cache)
    .WaitFor(cache)
    .WithReference(apiService)
    .WaitFor(apiService);

builder.AddProject<Projects.LocationApp_Gateway>("gateway")
    .WithReference(apiService)
    .WithExternalHttpEndpoints();

builder.Build().Run();