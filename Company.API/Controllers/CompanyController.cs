using company.API.Services;
using company.Infrastructure;
using company.Shared.Events;
using company.Shared.Models;
using Marten;
using Microsoft.AspNetCore.Mvc;
using static company.API.DTO.CompanyDTOs;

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

            _logger.LogInformation("Creating company with ID: {Id}, Name: {Name}", company.Value.Id, company.Value.Name);

            
            return Ok(company);
        }

        [HttpGet("company/Get/{id}")]
        public async Task<IActionResult> GetCompanyById([FromRoute] Guid id)
        {
            var company = await _companyService.GetCompany(id);
            if (company == null)
                return NotFound($"Company with ID: {id} not found");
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
            var companyDeletedEvent = await _companyService.DeleteCompany(id);
            
           // _logger.LogInformation("Deleted Company with ID: {Id},{Name},{CVR}", id, company.Name, company.CVR);
           _logger.LogInformation("Deleted Company with ID: {Id}", id);
            return Ok(companyDeletedEvent);
        }
        
       
    }
}
