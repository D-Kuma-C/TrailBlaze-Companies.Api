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
        public record CompanyGeneralInformationUpdateRequest(
            string Name,
            string CVR,
            CompanyCreated.CompanyStatus Status,
            string contact_name,
            string contact_email,
            string contact_phone,
            string Street,
            string City,
            ushort Zip,
            string PreliminaryNotes);
        public record DeleteCompanyRequest(
         string Name,
         string CVR
            );
        public record UpdateCompanyPaymentinformationRequest(
         string IBAN,
         string BIC,
         string EAN,
         string AccountNumber,
         string RegNumber,
         string VatCode
            ); 
        public record RequirementsRequest(
          List<StudentSkills> Skills,
         string Personality,
         string work_style
            ); 
        public record SkillsUpdatedRequest(
          List<StudentSkills> Skills
            ); 
        public record personalityUpdateRequest(
            string Personality
            ); 
        public record WorkStyleUpdateRequest(
            string WorkStyle
            ); 
        public record UpdateIBANRequest(
         string IBAN
            ); 
        public record UpdateBICRequest(
         string BIC
            ); 
        public record UpdateEANRequest(
          string EAN  ); 
        public record UpdateAccountNumberRequest(
           string accountNumber );
        public record UpdateRegNumberRequest(
            string regNumber);
        [HttpPut("company")]
        public async Task<IActionResult> CreateCompany([FromBody] CompanyCreatedRequest companyCreatedRequest)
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

        [HttpGet("company/Get/{id}")]
        public async Task<IActionResult> GetCompanyById([FromRoute] Guid id)
        {
            var companyObject = await _querySession.LoadAsync<Company>(id);
            _logger.LogInformation("Fetching Company with ID: {Id}", id);
            return Ok(companyObject);
        }
        [HttpPut("company/update/{id}")]
        public async Task<IActionResult> UpdateCompanyGeneralInformation([FromRoute] Guid id, [FromBody] CompanyGeneralInformationUpdateRequest companyUpdate)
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
        //Add payment information below seems unnecessary since Companies by default have the Iban and variables and so on empty. no need to add create them on company when they exist by default.
        //[HttpPut("company/Add/paymentinformation{id}")]
        //public async Task<IActionResult> AddCompanyPaymentinformation([FromRoute] Guid id, [FromBody] UpdateCompanyPaymentinformationRequest companyPaymentInformationProcessed)
        //{
        //    await using var session = _store.LightweightSession();
        //    var company = await _querySession.LoadAsync<Company>(id);
        //    if (company == null)
        //    {
        //        _logger.LogWarning("Company with ID: {Id} not found for adding payment information", id);
        //        return NotFound();
        //    }
        //    var paymentInfoEvent = new CompanyPaymentInformationProcessed
        //    {
        //        IBAN = companyPaymentInformationProcessed.IBAN,
        //        BIC = companyPaymentInformationProcessed.BIC,
        //        EAN = companyPaymentInformationProcessed.EAN,
        //        AccountNumber = companyPaymentInformationProcessed.AccountNumber,
        //        RegNumber = companyPaymentInformationProcessed.RegNumber,
        //        VatCode = companyPaymentInformationProcessed.VatCode
        //    };
        //    session.Events.Append(id, paymentInfoEvent);
        //    _outboxRepository.AddOutboxMessage(new OutboxMessage(paymentInfoEvent));
        //    await _outboxRepository.SaveChangesAsync();
        //    await session.SaveChangesAsync();
        //    _logger.LogInformation("Added Payment Information for Company with ID: {Id}", id);
        //    return Ok(paymentInfoEvent);
        //}

        [HttpPut("company/Add/requirements/{id}")]
        public async Task<IActionResult> AddCompanyRequirementsOfStudent([FromRoute] Guid id, [FromBody] RequirementsRequest requirementsCreated)
        { 
            
            await using var session = _store.LightweightSession();
            var company = await _querySession.LoadAsync<Company>(id);
            if (company == null)
            {
                _logger.LogWarning("Company with ID: {Id} not found for adding requirements", id);
                return NotFound();
            }
            var requirementsEvent = new RequirementsCreated
            {
                Skills = requirementsCreated.Skills,
                Personality = requirementsCreated.Personality,
                work_style = requirementsCreated.work_style
            };
            session.Events.Append(id, requirementsEvent);
            _outboxRepository.AddOutboxMessage(new OutboxMessage(requirementsEvent));
            await _outboxRepository.SaveChangesAsync();
            await session.SaveChangesAsync();
            _logger.LogInformation("Added Requirements of Student for Company with ID: {Id}", id);
            return Ok(requirementsEvent);
        }

        [HttpPatch("company/update/paymentinformation/{id}")]
        public async Task<IActionResult> UpdateCompanyPaymentInformation([FromRoute] Guid id, [FromBody] UpdateCompanyPaymentinformationRequest paymentInfoUpdate)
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
            //if (!paymentInfoUpdate.EAN.All(char.IsDigit))
            //{
            //    _logger.LogWarning("Invalid EAN format for Company with ID: {Id}", id);
            //    return BadRequest("EAN must contain only numeric characters.");
            //}
            //    if (paymentInfoUpdate.EAN.Length < 8 || paymentInfoUpdate.EAN.Length > 13)
            //{
            //    _logger.LogWarning("Invalid EAN length for Company with ID: {Id}", id);
            //    return BadRequest("EAN must be between 8 and 13 characters long.");

            //} 
            //    if (!paymentInfoUpdate.BIC.All(char.IsLetter))
            //{
            //    _logger.LogWarning("Invalid BIC format for Company with ID: {Id}", id);
            //    return BadRequest("BIC must contain only alphabetic characters.");
            //}
            //if (!paymentInfoUpdate.BIC.All(char.IsUpper))
            //{
            //    _logger.LogWarning("Invalid BIC format for Company with ID: {Id}", id);
            //    return BadRequest("BIC must contain only Uppercase alphabetic characters.");
            //}
            //if (paymentInfoUpdate.BIC.Length <8 || paymentInfoUpdate.BIC.Length >11)
            //{
            //    _logger.LogWarning("Invalid BIC length for Company with ID: {Id}", id);
            //    return BadRequest("BIC must be between 8 and 11 characters long.");
            //}


            session.Events.Append(id, paymentInfoUpdateEvent);
            _outboxRepository.AddOutboxMessage(new OutboxMessage(paymentInfoUpdateEvent));
            await _outboxRepository.SaveChangesAsync();
            await session.SaveChangesAsync();
            _logger.LogInformation("Updated Payment Information for Company with ID: {Id}", id);
            return Ok(paymentInfoUpdateEvent);
        }

        [HttpPatch("company/update/requirements/{id}")]
        public async Task<IActionResult> UpdateCompanyRequirementsOfStudent([FromRoute] Guid id, [FromBody] RequirementsRequest requirementsUpdate)
        {
            var requirement = GetCompanyById(id);
            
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
        [HttpDelete("company/delete/{id}")]
        public async Task<IActionResult> DeleteCompany([FromRoute] Guid id)
        {
            await using var session = _store.LightweightSession();
            var company = await _querySession.LoadAsync<Company>(id);
            if (company == null)
            {
                _logger.LogWarning("Company with ID: {Id} not found for deletion", id);
                return NotFound();
            }
            var companyDeletedEvent = new CompanyDeleted
            {
                Id = id,
                Name = company.Name,
                CVR = company.CVR
            };
            session.Events.ArchiveStream(id);
            session.HardDelete(company);

            await session.SaveChangesAsync();
            _logger.LogInformation("Deleted Company with ID: {Id},{Name},{CVR}", id, company.Name, company.CVR);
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
        [HttpPatch("company/update/personality{id}")]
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
        }
        //public bool IsAllUppercase(string str)
        //{
        //    return str.All(char.IsUpper);
        //}
    }
}
