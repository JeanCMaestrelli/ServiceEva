using CognyWorkerService.Services.Schedulers;

namespace ServiceEva
{
    public class Worker : BackgroundService
    {
        private readonly ILogger<Worker> _logger;
        private readonly EvaScheduler _EvaScheduler;
        public Worker(ILogger<Worker> logger, EvaScheduler EvaScheduler)
        {
            _logger = logger;
            _EvaScheduler = EvaScheduler;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                if (_logger.IsEnabled(LogLevel.Information))
                {
                    _logger.LogInformation("Worker running at: {time}", DateTimeOffset.Now);
                }
                _EvaScheduler.Scheduler();
                await Task.Delay(1000, stoppingToken);
            }
        }
    }
}
