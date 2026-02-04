using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace company.Shared.Events;

public class StudentCompanyConnected
{
    public Guid Id { get; set; }
    public Guid StudentId { get; set; }
    public Guid CompanyId { get; set; }
    public EStatus Status { get; set; }

    public enum EStatus
    {
        UnderConsideration,
        Employee,
        Rejected,
        ExEmployee
    }
}
