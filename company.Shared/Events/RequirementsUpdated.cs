using company.Shared.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace company.Shared.Events
{
    public class RequirementsUpdated
    {
        public Guid Id { get; set; }
        public string Personality { get; set; } = string.Empty; // the personality traits desired in a student 
        public List<StudentSkills> Skills { get; set; } = new List<StudentSkills>(); // the skills required for the student to have 

        public string work_style { get; set; } = string.Empty;
    }
}
