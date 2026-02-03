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
        Created = DateTime.Now.ToString("G");
        DateModified = DateTime.Now.ToString("G");
    }

    public void Apply(StudentCompanyConnected studentCompanyConnected)
    {
        Students.Add(new CompanyStudent
        {
            StudentId = studentCompanyConnected.StudentId,
            Status = studentCompanyConnected.Status
        });
    }
}

public class CompanyStudent
{
    public Guid StudentId { get; set; }
    public StudentCompanyConnected.EStatus Status { get; set; }
}
