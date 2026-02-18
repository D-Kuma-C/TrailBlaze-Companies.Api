using company.Shared.Models;

namespace company.Shared.Events
{
    public class RequirementsUpdated
    {
        public Guid Id { get; set; }
        public string Personality { get; set; } = string.Empty; // the personality traits desired in a student 
        public List<Skills> Skills { get; set; } // the skills required for the student to have 

        public string work_style { get; set; } = string.Empty;
    }
}
