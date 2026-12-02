var builder = DistributedApplication.CreateBuilder(args);

builder.AddProject<Projects.progict test>("progict test");

builder.Build().Run();
