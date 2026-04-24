using Shared.Backend.DTOs;

namespace company.Shared.Events
{
    public class StudentSkillsReceived
    {
        public List<SkillDto> Skills { get; set; } = new();
    }
}
