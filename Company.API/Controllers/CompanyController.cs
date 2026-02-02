using company.Infrastructure;
using company.Shared.Events;
using company.Shared.Models;
using Company.API.Services;
using Marten;
using Microsoft.AspNetCore.Mvc;
using static Company.API.DTO.CompanyDTOs;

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
        private readonly ICompanyServiceInterface _companyService;

        public CompanyController(ILogger<CompanyController> logger, IDocumentStore store, IQuerySession querySession, IOutboxRepository outboxRepository, ICompanyServiceInterface companyServiceInterface)
        {
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _store = store ?? throw new ArgumentNullException(nameof(store));
            _querySession = querySession ?? throw new ArgumentNullException(nameof(querySession));
            _outboxRepository = outboxRepository ?? throw new ArgumentNullException(nameof(outboxRepository));
            _companyService = companyServiceInterface ?? throw new ArgumentException(nameof(companyServiceInterface));
        }

       
        [HttpPut("company")]
        public async Task<IActionResult> CreateCompany([FromBody] CompanyCreatedRequest companyCreatedRequest)
        {
            var company = await _companyService.CreateCompanyAsync(companyCreatedRequest);   

            _logger.LogInformation("Creating company with ID: {Id}, Name: {Name}", company.Id, company.Name);

            
            return Ok(company);
        }

        [HttpGet("company/Get/{id}")]
        public async Task<IActionResult> GetCompanyById([FromRoute] Guid id)
        {
            
            var company = await _companyService.GetCompany(id);
            _logger.LogInformation("Fetching Company with ID: {Id}", id);
            return Ok(company);
        }
        [HttpPut("company/update/{id}")]
        public async Task<IActionResult> UpdateCompanyGeneralInformation([FromRoute] Guid id, [FromBody] CompanyGeneralInformationUpdateRequest companyUpdate)
        {
           var companyGeneralInfoUpdateEvent = await _companyService.UpdateCompanyGeneralInformationAsync(id,companyUpdate);
            _logger.LogInformation("Updated Company with ID: {Id}", id);
            return Ok(companyGeneralInfoUpdateEvent);
        }

        [HttpPut("company/update/paymentinformation/{id}")]
        public async Task<IActionResult> UpdateCompanyPaymentInformation([FromRoute] Guid id, [FromBody] UpdateCompanyPaymentinformationRequest paymentInfoUpdate)
        {
            var paymentInfoUpdateEvent = await _companyService.UpdateCompanyPaymentInformation(id,paymentInfoUpdate);
            _logger.LogInformation("Updated Payment Information for Company with ID: {Id}", id);
            return Ok(paymentInfoUpdateEvent);
        }

        [HttpPut("company/update/requirements/{id}")]
        public async Task<IActionResult> UpdateCompanyRequirementsOfStudent([FromRoute] Guid id, [FromBody] UpdateRequirementsRequest requirementsUpdate)
        {
            var requirement = GetCompanyById(id);
            
           var requirementsUpdateEvent = await _companyService.UpdateCompanyRequirements(id,requirementsUpdate);
            _logger.LogInformation("Updated Requirements of Student for Company with ID: {Id}", id);
            return Ok(requirementsUpdateEvent);
        }
        [HttpDelete("company/delete/{id}")]
        public async Task<IActionResult> DeleteCompany([FromRoute] Guid id)
        {
            var companyDeletedEvent = _companyService.DeleteCompany(id);
            
           // _logger.LogInformation("Deleted Company with ID: {Id},{Name},{CVR}", id, company.Name, company.CVR);
           _logger.LogInformation("Deleted Company with ID: {Id}", id);
            return Ok(companyDeletedEvent);
        }
        [HttpPatch("company/update/skills{id}")]
        public async Task<IActionResult> UpdateCompanyParsedSkills([FromRoute] Guid id, [FromBody] SkillsUpdatedRequest parsedSkillsUpdate)
        {
            await using var session = _store.LightweightSession();
            var company = await _querySession.LoadAsync<Company>(id);
            if (company == null)
            {
                _logger.LogWarning("Company with ID: {Id} not found for parsed skills update", id);
                return NotFound();
            }
            var parsedSkillsUpdateEvent = new SkillsUpdated
            {
                Skills = parsedSkillsUpdate.Skills
            };
            session.Events.Append(id, parsedSkillsUpdateEvent);
            _outboxRepository.AddOutboxMessage(new OutboxMessage(parsedSkillsUpdateEvent));
            await _outboxRepository.SaveChangesAsync();
            await session.SaveChangesAsync();
            _logger.LogInformation("Updated Parsed Skills for Company with ID: {Id}", id);
            return Ok(parsedSkillsUpdateEvent);
        }
       /*  [HttpPatch("company/update/personality{id}")]
        public async Task<IActionResult> UpdateCompanyPersonality([FromRoute] Guid id, [FromBody] personalityUpdateRequest personalityUpdate)
        {
            await using var session = _store.LightweightSession();
            var company = await _querySession.LoadAsync<Company>(id);
            if (company == null)
            {
                _logger.LogWarning("Company with ID: {Id} not found for personality update", id);
                return NotFound();
            }
            var personalityUpdateEvent = new PersonalityUpdated
            {
                Personality = personalityUpdate.Personality
            };
            session.Events.Append(id, personalityUpdateEvent);
            _outboxRepository.AddOutboxMessage(new OutboxMessage(personalityUpdateEvent));
            await _outboxRepository.SaveChangesAsync();
            await session.SaveChangesAsync();
            _logger.LogInformation("Updated Personality for Company with ID: {Id}", id);
            return Ok(personalityUpdateEvent);
        }
        [HttpPatch("company/update/Workstyle")]
        public async Task<IActionResult> UpdateCompanyWorkStyle([FromRoute] Guid id, [FromBody] WorkStyleUpdateRequest workStyleUpdate)
        {
            await using var session = _store.LightweightSession();
            var company = await _querySession.LoadAsync<Company>(id);
            if (company == null)
            {
                _logger.LogWarning("Company with ID: {Id} not found for work style update", id);
                return NotFound();
            }
            var workStyleUpdateEvent = new WorkStyleUpdated
            {
                WorkStyle = workStyleUpdate.WorkStyle
            };
            session.Events.Append(id, workStyleUpdateEvent);
            _outboxRepository.AddOutboxMessage(new OutboxMessage(workStyleUpdateEvent));
            await _outboxRepository.SaveChangesAsync();
            await session.SaveChangesAsync();
            _logger.LogInformation("Updated Work Style for Company with ID: {Id}", id);
            return Ok(workStyleUpdateEvent);
        }
        [HttpPatch("company/update/IBAN")]
        public async Task<IActionResult> UpdateCompanyIBAN([FromRoute] Guid id, [FromBody] UpdateIBANRequest IBANUpdate)
        {
            await using var session = _store.LightweightSession();
            var company = await _querySession.LoadAsync<Company>(id);
            if (company == null)
            {
                _logger.LogWarning("Company with ID: {Id} not found for work style update", id);
                return NotFound();
            }
            var IBANUpdateEvent = new IBANUpdated
            {
                IBAN = IBANUpdate.IBAN
            };
            session.Events.Append(id, IBANUpdateEvent);
            _outboxRepository.AddOutboxMessage(new OutboxMessage(IBANUpdateEvent));
            await _outboxRepository.SaveChangesAsync();
            await session.SaveChangesAsync();
            _logger.LogInformation("Updated Work Style for Company with ID: {Id}", id);
            return Ok(IBANUpdateEvent);
        }
        [HttpPatch("company/update/BIC")]
        public async Task<IActionResult> UpdateCompanyBIC([FromRoute] Guid id, [FromBody] UpdateBICRequest BICUpdate)
        {
            await using var session = _store.LightweightSession();
            var company = await _querySession.LoadAsync<Company>(id);
            if (company == null)
            {
                _logger.LogWarning("Company with ID: {Id} not found for BIC update", id);
                return NotFound();
            }
            var BICUpdateEvent = new BICUpdated
            {
                BIC = BICUpdate.BIC
            };
            session.Events.Append(id, BICUpdateEvent);
            _outboxRepository.AddOutboxMessage(new OutboxMessage(BICUpdateEvent));
            await _outboxRepository.SaveChangesAsync();
            await session.SaveChangesAsync();
            _logger.LogInformation("Updated BIC for Company with ID: {Id}", id);
            return Ok(BICUpdateEvent);
        }
        [HttpPatch("company/update/EAN")]
        public async Task<IActionResult> UpdateCompanyEAN([FromRoute] Guid id, [FromBody] UpdateEANRequest EANUpdate)
        {
            await using var session = _store.LightweightSession();
            var company = await _querySession.LoadAsync<Company>(id);
            if (company == null)
            {
                _logger.LogWarning("Company with ID: {Id} not found for EAN update", id);
                return NotFound();
            }
            var EANUpdateEvent = new EANUpdated
            {
                EAN = EANUpdate.EAN
            };
            session.Events.Append(id, EANUpdateEvent);
            _outboxRepository.AddOutboxMessage(new OutboxMessage(EANUpdateEvent));
            await _outboxRepository.SaveChangesAsync();
            await session.SaveChangesAsync();
            _logger.LogInformation("Updated EAN for Company with ID: {Id}", id);
            return Ok(EANUpdateEvent);
        } 
        [HttpPatch("company/update/AccountNumber")]
        public async Task<IActionResult> UpdateCompanyAccountNumber([FromRoute] Guid id, [FromBody] UpdateAccountNumberRequest accountNumberUpdate)
        {
            await using var session = _store.LightweightSession();
            var company = await _querySession.LoadAsync<Company>(id);
            if (company == null)
            {
                _logger.LogWarning("Company with ID: {Id} not found for Account Number update", id);
                return NotFound();
            }
            var accountNumberUpdateEvent = new AccountNumberUpdated
            {
                AccountNumber = accountNumberUpdate.accountNumber
            };
            session.Events.Append(id, accountNumberUpdateEvent);
            _outboxRepository.AddOutboxMessage(new OutboxMessage(accountNumberUpdateEvent));
            await _outboxRepository.SaveChangesAsync();
            await session.SaveChangesAsync();
            _logger.LogInformation("Updated Account Number for Company with ID: {Id}", id);
            return Ok(accountNumberUpdateEvent);
        }
        [HttpPatch("company/update/RegNumber")]
        public async Task<IActionResult> UpdateCompanyRegNumber([FromRoute] Guid id, [FromBody] UpdateRegNumberRequest regNumberUpdate)
        {
            await using var session = _store.LightweightSession();
            var company = await _querySession.LoadAsync<Company>(id);
            if (company == null)
            {
                _logger.LogWarning("Company with ID: {Id} not found for Reg Number update", id);
                return NotFound();
            }
            var regNumberUpdateEvent = new RegNumberUpdated
            {
                RegNumber = regNumberUpdate.regNumber
            };
            session.Events.Append(id, regNumberUpdateEvent);
            _outboxRepository.AddOutboxMessage(new OutboxMessage(regNumberUpdateEvent));
            await _outboxRepository.SaveChangesAsync();
            await session.SaveChangesAsync();
            _logger.LogInformation("Updated Reg Number for Company with ID: {Id}", id);
            return Ok(regNumberUpdateEvent);
        } */
       
    }
}
