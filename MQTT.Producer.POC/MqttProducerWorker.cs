using MQTTnet;

using System.Text.Json;

namespace MQTT.Producer.POC;

public class MqttProducerWorker : BackgroundService
{
    private readonly ILogger<MqttProducerWorker> _logger;
    private readonly MqttClientFactory _mqqtFactory;
    private readonly string _mqttHost;
    private readonly int _mqttPort;

    public MqttProducerWorker(ILogger<MqttProducerWorker> logger, IConfiguration configuration)
    {
        _logger = logger;
        _mqqtFactory = new MqttClientFactory();
        _mqttHost = configuration.GetValue<string>("MQTT_HOST");
        _mqttPort = configuration.GetValue<int>("MQTT_PORT");
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var mqttClient = _mqqtFactory.CreateMqttClient();

        var options = new MqttClientOptionsBuilder()
            .WithTcpServer(_mqttHost, _mqttPort)
            .WithClientId("producer-1")
            .Build();

        _logger.LogInformation("Conectando no MQTT Broker");

        await mqttClient.ConnectAsync(options, stoppingToken);

        var random = new Random();

        while (!stoppingToken.IsCancellationRequested)
        {
            var payload = new
            {
                setor = $"S{random.Next(1, 5)}",
                maquina = random.Next(1, 30),
                quantidade = random.Next(1, 20),
                tempoCiclo = random.Next(500, 3000),
                timestamp = DateTime.UtcNow
            };

            var json = JsonSerializer.Serialize(payload);

            var message = new MqttApplicationMessageBuilder()
                .WithTopic("producao/linha1")
                .WithPayload(json)
                .WithQualityOfServiceLevel(MQTTnet.Protocol.MqttQualityOfServiceLevel.AtLeastOnce)
                .Build();

            if (!mqttClient.IsConnected)
                await mqttClient.ConnectAsync(options, stoppingToken);

            _logger.LogInformation("Enviando mensagem para o MQTT Broker");

            await mqttClient.PublishAsync(message, stoppingToken);

            await Task.Delay(1000, stoppingToken);
        }

        await mqttClient.DisconnectAsync();
    }
}