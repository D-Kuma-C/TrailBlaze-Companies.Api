using company.Shared.Events;
using company.Shared.Models;
using Marten.Events.Aggregation;

namespace company.Infrastructure.Projection
{
    public class CompanyProjection : SingleStreamProjection<Company, Guid>
    {
        public void Apply(CompanyCreated companyCreated, Company company)
        {
            company.Apply(companyCreated);
         } 
         public void Apply(CompanyPaymentinformationUpdated companyPaymentInformationUpdated, Company company)
        {
            company.Apply(companyPaymentInformationUpdated);
        } 
        public void Apply(CompanyGeneralInformationUpdate companyGeneralInformationUpdate, Company company)
        {
            company.Apply(companyGeneralInformationUpdate);
        } 
        public void Apply(RequirementsUpdated requirementsUpdated, Company company)
        {
            company.Apply(requirementsUpdated);
        }

        public void Apply(StudentCompanyConnected studentCompanyConnected, Company company)
        {
            company.Apply(studentCompanyConnected);
        } 
        public void Apply(CompanyDeleted companyDeleted, Company company)
        {
            company.Apply(companyDeleted);
        }
    }
}
