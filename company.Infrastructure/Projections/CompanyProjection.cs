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

        public void Apply(StudentCompanyConnected studentCompanyConnected, Company company)
        {
            company.Apply(studentCompanyConnected);
        }
    }
}
