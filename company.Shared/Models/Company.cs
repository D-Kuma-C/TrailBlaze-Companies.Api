using company.Shared.Events;

namespace company.Shared.Models;

public class Company
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string CVR { get; set; } = string.Empty;
    public CompanyCreated.CompanyStatus Status { get; set; }
    public string contact_name { get; set; } = string.Empty;
    public string contact_email { get; set; } = string.Empty;
    public string contact_phone { get; set; } = string.Empty;
    public string Street { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public ushort Zip { get; set; } // postnummer 

    public string workenviroment { get; set; } = string.Empty; // the work environment of the company.
    public string IBAN { get; set; } = string.Empty; // International Bank Account Number has a length of 18 characters.
    public string BIC { get; set; } = string.Empty; // Business Identifier Code has a length of 8 or 11 characters.
    public int EAN { get; set; } // European Article Number has a max length of 13 characters. 
    public string PreliminaryNotes { get; set; } = string.Empty; // notes associated with the company registration  
    public List<StudentSkills> ParsedSkills { get; set; } = []; // the skills required for the student to have
    public List<CompanyRequirementsOfStudent> RequirementsOfStudent { get; set; } = []; 
    public string Personality { get; set; } = string.Empty; // the personality traits desired in a student
    public string work_style { get; set; } = string.Empty; // the work style preferred by the company for the student I.E an independent worker or a team player.
    public string Created { get; set; } = string.Empty; // Only for CompanyCreated
    public string DateModified { get; set; } = string.Empty; // For every update and CompanyCreated 

    



    public void Apply(CompanyCreated companyCreated)
    {
        Id = companyCreated.Id;
        Name = companyCreated.Name;
        CVR = companyCreated.CVR;
        Status = companyCreated.Status;
        contact_name = companyCreated.contact_name;
        contact_email = companyCreated.contact_email;
        contact_phone = companyCreated.contact_phone;
        Street = companyCreated.Street;
        City = companyCreated.City;
        Zip = companyCreated.Zip; 
        IBAN = companyCreated.IBAN; // slet IBAN,BIC,EAN de tilføjes ikke under tilføjelse af firmaet. De tilføjes først når firmaet er i en anden status.
        BIC = companyCreated.BIC;
        EAN = companyCreated.EAN; 
        PreliminaryNotes = companyCreated.PreliminaryNotes;
        Created = DateTime.Now.ToString("G");
        DateModified = DateTime.Now.ToString("G");
    } 
    public void Apply(RequirementsCreated requirementsCreated)
    {


        Personality = requirementsCreated.Personality;
        ParsedSkills = requirementsCreated.Skills;
        work_style = requirementsCreated.work_style;
        
        
    } 
    public void Apply(RequirementsUpdated requirementsUpdated)
    {
        Personality = requirementsUpdated.RequirementsOfStudent.Personality;
        ParsedSkills = requirementsUpdated.RequirementsOfStudent.Skills;
        work_style = requirementsUpdated.RequirementsOfStudent.work_style;
        DateModified = DateTime.Now.ToString("G");
    } 
    public void Apply(SkillsUpdated skillsUpdated)
    {
        ParsedSkills = skillsUpdated.Skills;
        DateModified = DateTime.Now.ToString("G");
    }
}
