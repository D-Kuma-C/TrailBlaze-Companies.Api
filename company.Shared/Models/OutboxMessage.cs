using OpenTelemetry;
using OpenTelemetry.Context.Propagation;
using System.Diagnostics;
using System.Text.Json;

namespace company.Shared.Models;

public class OutboxMessage
{
    public static ActivitySource ActivitySource = new ActivitySource("outbox", "1.0.0");
    public static TextMapPropagator Propagator = Propagators.DefaultTextMapPropagator;

    public int Id { get; set; }
    public string MessageType { get; set; } = default!;
    public string Data { get; set; } = default!;
    public bool Dispatched { get; set; }
    public DateTime CreatedDatetime { get; set; }
    public DateTime? ModifiedDatetime { get; set; }
    public string? Traceparent { get; set; } = null;


    public OutboxMessage() { }

    public OutboxMessage(object message)
    {
        Data = JsonSerializer.Serialize(message, new JsonSerializerOptions(JsonSerializerDefaults.Web));
        MessageType = message.GetType().AssemblyQualifiedName ?? throw new NullReferenceException("AssemblyQualifiedName is null");
        Dispatched = false;
        CreatedDatetime = DateTime.UtcNow;
        ModifiedDatetime = null;

        using var activity = ActivitySource.StartActivity("outboxing", ActivityKind.Producer);

        Activity? currentActivity = Activity.Current;

        var context = currentActivity?.Context ?? default;

        var carrier = new Dictionary<string, string>();

        Propagator.Inject(new PropagationContext(context, Baggage.Current), carrier, InjectContextToMetadata);

        Traceparent = carrier.FirstOrDefault(p => p.Key == "traceparent").Value;

    }

    private void InjectContextToMetadata(Dictionary<string, string> metadata, string key, string value)
    {
        metadata[key] = value;
    }


    public object GetMessageToBePublished()
    {
        var type = Type.GetType(MessageType);
        ArgumentNullException.ThrowIfNull(type, $"Unable to deserialize message: {MessageType}");

        var obj = JsonSerializer.Deserialize(Data, type, new JsonSerializerOptions(JsonSerializerDefaults.Web));
        ArgumentNullException.ThrowIfNull(obj, $"Unable to deserialize message: {MessageType}");

        return obj;
    }

    public T GetMessageToBePublished<T>()
    {
        var obj = JsonSerializer.Deserialize<T>(Data, new JsonSerializerOptions(JsonSerializerDefaults.Web));
        ArgumentNullException.ThrowIfNull(obj, $"Unable to deserialize message: {MessageType}");
        return obj;
    }
}
