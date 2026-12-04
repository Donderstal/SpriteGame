using SpriteGame.AppHost;

var builder = DistributedApplication.CreateBuilder(args);

var cache = builder.AddRedis("cache");
var postgres = builder.AddPostgres("postgres")
    .WithDataVolume(isReadOnly: false)
    .WithPgWeb(pgWeb => pgWeb.WithHostPort(5050));

var database = postgres.AddDatabase("spritegame");

var editorBackend = builder.AddDockerfile("editor-api", "..", "SpriteGame.Editor/Dockerfile")
    .WithHttpEndpoint(port: 5101, targetPort: 8080, name: "editor-api")
    .AddApiResources(database, cache);

builder.AddDockerfile("editor-frontend", "../editor-frontend")
    .WithHttpEndpoint(port: 5103, targetPort: 80)
    .WithExternalHttpEndpoints()
    .WithEnvironment("API_URL", editorBackend.GetEndpoint("editor-api"))
    .WaitFor(editorBackend);

builder.AddDockerfile("game-api", "..", "SpriteGame.Game/Dockerfile")
    .WithHttpEndpoint(port: 5104, targetPort: 8080)
    .AddApiResources(database, cache)
    .WaitFor(editorBackend);


builder.Build().Run();
