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
            var result = await _companyService.CreateCompanyAsync(companyCreatedRequest);
            if (!result.IsSuccess)
                return StatusCode(500, result.Error);

            _logger.LogInformation("Creating company with ID: {Id}, Name: {Name}", result.Value!.Id, result.Value.Name);
            return Ok(result.Value);
        }

        [HttpGet("company/Get/{id}")]
        public async Task<IActionResult> GetCompanyById([FromRoute] Guid id)
        {
            var company = await _companyService.GetCompany(id);
            if (!company.IsSuccess)
                return company.ErrorCode == "NOT_FOUND" ? NotFound(company.Error) : StatusCode(500, company.Error);
            _logger.LogInformation("Fetching Company with ID: {Id}", id);
            return Ok(company.Value);
        }
        [HttpPut("company/update/{id}")]
        public async Task<IActionResult> UpdateCompanyGeneralInformation([FromRoute] Guid id, [FromBody] CompanyGeneralInformationUpdateRequest companyUpdate)
        {
           var companyGeneralInfoUpdateEvent = await _companyService.UpdateCompanyGeneralInformationAsync(id,companyUpdate);
            if (!companyGeneralInfoUpdateEvent.IsSuccess)
            {
                return companyGeneralInfoUpdateEvent.ErrorCode == "NOT_FOUND" ? NotFound(companyGeneralInfoUpdateEvent.Error) : StatusCode(500, companyGeneralInfoUpdateEvent.Error);
            }
            _logger.LogInformation("Updated Company with ID: {Id}", id);
            return Ok(companyGeneralInfoUpdateEvent.Value);
        }

        [HttpPut("company/update/paymentinformation/{id}")]
        public async Task<IActionResult> UpdateCompanyPaymentInformation([FromRoute] Guid id, [FromBody] UpdateCompanyPaymentinformationRequest paymentInfoUpdate)
        {
            var paymentInfoUpdateEvent = await _companyService.UpdateCompanyPaymentInformation(id,paymentInfoUpdate); 
            if (!paymentInfoUpdateEvent.IsSuccess)            {
                return paymentInfoUpdateEvent.ErrorCode switch
                {
                    "NOT_FOUND" => NotFound(paymentInfoUpdateEvent.Error),
                    "INVALID_BIC" => BadRequest(paymentInfoUpdateEvent.Error),
                    "INVALID_EAN" => BadRequest(paymentInfoUpdateEvent.Error),
                    "INVALID_IBAN" => BadRequest(paymentInfoUpdateEvent.Error),
                   _               => StatusCode(500, paymentInfoUpdateEvent.Error) // If it's an error code we haven't anticipated, return a 500 with the error message
                };
            }
            _logger.LogInformation("Updated Payment Information for Company with ID: {Id}", id);
            return Ok(paymentInfoUpdateEvent.Value);
        }

        [HttpPut("company/update/requirements/{id}")]
        public async Task<IActionResult> UpdateCompanyRequirementsOfStudent([FromRoute] Guid id, [FromBody] UpdateRequirementsRequest requirementsUpdate)
        {
            var requirement = GetCompanyById(id);
            
           var requirementsUpdateEvent = await _companyService.UpdateCompanyRequirements(id,requirementsUpdate);
            if (!requirementsUpdateEvent.IsSuccess)            {
                return requirementsUpdateEvent.ErrorCode == "NOT_FOUND" ? NotFound(requirementsUpdateEvent.Error) : StatusCode(500, requirementsUpdateEvent.Error);
            }
            _logger.LogInformation("Updated Requirements of Student for Company with ID: {Id}", id);
            return Ok(requirementsUpdateEvent.Value);
        }
        [HttpDelete("company/delete/{id}")]
        public async Task<IActionResult> DeleteCompany([FromRoute] Guid id)
        {
            var companyDeletedEvent = await _companyService.DeleteCompany(id);
            
           // _logger.LogInformation("Deleted Company with ID: {Id},{Name},{CVR}", id, company.Name, company.CVR);
           if (!companyDeletedEvent.IsSuccess) {
                return companyDeletedEvent.ErrorCode == "NOT_FOUND" ? NotFound(companyDeletedEvent.Error) : StatusCode(500, companyDeletedEvent.Error);
            }
            _logger.LogInformation("Deleted Company with ID: {Id}", id);
            return Ok(companyDeletedEvent.Value);
        }
        
       
    }
}
