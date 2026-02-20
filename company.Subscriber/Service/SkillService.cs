using company.Infrastructure;
using company.Shared.Events;
using company.Shared.Models;
using Marten;

namespace company.Subscriber.Service
{
    public class SkillService
    {
        private readonly CompanyDbContext _dbContext;
        private readonly ILogger<SkillService> _logger;

        public SkillService(CompanyDbContext dbContext, ILogger<SkillService> logger)
        {
            _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public async Task SendCompanySkillsAsync(List<SkillDto> skills)
        {
            var incomingNames = skills.Select(ms => ms.SkillName.ToList());
            var existingSkills = await _dbContext.Skills
                .Where(s => incomingNames.Contains(s.SkillName.ToList())).ToListAsync();
                


            var existingSkillNames = new HashSet<string>(
                existingSkills.Select(x => x.SkillName),
                StringComparer.OrdinalIgnoreCase);

            var newSkills = new List<Skill>();

            foreach (var companySkill in skills)
            {
                if (!existingSkillNames.Contains(companySkill.SkillName))
                {
                    var newSkill = new Skill
                    {
                        SkillId = companySkill.SkillId,
                        SkillName = companySkill.SkillName,
                        SkillGroup = companySkill.SkillGroup
                    };

                    _dbContext.Skills.Add(newSkill);
                    newSkills.Add(newSkill);

                    _logger.LogInformation("Adding new skill: {SkillName} ({SkillGroup})", companySkill.SkillName, companySkill.SkillGroup);
                }
            }

            if (newSkills.Count > 0)
            {
                _dbContext.OutboxMessages.Add(new OutboxMessage(new StudentSkillsReceived
                {
                    Skills = newSkills.Select(s => new SkillDto
                    {
                        SkillId = s.SkillId,
                        SkillName = s.SkillName,
                        SkillGroup = s.SkillGroup
                    }).ToList()
                }));
            }

            await _dbContext.SaveChangesAsync();
        }

        public async Task AddReceivedStudentSkillsAsync(List<SkillDto> skills)
        {
            var incomingNames = skills.Select(ms => ms.SkillName.ToLower()).ToList();
            var existingSkills = await _dbContext.Skills
                .Where(s => incomingNames.Contains(s.SkillName.ToLower()))
                .ToListAsync();

            var existingSkillNames = new HashSet<string>(
                existingSkills.Select(x => x.SkillName),
                StringComparer.OrdinalIgnoreCase);

            var newSkills = new List<Skill>();

            foreach (var skillDto in skills)
            {
                if (!existingSkillNames.Contains(skillDto.SkillName))
                {
                    var newSkill = new Skill
                    {
                        SkillId = skillDto.SkillId,
                        SkillName = skillDto.SkillName,
                        SkillGroup = skillDto.SkillGroup
                    };

                    _dbContext.Skills.Add(newSkill);
                    newSkills.Add(newSkill);

                    _logger.LogInformation("Adding new skill: {SkillName} ({SkillGroup})", skillDto.SkillName, skillDto.SkillGroup);
                }
            }

            await _dbContext.SaveChangesAsync();
        }
    }
}
