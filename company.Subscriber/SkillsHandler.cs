using company.Shared.Events;
using company.Subscriber.Service;
using Dafda.Consuming; 


namespace company.Subscriber
{
    public class SkillsHandler: IMessageHandler<StudentSkillsReceived>
    {
        private readonly SkillService _skillService;
        private readonly ILogger<SkillsHandler> _logger;

        public SkillsHandler(SkillService skillService, ILogger<SkillsHandler> logger)
        {
            _skillService = skillService ?? throw new ArgumentNullException(nameof(skillService));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public async Task Handle(StudentSkillsReceived message, MessageHandlerContext context)
        {
            _logger.LogInformation($"Handling SkillsAdded event with {message.Skills.Count} skills");
            await _skillService.AddReceivedStudentSkillsAsync(message.Skills);
        }

        public Task Handle(StudentSkillsReceived message, MessageHandlerContext context, CancellationToken cancellationToken)
        {

            return Handle(message, context);
        }
    }
}
