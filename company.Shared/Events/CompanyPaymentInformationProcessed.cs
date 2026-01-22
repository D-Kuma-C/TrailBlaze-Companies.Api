using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace company.Shared.Events
{
    public class CompanyPaymentInformationProcessed
    {
        public Guid Id { get; set; }
        public string IBAN { get; set; } = string.Empty; 
        public string BIC { get; set; } = string.Empty; 
        public string EAN { get; set; } = string.Empty;
        public string AccountNumber { get; set; } = string.Empty;
        public string RegNumber { get; set; } = string.Empty;
        public string VatCode { get; set; } = string.Empty; 
    }
}
