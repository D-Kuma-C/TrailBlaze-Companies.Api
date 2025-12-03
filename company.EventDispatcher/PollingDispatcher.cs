namespace company.EventDispatcher;

public class PollingDispatcher : BackgroundService
{
    private readonly IServiceProvider serviceProvider;
    private readonly ILogger<PollingDispatcher> logger;

    public PollingDispatcher(IServiceProvider serviceProvider, ILogger<PollingDispatcher> logger)
    {
        this.serviceProvider = serviceProvider ?? throw new ArgumentNullException(nameof(serviceProvider));
        this.logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (true)
        {
            using var scope = serviceProvider.CreateScope();
            var dispatchService = scope.ServiceProvider.GetRequiredService<IDispatchService>();
            try
            {
                await dispatchService.GetAndPublishMessages();
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error occurred while dispatching messages.");
            }
            await Task.Delay(10000, stoppingToken);

        }
    }
}
