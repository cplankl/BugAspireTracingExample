var builder = DistributedApplication.CreateBuilder(args);

var postgres = builder.AddPostgres("postgres")
    .WithDataVolume()
    .WithLifetime(ContainerLifetime.Persistent)
    .WithHostPort(57551)
    .AddDatabase("postgresdb");

var api = builder.AddProject<Projects.Api>("api")
    .WithReference(postgres)
    .WithHttpHealthCheck("/health")
    .WaitFor(postgres);

builder.Build().Run();
