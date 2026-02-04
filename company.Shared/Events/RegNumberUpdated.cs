using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace company.Shared.Events
{
    public class RegNumberUpdated
    {
        public Guid Id { get; set; }
        public required string RegNumber { get; set; }
    }
}
