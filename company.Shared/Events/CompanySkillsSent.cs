using Shared.Backend.DTOs;

namespace company.Shared.Events
{
    public class CompanySkillsSent
    {
        public List<SkillDto> Skills { get; set; } = new();
    }
}
