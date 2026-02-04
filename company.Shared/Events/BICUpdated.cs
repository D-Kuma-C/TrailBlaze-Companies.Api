using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace company.Shared.Events
{
    public class BICUpdated
    {
        public Guid Id { get; set; }
        public required string BIC { get; set; } = string.Empty;
    }
}
