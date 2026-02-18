using System;
using System.Collections.Generic;
using System.Text;

namespace company.Shared.Events
{
    public class SkillsUpdated
    {
        public Guid Guid { get; set; }
        public string skillName { get; set; }
        public skillGroup skill_group { get; set; }
        public enum skillGroup
        {
            Software,
            HR,
            Sales,
            Marketing,
        }
    }
}
