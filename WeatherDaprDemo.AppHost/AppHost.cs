var builder = DistributedApplication.CreateBuilder(args);

builder.AddProject<Projects.WeatherDaprDemo_Api>("weatherapi");

builder.Build().Run();
