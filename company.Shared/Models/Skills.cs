using System;
using System.Collections.Generic;
using System.Text;

namespace company.Shared.Models
{
    public class Skills
    {
       public Guid skill_id { get; set; }
       public string skillName { get; set; }
        public  skillGroup skill_group{ get; set; }
        public enum skillGroup
        {
            Programming,
            DataAnalysis,
            Design,
            Marketing,
            Communication,
            Leadership,
            ProblemSolving,
            TimeManagement,
            Teamwork,
            Adaptability
        }
    }
}
