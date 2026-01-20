using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static company.Shared.Events.CompanyCreated;

namespace company.Shared.Events
{
    public class CompanyGeneralInformationUpdate
    { 
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string CVR { get; set; } = string.Empty;
        public CompanyStatus Status { get; set; }
        public string contact_name { get; set; } = string.Empty;
        public string contact_email { get; set; } = string.Empty;
        public string contact_phone { get; set; } = string.Empty;
        public string Street { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public ushort Zip { get; set; } // postnummer 
        public string IBAN { get; set; } = string.Empty; // International Bank Account Number has a length of 18 characters.
        public string BIC { get; set; } = string.Empty; // Business Identifier Code has a length of 8 or 11 characters.
        public string EAN { get; set; } = string.Empty; // European Article Number has a length of 13 characters. 
        public string PreliminaryNotes { get; set; } = string.Empty; // notes associated with the company registration
    }
}
