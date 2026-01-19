using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace company.Shared.Models
{
    public class CompanyRequirementsOfStudent
    {
        public string Personality { get; set; } = string.Empty; // the personality traits desired in a student 
        public List<StudentSkills> Skills { get; set; } = new List<StudentSkills>(); // the skills required for the student to have 
        
        public string work_style { get; set; } = string.Empty; // the work style preferred by the company for the student I.E an independent worker or a team player. 


    }
}
