using company.Shared.Events;
using company.Shared.Models;
using Google.Protobuf.WellKnownTypes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using static company.Shared.Models.Skill;

namespace company.API.DTO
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
          List<SkillsUpdatedRequest> Skills,
         string Personality,
         string work_style
            );
        public record SkillsUpdatedRequest(
          string SkillName,
        SkillGroups SkillGroup);
        //public record SkillDto
        //{
        //    public Guid SkillId { get; set; }
        //    public string SkillName { get; set; } = string.Empty;
        //    public  skillGroup skillGroup { get; set; }
        //}

    } 
}