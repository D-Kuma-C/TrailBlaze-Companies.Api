using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace company.Shared.Events
{
    public class StudentCompanyConnected
    {
        public Guid id {get; set;}
        public Guid StudentId {get; set;}
        public Guid CompanyId {get; set;} 
        public EStatus status {get; set;}
    } 
    public enum EStatus
    {
        UnderConsideration,
        Employee,
        Rejected,
        ExEmployee 
    }
}
