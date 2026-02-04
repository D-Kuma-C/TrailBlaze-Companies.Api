using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace company.Shared.Events
{
    public class WorkStyleUpdated
    {
        public Guid Id { get; set; }
        public required string WorkStyle { get; set; } = string.Empty;
    }
}
