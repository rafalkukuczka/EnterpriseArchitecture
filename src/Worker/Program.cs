using Infrastructure.DependencyInjection;
using Worker;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddHostedService<OutboxWorker>();

var host = builder.Build();
host.Run();
