using Serilog;
using CompositeService.Web;
using CompositeService.Web.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Configuration.AddJsonFile("secrets.json", true);

Startup.ConfigureServices(builder.Services, builder.Configuration, builder.Environment);

builder.Host.UseSerilog((context, configuration) => configuration.ReadFrom.Configuration(context.Configuration));

var app = builder.Build();

Startup.Configure(app);

app.MapGet("/health/ready", () => "Healthy");

app.MapGet("/health/live", () => "Healthy");

app.MapControllers();

app.WarmUpCaches();

app.Run();