using company.Shared.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace company.Shared.Events
{
    public class SkillsUpdated
    {
        public Guid Id { get; set; }
        public required List<StudentSkills> Skills { get; set; } // the updated skills for the student.
    }
}
