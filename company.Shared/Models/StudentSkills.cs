using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace company.Shared.Models
{
    public class StudentSkills
    { 
        public required string Skill { get; set; } // name of the skill 
        public byte Rating { get; set; }
    }
}
