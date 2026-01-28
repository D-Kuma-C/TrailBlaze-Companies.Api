using company.Shared.Events;
using company.Shared.Models;
using Dafda.Consuming;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using Marten;

namespace company.Subscriber;

public class EmployeeHandler : IMessageHandler<StudentCompanyConnected>
{
    private readonly IDocumentStore documentStore;
    private readonly IQuerySession querySession;
    public EmployeeHandler(IDocumentStore documentStore, IQuerySession querySession)
    {
        this.documentStore = documentStore ?? throw new ArgumentNullException(nameof(documentStore));
        this.querySession = querySession ?? throw new ArgumentNullException(nameof(querySession));
    }

    public async Task Handle(StudentCompanyConnected message, MessageHandlerContext context)
    {
        var company = querySession.LoadAsync<Company>(message.CompanyId);
        if (company == null)
        {
            throw new Exception($"Company with id {message.CompanyId} not found");
        }

        using var session = documentStore.LightweightSession();
        session.Events.Append(message.CompanyId, message);
        await session.SaveChangesAsync();
    }
}
