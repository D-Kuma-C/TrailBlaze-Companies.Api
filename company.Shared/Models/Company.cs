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
    public string IBAN { get; set; } = string.Empty; // International Bank Account Number has a length of 18 characters and contains a country code DK is denmarks and country is always first GB33BUKB20201555555555.
    public string BIC { get; set; } = string.Empty; // Business Identifier Code has a length of 8 or 11 characters.  DABAFIHX for Danske Bank, Helsinki (DABA=Bank, FI=Finland, HX=Helsinki);
    public string EAN { get; set; } = string.Empty; // European Article Number has a max length of 13 characters. example(5798 000 36 33 66)   
    public string VatCode { get; set; } = string.Empty; // vatcode example GB123456789 max length is 11 characters
    public string PreliminaryNotes { get; set; } = string.Empty; // notes associated with the company registration  
    public List<StudentSkills> ParsedSkills { get; set; } = []; // the skills required for the student to have
    public List<CompanyRequirementsOfStudent> RequirementsOfStudent { get; set; } = [];

    public string AccountNumber { get; set; } = string.Empty; // bank account number has a length of 10 characters.
    public string RegNumber { get; set; } = string.Empty; // bank registration number has a length of 4 characters.


    public string Personality { get; set; } = string.Empty; // the personality traits desired in a student
    public string work_style { get; set; } = string.Empty; // the work style preferred by the company for the student I.E an independent worker or a team player.
    public string Created { get; set; } = string.Empty; // Only for CompanyCreated
    public string DateModified { get; set; } = string.Empty; // For every update and CompanyCreated 




    public List<CompanyStudent> Students { get; set; } = [];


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
        PreliminaryNotes = companyCreated.PreliminaryNotes;
        Created = DateTime.Now.ToString("G");
        DateModified = DateTime.Now.ToString("G");
    }

    public void Apply(StudentCompanyConnected studentCompanyConnected)
    {
        if (Students.Any(s => s.StudentId == studentCompanyConnected.StudentId))
        {
            var existingStudent = Students.First(s => s.StudentId == studentCompanyConnected.StudentId);
            existingStudent.Status = studentCompanyConnected.Status;
        }
        else

            Students.Add(new CompanyStudent
        { 
            StudentId = studentCompanyConnected.StudentId,
            Status = studentCompanyConnected.Status 
        });
    }
    

    public void Apply(RequirementsUpdated requirementsUpdated)
    {
        Personality = requirementsUpdated.Personality;
        ParsedSkills = requirementsUpdated.Skills;
        work_style = requirementsUpdated.work_style;
        DateModified = DateTime.Now.ToString("G");
    }

    public void Apply(SkillsUpdated skillsUpdated)
    {
        ParsedSkills = skillsUpdated.Skills;
        DateModified = DateTime.Now.ToString("G");
    }

    public void Apply(CompanyGeneralInformationUpdate companyGeneralInformationUpdate)
    {
        Name = companyGeneralInformationUpdate.Name;
        CVR = companyGeneralInformationUpdate.CVR;
        Status = companyGeneralInformationUpdate.Status;
        contact_name = companyGeneralInformationUpdate.contact_name;
        contact_email = companyGeneralInformationUpdate.contact_email;
        contact_phone = companyGeneralInformationUpdate.contact_phone;
        Street = companyGeneralInformationUpdate.Street;
        City = companyGeneralInformationUpdate.City;
        Zip = companyGeneralInformationUpdate.Zip;

        PreliminaryNotes = companyGeneralInformationUpdate.PreliminaryNotes;
        DateModified = DateTime.Now.ToString("G");
    }

    public void Apply(CompanyPaymentInformationProcessed companyPaymentInformationProcessed)
    {
        IBAN = companyPaymentInformationProcessed.IBAN;
        BIC = companyPaymentInformationProcessed.BIC;
        EAN = companyPaymentInformationProcessed.EAN;
        RegNumber = companyPaymentInformationProcessed.RegNumber;
        AccountNumber = companyPaymentInformationProcessed.AccountNumber;
        VatCode = companyPaymentInformationProcessed.VatCode;

    }

    public void Apply(CompanyPaymentinformationUpdated companyPaymentInformationUpdated)
    {
        IBAN = companyPaymentInformationUpdated.IBAN;
        BIC = companyPaymentInformationUpdated.BIC;
        EAN = companyPaymentInformationUpdated.EAN;
        RegNumber = companyPaymentInformationUpdated.RegNumber;
        AccountNumber = companyPaymentInformationUpdated.AccountNumber;
        VatCode = companyPaymentInformationUpdated.VatCode;
        DateModified = DateTime.Now.ToString("G");
    } 
    public void Apply(CompanyDeleted companyDeleted)
    {
        DateModified = DateTime.Now.ToString("G");
    }
}

public class CompanyStudent
{
    public Guid StudentId { get; set; }
    public StudentCompanyConnected.EStatus Status { get; set; }
}
