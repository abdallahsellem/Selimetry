using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting;
using Selimetry.DBContext;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Selimetry.Models;
using Selimetry.Services.MetricsCalculators;
using Selimetry.Services;

namespace Selimetry.Services.BackGroundServices
{
    public class MetricsAggregatorService : BackgroundService
    {
        private readonly TimeSpan _aggregationWindow = TimeSpan.FromMinutes(5);
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly List<IMetricCalculator> _calculators;
        private readonly KafkaConsumerService _kafkaConsumerService;
        private readonly ILogger<MetricsAggregatorService> _logger;

        public MetricsAggregatorService(IServiceScopeFactory scopeFactory, KafkaConsumerService kafkaConsumerService, ILogger<MetricsAggregatorService> logger)
        {
            _scopeFactory = scopeFactory;
            _kafkaConsumerService = kafkaConsumerService;
            _logger = logger;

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
            _logger.LogInformation($"Metrics Aggregator Service started at {DateTimeOffset.Now}");

            var buffer = new List<Log>();
            var lastAggregationTime = DateTime.UtcNow;
            var aggregationInterval = TimeSpan.FromSeconds(90);

            try
            {
                while (!stoppingToken.IsCancellationRequested)
                {
                    try
                    {
                        while (_kafkaConsumerService.Reader.TryRead(out var log))
                        {
                            buffer.Add(log);
                            if (buffer.Count >= 1000)
                            {
                                await ProcessBufferAsync(buffer, stoppingToken);
                                buffer.Clear();
                                lastAggregationTime = DateTime.UtcNow;
                            }
                        }

                        if (buffer.Count > 0 && (DateTime.UtcNow - lastAggregationTime) > aggregationInterval)
                        {
                            await ProcessBufferAsync(buffer, stoppingToken);
                            buffer.Clear();
                            lastAggregationTime = DateTime.UtcNow;
                        }

                        if (!await _kafkaConsumerService.Reader.WaitToReadAsync(stoppingToken))
                        {
                            break;
                        }
                    }
                    catch (OperationCanceledException)
                    {
                        break;
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError($"Error in aggregator loop: {ex.Message}");
                    }
                }
            }
            finally
            {
                if (buffer.Count > 0)
                {
                    await ProcessBufferAsync(buffer, CancellationToken.None);
                }
                _logger.LogInformation($"Metrics Aggregator Service stopped at {DateTimeOffset.Now}");
            }
        }

        private async Task ProcessBufferAsync(List<Log> logs, CancellationToken token)
        {
            if (logs.Count == 0) return;

            _logger.LogInformation($"Processing batch of {logs.Count} logs...");
            var now = DateTime.UtcNow;

            using var scope = _scopeFactory.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            _logger.LogInformation($"Connected to database ***********************");

            foreach (var calculator in _calculators)
            {
                try
                {
                    var metrics = await calculator.CalculateMetricsAsync(logs, now);

                    if (metrics.Any())
                    {
                        _logger.LogInformation($"Add New Metrics");
                        context.Metrics.AddRange(metrics);
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError($"Error in {calculator.MetricCategory} calculator: {ex.Message}");
                }
            }

            await context.SaveChangesAsync(token);
            _logger.LogInformation("Batch processed and saved.");
        }
    }
}
