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

    public async Task Handle(StudentCompanyConnected message, MessageHandlerContext context)
    {
        var company = await querySession.LoadAsync<Company>(message.CompanyId);
        if (company == null)
        {
            throw new Exception($"Company with id {message.CompanyId} not found");
        }
        logger.LogInformation($"Handling StudentCompanyConnected event for CompanyId: {message.CompanyId}");
        using var session = documentStore.LightweightSession();
        session.Events.Append(message.CompanyId, message);
        await session.SaveChangesAsync();
    }
    public async Task HandleRemovalofStudentFromCompany(StudentCompanyConnected message, MessageHandlerContext context)
    {
        
        var company = await querySession.LoadAsync<Company>(message.CompanyId); 
      //  var student = company.Students.FirstOrDefault(s => s.StudentId == message.StudentId);
        //if (student == null)        {
          //  throw new Exception($"Student with id {message.StudentId} not found in company with id {message.CompanyId}");
        //}
        if (company == null)
        {
            throw new Exception($"Company with id {message.CompanyId} not found");
        } 
        //student.Status = StudentCompanyConnected.EStatus.ExEmployee;
        message.Status = StudentCompanyConnected.EStatus.ExEmployee;

        logger.LogInformation($"Handling StudentCompanyConnected event for CompanyId: {message.CompanyId} Changing status of student with id {message.StudentId} to {student.Status}");
        using var session = documentStore.LightweightSession();
        session.Events.Append(message.CompanyId, message);
        await session.SaveChangesAsync();
    }
}
