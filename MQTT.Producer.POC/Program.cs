using MQTT.Producer.POC;

using OpenTelemetry.Metrics;

var builder = Host.CreateApplicationBuilder(args);
builder.Services.AddHostedService<MqttProducerWorker>();
builder.Services.AddHostedService<MetricsHttpServer>();
builder.Services.AddOpenTelemetry()
    .WithMetrics(x =>
    {
        x.AddRuntimeInstrumentation();
        x.AddHttpClientInstrumentation();
        x.AddAspNetCoreInstrumentation();
        x.AddMeter("producer");
        x.AddPrometheusExporter();
    });

var host = builder.Build();
await host.RunAsync();