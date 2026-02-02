using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using company.Shared.Events;
using Company.API.DTO;

namespace Company.API.Services
{
    public interface ICompanyServiceInterface
    {
        Task<CompanyCreated> CreateCompanyAsync(CompanyDTOs.CompanyCreatedRequest companyCreated);
        Task<Company> GetCompany(Guid id);  
        Task<Company> DeleteCompany(Guid id); 
        Task<CompanyGeneralInformationUpdate>UpdateCompanyGeneralInformationAsync(Guid id, CompanyDTOs.CompanyGeneralInformationUpdateRequest companyGeneralInformationUpdateRequest); 
        Task<CompanyPaymentinformationUpdated>UpdateCompanyPaymentInformation(Guid id, CompanyDTOs.UpdateCompanyPaymentinformationRequest updateCompanyPaymentinformationRequest); 
        Task<RequirementsUpdated> UpdateCompanyRequirements(Guid id,CompanyDTOs.UpdateRequirementsRequest updateRequirementsRequest);
    }
    public class CompanyService
    {
        
    }
}