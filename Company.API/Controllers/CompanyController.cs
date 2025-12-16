using company.Infrastructure;
using company.Shared.Events;
using company.Shared.Models;
using Marten;
using Microsoft.AspNetCore.Mvc;

namespace company.Api.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class CompanyController : ControllerBase
    {
        private readonly ILogger<CompanyController> _logger;
        private readonly IDocumentStore _store;
        private readonly IQuerySession _querySession;
        private readonly IOutboxRepository _outboxRepository;

        public CompanyController(ILogger<CompanyController> logger, IDocumentStore store, IQuerySession querySession, IOutboxRepository outboxRepository)
        {
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _store = store ?? throw new ArgumentNullException(nameof(store));
            _querySession = querySession ?? throw new ArgumentNullException(nameof(querySession));
            _outboxRepository = outboxRepository ?? throw new ArgumentNullException(nameof(outboxRepository));
        }

        public record CompanyCreatedRequest(string name, string CVR, CompanyCreated.CompanyStatus Status, string contact_name, string contract_email, string contract_phone, string street, string city, ushort zip);

        [HttpPut("company")]
        public async Task<IActionResult> CreateStudent([FromBody] CompanyCreatedRequest companyCreatedRequest)
        {
            var company = new CompanyCreated()
            {
                Name = companyCreatedRequest.name,
                CVR = companyCreatedRequest.CVR,
                Status = companyCreatedRequest.Status,
                contact_name = companyCreatedRequest.contact_name,
                contact_email = companyCreatedRequest.contract_email,
                contact_phone = companyCreatedRequest.contract_phone,
                Street = companyCreatedRequest.street,
                City = companyCreatedRequest.city,
                Zip = companyCreatedRequest.zip,
                Id = Guid.CreateVersion7()
            };

            _logger.LogInformation("Creating company with ID: {Id}, Name: {Name}", company.Id, company.Name);

            await using var session = _store.LightweightSession();
            session.Events.StartStream(company.Id, company);

            _outboxRepository.AddOutboxMessage(new OutboxMessage(company));
            await _outboxRepository.SaveChangesAsync();

            await session.SaveChangesAsync();
            return Ok(company);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetStudentById([FromRoute] Guid id)
        {
            var companyObject = await _querySession.LoadAsync<Company>(id);
            _logger.LogInformation("Fetching Company with ID: {Id}", id);
            return Ok(companyObject);
        }
    }
}
