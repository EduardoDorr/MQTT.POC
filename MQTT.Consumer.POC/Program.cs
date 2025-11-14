using MQTT.Consumer.POC;

using OpenTelemetry.Metrics;

var builder = Host.CreateApplicationBuilder(args);
builder.Services.AddHostedService<MqttConsumerWorker>();
builder.Services.AddHostedService<MetricsHttpServer>();
builder.Services.AddOpenTelemetry()
    .WithMetrics(x =>
    {
        x.AddRuntimeInstrumentation();
        x.AddHttpClientInstrumentation();
        x.AddAspNetCoreInstrumentation();
        x.AddMeter("consumer");
        x.AddPrometheusExporter();
    });

var host = builder.Build();
await host.RunAsync();