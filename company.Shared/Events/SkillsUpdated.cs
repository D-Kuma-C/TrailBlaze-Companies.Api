using company.Shared.Models;

namespace company.Shared.Events
{
    public class SkillsUpdated
    {
        public Guid Id { get; set; }
        public required List<StudentSkills> Skills { get; set; } // the updated skills for the student.
    }
}
