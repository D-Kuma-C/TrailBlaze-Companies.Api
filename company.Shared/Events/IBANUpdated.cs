using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace company.Shared.Events
{
    public class IBANUpdated
    {
        Guid Id { get; set; }
        public required string IBAN { get; set; } = string.Empty;
    }
}
