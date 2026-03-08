using Microsoft.EntityFrameworkCore;
using AirTickets.Models;
using AirTickets.Data;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.Swagger;
using Swashbuckle.AspNetCore.SwaggerGen;
using Swashbuckle.AspNetCore.SwaggerUI;
using AirTickets.Dto;
using Microsoft.AspNetCore.HttpOverrides;
using System.Net;
using BenchmarkDotNet.Running;
using AirTickets.Benchmark;
using Prometheus;

using var server = new Prometheus.KestrelMetricServer(port: 1234);
server.Start();

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddDbContext<BlitzFlugContext>(options =>
    options.UseSqlServer("server=localhost,1433;database=AirTickets;Integrated Security=true;" +
    "Trusted_Connection=false;TrustServerCertificate=true;User Id=sa;Password=pass1234PASS;"));

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddSwaggerGen(options =>
{
    options.EnableAnnotations();
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Version = "v1",
        Title = "AirTickets API",
        Description = "An ASP.NET Core Web API for buying air tickets",
    });
});
builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
    options.KnownProxies.Add(IPAddress.Parse("10.0.0.100"));
});
builder.Services.AddCoreAdmin();

var app = builder.Build();

app.UseForwardedHeaders(new ForwardedHeadersOptions
{
    ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto
});


if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("/swagger/v1/swagger.json", "v1");
    options.RoutePrefix = string.Empty;
});

app.UseSwagger(options =>
{
    options.SerializeAsV2 = true;
});

app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthorization();
app.MapDefaultControllerRoute();

var summary = BenchmarkRunner.Run<BenchmarkMsSql>();

app.Run();
