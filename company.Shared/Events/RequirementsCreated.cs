using company.Shared.Models;

namespace company.Shared.Events
{
    public class RequirementsCreated
    {
        public Guid Id { get; set; }
        public string Personality { get; set; } = string.Empty; // the personality traits desired in a student 
        public required List<StudentSkills> Skills { get; set; } // the skills required for the student to have 

        public string work_style { get; set; } = string.Empty; // the work style preferred by the company for the student I.E an independent worker or a team player. 

    }
}
