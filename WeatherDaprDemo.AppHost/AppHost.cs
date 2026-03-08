using CommunityToolkit.Aspire.Hosting.Dapr;

var builder = DistributedApplication.CreateBuilder(args);

var pubsub = builder.AddDaprPubSub("pubsub");

var importer = builder.AddProject<Projects.WeatherDaprDemo_Importer>("weatherimporter")
    .WithDaprSidecar(o =>
    {
        o.WithOptions(new DaprSidecarOptions
        {
            AppPort = 5279,
            PlacementHostAddress = "",
            SchedulerHostAddress = "",
        });
        o.WithReference(pubsub);
    });

builder.AddProject<Projects.WeatherDaprDemo_Sync>("weathersync")
    .WaitFor(importer)
    .WithDaprSidecar(o =>
    {
        o.WithOptions(new DaprSidecarOptions
        {
            PlacementHostAddress = "",
            SchedulerHostAddress = "",
        });
        o.WithReference(pubsub);
    });

// builder.AddProject<Projects.WeatherDaprDemo_Api>("weatherapi");

builder.Build().Run();
