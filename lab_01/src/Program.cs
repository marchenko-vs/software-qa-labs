using BlitzFlug;
using Microsoft.EntityFrameworkCore;
using BlitzFlug.Data;
using BlitzFlug.Models;

var builder = WebApplication.CreateBuilder(args);
var startup = new Startup(builder.Configuration);

startup.ConfigureServices(builder.Services);

builder.Services.AddDbContext<BlitzFlugContext>(options =>
    options.UseSqlServer("server=localhost;database=BlitzFlug;Integrated Security=true;Trusted_Connection=true;TrustServerCertificate=true;User Id=admin;Password=admin;"));

var app = builder.Build();

startup.Configure(app, app.Environment);
