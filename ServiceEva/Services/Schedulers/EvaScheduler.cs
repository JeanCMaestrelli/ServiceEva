using CognyWorkerService.Services.Jobs;
using CognyWorkerServiceService;
using NCrontab;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Timers;

namespace CognyWorkerService.Services.Schedulers
{
    public class EvaScheduler
    {
        private static System.Timers.Timer _timer = new(1000);
        private static CrontabSchedule? _schedule;
        private static DateTime _nextRun;
        private static bool _TaskRunning = true;
        private static bool _TimerRunning = true;
        private static string? cronExpression;
        private readonly IServiceScope scoped;
        private readonly IConfiguration _config;

        public EvaScheduler(IServiceProvider ServiceProvider, IConfiguration config)
        {
            _config = config;
            cronExpression = config.GetSection("Schedulers").GetSection("EvaTrigger").Value;
            _schedule = CrontabSchedule.Parse(cronExpression);
            scoped = ServiceProvider.CreateScope();
        }

        public void Scheduler()
        {
            _timer.Elapsed += TimerElapsed;

            if (_TimerRunning)
            {
                _nextRun = _schedule.GetNextOccurrence(DateTime.Now);
                _TimerRunning = false;
                _timer.Start();
            }
        }

        private void TimerElapsed(object? sender, ElapsedEventArgs e)
        {
            if (DateTime.Compare(DateTime.Now, _nextRun) == 1)
            {
                if (_TaskRunning)
                {
                    _TaskRunning = false;

                    _nextRun = _schedule.GetNextOccurrence(DateTime.Now);

                    _timer.Stop();

                    Task.Run(() =>
                    {
                        ExecuteScheduledTask();
                    });

                    _timer.Start();
                }
            }
        }

        private void ExecuteScheduledTask()
        {
            var scopedService = scoped.ServiceProvider.GetRequiredService<EvaJob>();
            scopedService.Execute();
            _TaskRunning = true;
        }
    }
}
