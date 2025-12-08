using Confluent.Kafka;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System.Text.Json;
using Selimetry.Models;
using System.Threading.Channels;

namespace Selimetry.Services.BackGroundServices
{
    public class KafkaConsumerService : BackgroundService
    {
        private readonly IConsumer<string, string> _consumer;
        private readonly Channel<Log> _logChannel;
        private readonly ILogger<KafkaConsumerService> _logger;

        public ChannelReader<Log> Reader => _logChannel.Reader;

        public KafkaConsumerService(ILogger<KafkaConsumerService> logger)
        {
            _logger = logger;
            var config = new ConsumerConfig
            {
                BootstrapServers = "kafka:29092",
                GroupId = "selimetry-group-new",
                AutoOffsetReset = AutoOffsetReset.Earliest,
                EnableAutoCommit = false,
                StatisticsIntervalMs = 0
            };

            //Delay untill Kafka is Fully Runnable 
            Task.Delay(5 * 1000).Wait();
            _consumer = new ConsumerBuilder<string, string>(config)
                .SetErrorHandler((_, e) => _logger.LogError($"Error: {e.Reason}"))
                .Build();

            _consumer.Subscribe("logs-topic");

            _logChannel = Channel.CreateBounded<Log>(new BoundedChannelOptions(10000)
            {
                FullMode = BoundedChannelFullMode.Wait
            });

            _logger.LogInformation("Kafka Consumer initialized and subscribed to 'logs-topic'");
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            await Task.Yield();

            _logger.LogInformation("Starting to consume messages...");

            try
            {
                while (!stoppingToken.IsCancellationRequested)
                {
                    try
                    {
                        var result = _consumer.Consume(TimeSpan.FromMilliseconds(100));

                        if (result != null)
                        {
                            try
                            {
                                var log = JsonSerializer.Deserialize<Log>(result.Message.Value);
                                if (log != null)
                                {
                                    await _logChannel.Writer.WriteAsync(log, stoppingToken);
                                }
                            }
                            catch (JsonException ex)
                            {
                                _logger.LogError($"Error deserializing log: {ex.Message}");
                            }
                        }
                    }
                    catch (ConsumeException e)
                    {
                        _logger.LogError($"Consume error: {e.Error.Reason}");
                    }
                }
            }
            catch (OperationCanceledException)
            {
                // Graceful shutdown
            }
            finally
            {
                _consumer.Close();
                _logChannel.Writer.Complete();
            }
        }

        public override void Dispose()
        {
            _consumer?.Dispose();
            base.Dispose();
        }
    }
}