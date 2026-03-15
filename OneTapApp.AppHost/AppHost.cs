var builder = DistributedApplication.CreateBuilder(args);

builder.AddProject<Projects.OneTapApp>("onetapapp");

builder.Build().Run();
