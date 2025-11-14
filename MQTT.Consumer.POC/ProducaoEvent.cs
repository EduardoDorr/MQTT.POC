using System.Text.Json.Serialization;

namespace MQTT.Consumer.POC;

public sealed record ProducaoEvent(
    [property: JsonPropertyName("setor")] string Setor,
    [property: JsonPropertyName("maquina")] int Maquina,
    [property: JsonPropertyName("quantidade")] int Quantidade,
    [property: JsonPropertyName("tempoCiclo")] int TempoCiclo,
    [property: JsonPropertyName("timestamp")] DateTime Timestamp);