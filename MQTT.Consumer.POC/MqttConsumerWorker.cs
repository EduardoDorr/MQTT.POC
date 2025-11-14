using Microsoft.Extensions.Configuration;

using MongoDB.Driver;

using MQTTnet;

using System.Text;
using System.Text.Json;

namespace MQTT.Consumer.POC;

public class MqttConsumerWorker : BackgroundService
{
    private readonly ILogger<MqttConsumerWorker> _logger;
    private readonly MqttClientFactory _mqttFactory;
    private readonly IMongoCollection<ProducaoEvent> _collection;
    private readonly string _mqttHost;
    private readonly int _mqttPort;

    public MqttConsumerWorker(ILogger<MqttConsumerWorker> logger, IConfiguration configuration)
    {
        _logger = logger;

        var mongo = new MongoClient(configuration.GetValue<string>("MONGO_CONN"));
        var db = mongo.GetDatabase("fabrica");
        _collection = db.GetCollection<ProducaoEvent>("eventos");

        _mqttFactory = new MqttClientFactory();
        _mqttHost = configuration.GetValue<string>("MQTT_HOST");
        _mqttPort = configuration.GetValue<int>("MQTT_PORT");
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var mqttClient = _mqttFactory.CreateMqttClient();

        var options = new MqttClientOptionsBuilder()
            .WithTcpServer(_mqttHost, _mqttPort)
            .WithClientId("ingestor-1")
            .Build();

        mqttClient.ApplicationMessageReceivedAsync += async e =>
        {
            try
            {
                _logger.LogInformation("Recebendo mensagem do MQTT Broker");

                var json = e.ApplicationMessage.Payload.IsEmpty
                    ? "{}"
                    : Encoding.UTF8.GetString(e.ApplicationMessage.Payload);

                var data = JsonSerializer.Deserialize<ProducaoEvent>(json);

                if (data != null)
                    await _collection.InsertOneAsync(data);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
            }
        };

        _logger.LogInformation("Conectando no MQTT Broker");

        await mqttClient.ConnectAsync(options, stoppingToken);

        var mqttSubscribeOptions = _mqttFactory
            .CreateSubscribeOptionsBuilder()
            .WithTopicFilter("producao/linha1")
            .Build();

        _logger.LogInformation("Inscrevendo no MQTT Broker");

        await mqttClient.SubscribeAsync(mqttSubscribeOptions, stoppingToken);

        await Task.Delay(Timeout.Infinite, stoppingToken);
    }
}