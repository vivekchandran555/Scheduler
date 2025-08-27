using Microsoft.EntityFrameworkCore;
using Scheduler;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddDbContext<AppDbContext>((sp, options) =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("Database"));
});

builder.Services.AddHostedService<Worker>();

var host = builder.Build();

DatabaseInitializer.Initialize(host.Services);

host.Run();
