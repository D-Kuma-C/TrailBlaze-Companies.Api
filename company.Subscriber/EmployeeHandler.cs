using company.API.Services;
using company.Shared.Events;
using company.Shared.Models;
using Dafda.Consuming;
using ImTools;
using Marten;

namespace company.Subscriber;

public class EmployeeHandler : IMessageHandler<StudentCompanyConnected>
{
    private readonly IDocumentStore documentStore;
    private readonly IQuerySession querySession;
    private readonly ILogger<EmployeeHandler> logger;
    public EmployeeHandler(IDocumentStore documentStore, IQuerySession querySession, ILogger<EmployeeHandler> logger)
    {
        this.documentStore = documentStore ?? throw new ArgumentNullException(nameof(documentStore));
        this.querySession = querySession ?? throw new ArgumentNullException(nameof(querySession));
        this.logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task Handle(StudentCompanyConnected message, MessageHandlerContext context, CancellationToken cancellationToken)
    {
        var company = await querySession.LoadAsync<Company>(message.CompanyId);
        if (company == null)
        {
            throw new CompanyNotFoundException(message.CompanyId);
        } 
        var student = company.Students.FirstOrDefault(s => s.StudentId == message.StudentId);
        if (student != null)
        {
         student.Status = message.Status;   
        }
        logger.LogInformation($"Handling StudentCompanyConnected event for CompanyId: {message.CompanyId}");
        using var session = documentStore.LightweightSession();
        session.Events.Append(message.CompanyId, message);
        await session.SaveChangesAsync();
    }
}
