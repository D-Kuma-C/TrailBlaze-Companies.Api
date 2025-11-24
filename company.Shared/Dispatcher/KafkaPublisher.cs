using company.Shared.Models;
using Dafda.Producing;

namespace company.Shared.Dispatcher;

public interface IKafkaPublisher
{
    Task Publish(OutboxMessage outboxMessage);
}

public class KafkaPublisher : IKafkaPublisher
{
    private readonly Producer producer;

    public KafkaPublisher(Producer producer)
    {
        this.producer = producer ?? throw new ArgumentNullException(nameof(producer));
    }

    public async Task Publish(OutboxMessage outboxMessage)
    {
        var obj = Newtonsoft.Json.JsonConvert.DeserializeObject(outboxMessage.Data, Type.GetType(outboxMessage.MessageType));

        await producer.Produce(obj);
    }
}
