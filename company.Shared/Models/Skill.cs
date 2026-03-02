using System;
using System.Collections.Generic;
using System.Text;

namespace company.Shared.Models
{
    public class Skill
    {
       public Guid SkillId { get; set; } 
       public string SkillName { get; set; }
        public  SkillGroups SkillGroup{ get; set; }
        public enum SkillGroups
        {
           Software,
           HR,
           Sales,
           Marketing,
        }
    }
}
