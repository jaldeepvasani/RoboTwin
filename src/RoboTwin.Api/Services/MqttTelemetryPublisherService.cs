using System.Text.Json;
using System.Text.Json.Serialization;
using MQTTnet;
using MQTTnet.Client;
using MQTTnet.Protocol;
using RoboTwin.Core.Simulation;

namespace RoboTwin.Api.Services;

public record MqttStatusSnapshot(
    bool Enabled,
    bool IsConnected,
    string BrokerHost,
    int BrokerPort,
    string Topic,
    long PublishedMessages,
    string? LastError
);

public class MqttTelemetryPublisherService : BackgroundService
{
    private readonly RobotSimulationEngine _engine;
    private readonly IConfiguration _config;
    private readonly ILogger<MqttTelemetryPublisherService> _logger;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        Converters = { new JsonStringEnumConverter() }
    };

    private bool _isConnected;
    private long _publishedCount;
    private string? _lastError;

    public MqttTelemetryPublisherService(
        RobotSimulationEngine engine,
        IConfiguration config,
        ILogger<MqttTelemetryPublisherService> logger)
    {
        _engine = engine;
        _config = config;
        _logger = logger;
    }

    public MqttStatusSnapshot GetStatus() => new(
        Enabled: _config.GetValue("Mqtt:Enabled", true),
        IsConnected: _isConnected,
        BrokerHost: _config["Mqtt:BrokerHost"] ?? "broker.hivemq.com",
        BrokerPort: _config.GetValue("Mqtt:BrokerPort", 1883),
        Topic: _config["Mqtt:Topic"] ?? "robotwin/cell01/telemetry",
        PublishedMessages: Interlocked.Read(ref _publishedCount),
        LastError: _lastError
    );

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        if (!_config.GetValue("Mqtt:Enabled", true))
        {
            _logger.LogInformation("MQTT telemetry publisher is disabled via configuration.");
            return;
        }

        string host = _config["Mqtt:BrokerHost"] ?? "broker.hivemq.com";
        int port = _config.GetValue("Mqtt:BrokerPort", 1883);
        string topic = _config["Mqtt:Topic"] ?? "robotwin/cell01/telemetry";

        var factory = new MqttFactory();
        using var client = factory.CreateMqttClient();

        var options = new MqttClientOptionsBuilder()
            .WithTcpServer(host, port)
            .WithClientId($"robotwin-cell01-{Guid.NewGuid():N}")
            .WithCleanSession()
            .Build();

        using var timer = new PeriodicTimer(TimeSpan.FromMilliseconds(500));

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                if (!client.IsConnected)
                {
                    await client.ConnectAsync(options, stoppingToken);
                    _isConnected = true;
                    _lastError = null;
                    _logger.LogInformation("Connected to MQTT broker {Host}:{Port}", host, port);
                }

                var snapshot = _engine.GetCurrentSnapshot();
                string payload = JsonSerializer.Serialize(snapshot, JsonOptions);

                var message = new MqttApplicationMessageBuilder()
                    .WithTopic(topic)
                    .WithPayload(payload)
                    .WithQualityOfServiceLevel(MqttQualityOfServiceLevel.AtMostOnce)
                    .Build();

                await client.PublishAsync(message, stoppingToken);
                Interlocked.Increment(ref _publishedCount);

                await timer.WaitForNextTickAsync(stoppingToken);
            }
            catch (OperationCanceledException)
            {
                break;
            }
            catch (Exception ex)
            {
                _isConnected = false;
                _lastError = ex.Message;
                _logger.LogWarning("MQTT publish failed ({Message}). Retrying in 5s...", ex.Message);
                await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
            }
        }
    }
}
