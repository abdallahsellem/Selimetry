using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting;
using Selimetry.DBContext;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Selimetry.Models;
using Selimetry.Services.MetricsCalculators;

namespace Selimetry.Services.BackGroundServices
{
    public class MetricsAggregatorService : BackgroundService
    {
        private readonly TimeSpan _interval = TimeSpan.FromSeconds(250);
        private readonly TimeSpan _aggregationWindow = TimeSpan.FromMinutes(5);
        private readonly SemaphoreSlim _lock = new(1, 1);
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly List<IMetricCalculator> _calculators;

        public MetricsAggregatorService(IServiceScopeFactory scopeFactory)
        {
            _scopeFactory = scopeFactory;

            // Register all metric calculators
            _calculators = new List<IMetricCalculator>
            {
                new RequestCountCalculator(),
                new ErrorRateCalculator(),
                new LogsPerMinuteCalculator(_aggregationWindow),
                new ActivityByHourCalculator(),
                new ExceptionRateCalculator(),
                new HealthScoreCalculator()
            };
        }
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            using var timer = new PeriodicTimer(_interval);
            Console.WriteLine($"Metrics Aggregator Service started at {DateTimeOffset.Now}");

            try
            {
                while (await timer.WaitForNextTickAsync(stoppingToken))
                {
                    if (stoppingToken.IsCancellationRequested)
                        break;

                    if (!await _lock.WaitAsync(0, stoppingToken))
                    {
                        Console.WriteLine("Previous execution still running — skipping this tick.");
                        continue;
                    }

                    try
                    {
                        var start = DateTime.UtcNow;
                        await RunAggregationJobAsync(stoppingToken);
                        var elapsed = DateTime.UtcNow - start;
                        Console.WriteLine("Job completed in {0} ms", elapsed.TotalMilliseconds);
                    }
                    catch (OperationCanceledException)
                    {
                        Console.WriteLine("Operation canceled — stopping background service.");
                        break;
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("Error while executing job: {0}", ex);
                    }
                    finally
                    {
                        _lock.Release();
                    }
                }
            }
            finally
            {
                Console.WriteLine($"Metrics Aggregator Service stopped at {DateTimeOffset.Now}");
            }
        }

        private async Task RunAggregationJobAsync(CancellationToken token)
        {
            Console.WriteLine("=== Running Metrics Aggregation at {0} ===", DateTimeOffset.Now);

            using var scope = _scopeFactory.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var comparisonService = new MetricComparisonService();

            var cutoffTime = DateTime.UtcNow.Subtract(_aggregationWindow);
            var now = DateTime.UtcNow;

            // Get all logs within the aggregation window
            var recentLogs = await context.Logs
                .Where(l => l.Timestamp >= cutoffTime)
                .ToListAsync();
            Console.WriteLine("Fetched {0} logs from database", recentLogs.Count);
            Console.WriteLine("Aggregation window: {0} to {1}", cutoffTime, now);
            if (!recentLogs.Any())
            {
                Console.WriteLine("No logs found in the aggregation window.");
                return;
            }

            Console.WriteLine("Processing {0} logs from the last {1} minutes",
                recentLogs.Count, _aggregationWindow.TotalMinutes);

            var allMetrics = new List<Metric>();

            // Run all calculators
            foreach (var calculator in _calculators)
            {
                try
                {
                    Console.WriteLine("Running {0} calculator...", calculator.MetricCategory);
                    var metrics = await calculator.CalculateMetricsAsync(recentLogs, now);

                    if (metrics.Any())
                    {
                        allMetrics.AddRange(metrics);
                        Console.WriteLine("  ✓ Generated {0} metrics", metrics.Count);
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("  ✗ Error in {0} calculator: {1}", calculator.MetricCategory, ex.Message);
                }
            }

            // Filter only changed metrics
            var changedMetrics = await comparisonService.FilterChangedMetrics(context, allMetrics);

            // Save to database
            if (changedMetrics.Any())
            {
                context.Metrics.AddRange(changedMetrics);
                await context.SaveChangesAsync();
                Console.WriteLine("✓ Saved {0} new metrics to database (out of {1} calculated)",
                    changedMetrics.Count, allMetrics.Count);
            }
            else
            {
                Console.WriteLine("✓ No new metrics to insert (no changes detected)");
            }

            Console.WriteLine("=== Job finished at {0} ===\n", DateTimeOffset.Now);
        }
    }
}
