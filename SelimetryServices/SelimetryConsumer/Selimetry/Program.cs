using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Selimetry.DBContext;
using System;
using Selimetry.Services.BackGroundServices;
using Selimetry.Services.MetricsCalculators;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new ArgumentNullException("DefaultConnection", "DB connection string 'DefaultConnection' doesn't exist.");

Console.WriteLine($"Using connection string: {connectionString}");

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(connectionString));

builder.Services.AddScoped<IMetricCalculator, RequestCountCalculator>();
builder.Services.AddScoped<IMetricCalculator, ErrorRateCalculator>();
builder.Services.AddScoped<IMetricCalculator, ActivityByHourCalculator>();
builder.Services.AddScoped<IMetricCalculator, ExceptionRateCalculator>();
builder.Services.AddScoped<IMetricCalculator, HealthScoreCalculator>();

// Register KafkaConsumerService as Singleton so it can be injected into MetricsAggregatorService
builder.Services.AddSingleton<KafkaConsumerService>();
// Register it as a HostedService using the same singleton instance
builder.Services.AddHostedService<KafkaConsumerService>(provider => provider.GetRequiredService<KafkaConsumerService>());

builder.Services.AddHostedService<MetricsAggregatorService>();

var app = builder.Build();

app.Run();
