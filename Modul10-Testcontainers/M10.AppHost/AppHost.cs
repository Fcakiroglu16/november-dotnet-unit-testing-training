var builder = DistributedApplication.CreateBuilder(args);

var postgres = builder.AddPostgres("postgres")
    .WithImageTag("17-alpine");

var ticketsDb = postgres.AddDatabase("tickets");

var redis = builder.AddRedis("redis")
    .WithImageTag("7-alpine");

// AddDotnetProject deneysel (ASPIREDOTNETPROJECT001); API'de launchSettings.json olmadığından HTTP uç noktası burada tanımlanır.
#pragma warning disable ASPIREDOTNETPROJECT001
builder.AddDotnetProject("api", "../M10.ContainerApi/M10.ContainerApi.csproj")
    .WithHttpEndpoint()
    .WithReference(ticketsDb, connectionName: "Postgres")
    .WithReference(redis, connectionName: "Redis")
    .WithEnvironment("Database__MigrateOnStartup", "true")
    .WithHttpHealthCheck("/health")
    .WaitFor(ticketsDb)
    .WaitFor(redis);
#pragma warning restore ASPIREDOTNETPROJECT001

builder.Build().Run();
