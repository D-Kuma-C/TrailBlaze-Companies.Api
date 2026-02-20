using company.Shared.Models;
using System;
using System.Collections.Generic;
using System.Text;
using static company.Shared.Models.Skill;


namespace company.Shared.Events
{
    public class StudentSkillsReceived
    {
        public Guid Guid { get; set; }
        public List<SkillDto> Skills { get; set; } = new();
    }
    public record SkillDto
    {
        public Guid SkillId { get; set; }
        public string SkillName { get; set; } = string.Empty;
        public SkillGroups SkillGroup { get; set; }
    }
}
