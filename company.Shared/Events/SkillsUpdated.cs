using Shared.Backend.DTOs;

namespace company.Shared.Events
{
    public class SkillsUpdated
    {
        public Guid Guid { get; set; }
        public List<SkillDto> Skills { get; set; } = new();
    }
}
