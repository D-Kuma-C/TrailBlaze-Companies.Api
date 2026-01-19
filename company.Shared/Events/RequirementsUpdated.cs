using company.Shared.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace company.Shared.Events
{
    public class RequirementsUpdated
    {
        public Guid Id { get; set; }
        public required CompanyRequirementsOfStudent RequirementsOfStudent { get; set; } // the  requirements for the student.
    }
}
