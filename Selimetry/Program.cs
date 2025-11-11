using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Selimetry.DBContext;
using System;
using Selimetry.Mappings;
using Selimetry.Repositories;
using Selimetry.Services.BackGroundServices;
using Selimetry.Services.MetricsCalculators;
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new ArgumentNullException("DefaultConnection", "DB connection string 'DefaultConnection' doesn't exist.");

Console.WriteLine($"Using connection string: {connectionString}");

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(connectionString));
builder.Services.AddScoped<LogsRepository>();
builder.Services.AddScoped<MetricRepository>();

builder.Services.AddScoped<IMetricCalculator, RequestCountCalculator>();
builder.Services.AddScoped<IMetricCalculator, ErrorRateCalculator>();
builder.Services.AddScoped<IMetricCalculator, ActivityByHourCalculator>();
builder.Services.AddScoped<IMetricCalculator, ExceptionRateCalculator>();
builder.Services.AddScoped<IMetricCalculator, HealthScoreCalculator>();
builder.Services.AddAutoMapper(typeof(LogsMapper));
builder.Services.AddHostedService<MetricsAggregatorService>();

var app = builder.Build();
// //Auto-migrate database on startup
//using (var scope = app.Services.CreateScope())
//{
//    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
//    db.Database.Migrate();
//}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
