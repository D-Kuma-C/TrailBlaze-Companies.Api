using company.Shared.Events;
using company.Shared.Models;
using Marten.Events.Aggregation;

namespace company.Api.Projection
{
    public class CompanyProjection : SingleStreamProjection<Company, Guid>
    {
        public void Apply(CompanyCreated companyCreated, Company company)
        {
            company.Apply(companyCreated);
         }

        public void Apply(StudentCompanyConnected studentCompanyConnected, Company company)
        {
            company.Apply(studentCompanyConnected);
        } 
        /* public void Apply(CompanyDeleted companyDeleted, Company company)
        {
            company.Apply(companyDeleted);
        } */
    }
}
