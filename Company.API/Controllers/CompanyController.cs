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

        public record CompanyCreatedRequest(string name, string CVR, CompanyCreated.CompanyStatus Status, string contact_name, string contract_email, string contract_phone, string street, string city, ushort zip, string Preliminarynotes);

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
                PreliminaryNotes = companyCreatedRequest.Preliminarynotes,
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
        [HttpPut("company/update/{id}")] 
        public async Task<IActionResult> UpdateCompanyGeneralInformation([FromRoute] Guid id, [FromBody] CompanyGeneralInformationUpdate companyUpdate)
        {
            await using var session = _store.LightweightSession();
            var company = await _querySession.LoadAsync<Company>(id);
            if (company == null)
            {
                _logger.LogWarning("Company with ID: {Id} not found for update", id);
                return NotFound();
            }
            var companyGeneralInfoUpdateEvent = new CompanyGeneralInformationUpdate
            {
               
                Name = companyUpdate.Name,
                CVR = companyUpdate.CVR,
                Status = companyUpdate.Status,
                contact_name = companyUpdate.contact_name,
                contact_email = companyUpdate.contact_email,
                contact_phone = companyUpdate.contact_phone,
                Street = companyUpdate.Street,
                City = companyUpdate.City,
                Zip = companyUpdate.Zip,
                PreliminaryNotes = companyUpdate.PreliminaryNotes
            };
            session.Events.Append(id, companyGeneralInfoUpdateEvent);
            _outboxRepository.AddOutboxMessage(new OutboxMessage(companyGeneralInfoUpdateEvent));
            await _outboxRepository.SaveChangesAsync();
            await session.SaveChangesAsync();
            _logger.LogInformation("Updated Company with ID: {Id}", id);
            return Ok(companyGeneralInfoUpdateEvent);
        }
        [HttpPut("company/update/paymentinformation/{id}")] 
        public async Task<IActionResult> UpdateCompanyPaymentInformation([FromRoute] Guid id, [FromBody] CompanyPaymentinformationUpdated paymentInfoUpdate)
        {
            await using var session = _store.LightweightSession();
            var company = await _querySession.LoadAsync<Company>(id);
            if (company == null)
            {
                _logger.LogWarning("Company with ID: {Id} not found for payment information update", id);
                return NotFound();
            }
            var paymentInfoUpdateEvent = new CompanyPaymentinformationUpdated
            {
                IBAN = paymentInfoUpdate.IBAN,
                BIC = paymentInfoUpdate.BIC,
                EAN = paymentInfoUpdate.EAN,
                AccountNumber = paymentInfoUpdate.AccountNumber,
                RegNumber = paymentInfoUpdate.RegNumber,
                VatCode = paymentInfoUpdate.VatCode
            };
            session.Events.Append(id, paymentInfoUpdateEvent);
            _outboxRepository.AddOutboxMessage(new OutboxMessage(paymentInfoUpdateEvent));
            await _outboxRepository.SaveChangesAsync();
            await session.SaveChangesAsync();
            _logger.LogInformation("Updated Payment Information for Company with ID: {Id}", id);
            return Ok(paymentInfoUpdateEvent);
        }
        [HttpPut("company/update/requirements/{id}")] 
        public async Task<IActionResult> UpdateCompanyRequirementsOfStudent([FromRoute] Guid id, [FromBody] RequirementsUpdated requirementsUpdate)
        {
            await using var session = _store.LightweightSession();
            var company = await _querySession.LoadAsync<Company>(id);
            if (company == null)
            {
                _logger.LogWarning("Company with ID: {Id} not found for requirements update", id);
                return NotFound();
            }
            var requirementsUpdateEvent = new RequirementsUpdated
            {
                Skills = requirementsUpdate.Skills,              
                Personality = requirementsUpdate.Personality,
                work_style = requirementsUpdate.work_style
            };
            session.Events.Append(id, requirementsUpdateEvent);
            _outboxRepository.AddOutboxMessage(new OutboxMessage(requirementsUpdateEvent));
            await _outboxRepository.SaveChangesAsync();
            await session.SaveChangesAsync();
            _logger.LogInformation("Updated Requirements of Student for Company with ID: {Id}", id);
            return Ok(requirementsUpdateEvent);
        }
    }
}
