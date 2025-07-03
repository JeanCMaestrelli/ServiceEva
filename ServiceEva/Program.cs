using ServiceEva;
using CognyWorkerService.DTOs.RM;
using CognyWorkerService.Repository.RM;
using CognyWorkerService.Repository.Skore;
using CognyWorkerService.Services;
using CognyWorkerService.Services.Jobs;
using CognyWorkerService.Services.Schedulers;
using CognyWorkerServiceService;
using CognyWorkerServiceService.Context;
using Microsoft.Extensions.Hosting;

var builder = Host.CreateDefaultBuilder(args)
    .UseWindowsService()
    .ConfigureServices((context, services) =>
    {
        services.AddHostedService<Worker>();
        services.AddSingleton<DapperContext>();
        services.AddSingleton<Helper>();
        services.AddSingleton<EvaScheduler>();
        services.AddScoped<EvaJob>();
        services.AddScoped<RMRepository>();
        services.AddScoped<EvaRepository>();
    });

var host = builder.Build();
await host.RunAsync();
