using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace company.Shared.Models
{
    public class CompanyPaymentInformation
    {
        public string IBAN { get; set; } = string.Empty; // International Bank Account Number has a length of 18 characters.
        public string BIC { get; set; } = string.Empty; // Business Identifier Code has a length of 8 or 11 characters.
        public string EAN { get; set; } = string.Empty; // European Article Number has a max length of 13 characters.
        
        public string VatCode { get; set; } = string.Empty; // vatcode example GB123456789 max length is 11 characters

       
    }
}
