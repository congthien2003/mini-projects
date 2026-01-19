var builder = DistributedApplication.CreateBuilder(args);

var cache = builder.AddRedis("cache");

builder.AddProject<Projects.LogService_API>("logservice-api");

builder.AddProject<Projects.MiniProject_Proxy>("miniproject-proxy");

builder.Build().Run();
