using company.Infrastructure;
using company.Shared;
using company.Shared.Dispatcher;
using OpenTelemetry;
using OpenTelemetry.Context.Propagation;
using System.Diagnostics;

namespace company.EventDispatcher;

public interface IDispatchService
{
    Task GetAndPublishMessages();
}

public class DispatchService : IDispatchService
{
    public static ActivitySource ActivitySource = new ActivitySource(Settings.companyEventDispatcherName, "1.0.0");
    public static TextMapPropagator Propagator = Propagators.DefaultTextMapPropagator;

    private readonly IOutboxRepository outboxRepository;
    private readonly ILogger<DispatchService> logger;
    private readonly IKafkaPublisher kafkaPublisher;

    public DispatchService(IOutboxRepository outboxRepository, ILogger<DispatchService> logger, IKafkaPublisher kafkaPublisher)
    {
        this.outboxRepository = outboxRepository ?? throw new ArgumentNullException(nameof(outboxRepository));
        this.logger = logger ?? throw new ArgumentNullException(nameof(logger));
        this.kafkaPublisher = kafkaPublisher ?? throw new ArgumentNullException(nameof(kafkaPublisher));
    }

    public async Task GetAndPublishMessages()
    {
        var outboxItems = await outboxRepository.GetUndispatchedItems(100).ConfigureAwait(false);
        foreach (var outboxItem in outboxItems)
        {
            try
            {
                var parentContext = Propagator.Extract(default, outboxItem, (carrier, key) => !string.IsNullOrEmpty(carrier.Traceparent) ? [carrier.Traceparent] : default);
                Baggage.Current = parentContext.Baggage;
                using var activity = ActivitySource.StartActivity("Dispatching message", ActivityKind.Producer, parentContext.ActivityContext);

                await kafkaPublisher.Publish(outboxItem);
                outboxItem.Dispatched = true;
                outboxItem.ModifiedDatetime = DateTime.UtcNow;
                await outboxRepository.SaveChangesAsync();
                logger.LogInformation("Dispatched message of type {messageType}", outboxItem.MessageType);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Could not dispatch message: {outboxId}", outboxItem.Id);
                return;
                //logger.LogError("Could not dispatch message: {outboxId}", outboxItem.Id);
                //return;
            }
        }
    }
}
