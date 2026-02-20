using System;
using System.Collections.Generic;
using System.Text;

namespace company.Shared.Events
{
    public class CompanySkillsSent
    {
       public List <SkillDto> Skills { get; set; } = new();
    }
}
