using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using company.Shared.Events;
using company.Shared.Models;

namespace Company.API.DTO
{
    public class CompanyDTOs
    {
         public record CompanyCreatedRequest(string name, string CVR, CompanyCreated.CompanyStatus Status, string contact_name, string contract_email, string contract_phone, string street, string city, ushort zip, string Preliminarynotes);
        public record CompanyGeneralInformationUpdateRequest(
            string Name,
            string CVR,
            CompanyCreated.CompanyStatus Status,
            string contact_name,
            string contact_email,
            string contact_phone,
            string Street,
            string City,
            ushort Zip,
            string PreliminaryNotes);
        public record DeleteCompanyRequest(
         string Name,
         string CVR
            );
        public record UpdateCompanyPaymentinformationRequest(
         string IBAN,
         string BIC,
         string EAN,
         string AccountNumber,
         string RegNumber,
         string VatCode
            ); 
        public record UpdateRequirementsRequest(
          List<StudentSkills> Skills,
         string Personality,
         string work_style
            ); 
        public record SkillsUpdatedRequest(
          List<StudentSkills> Skills
            ); 
        public record personalityUpdateRequest(
            string Personality
            ); 
        public record WorkStyleUpdateRequest(
            string WorkStyle
            ); 
        public record UpdateIBANRequest(
         string IBAN
            ); 
        public record UpdateBICRequest(
         string BIC
            ); 
        public record UpdateEANRequest(
          string EAN  ); 
        public record UpdateAccountNumberRequest(
           string accountNumber );
        public record UpdateRegNumberRequest(
            string regNumber);
    }
}