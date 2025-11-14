namespace MQTT.Consumer.POC;

public class MetricsHttpServer : BackgroundService
{
    private readonly Prometheus.KestrelMetricServer _server;

    public MetricsHttpServer()
    {
        _server = new Prometheus.KestrelMetricServer(port: 9090);
    }

    protected override Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _server.Start();
        return Task.CompletedTask;
    }

    public override Task StopAsync(CancellationToken cancellationToken)
    {
        _server.Stop();
        return Task.CompletedTask;
    }
}