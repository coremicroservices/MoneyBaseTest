
namespace MoneyBaseTest.Services
{
    public class ChatWorker : BackgroundService
    {
        private readonly ChatCoordinatorService _coordinator;

        public ChatWorker(ChatCoordinatorService coordinator) => _coordinator = coordinator;

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                _coordinator.ProcessAssignments();  
                _coordinator.MonitorHealth();      
                await Task.Delay(1000, stoppingToken);
            }
        }
    }
}
