using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace company.Shared.Events
{
    public class CompanyDeleted
    { 
        public Guid Id { get; set; } 
        public string Name { get; set; } = string.Empty;
        public string CVR { get; set; } = string.Empty;
    }
}
