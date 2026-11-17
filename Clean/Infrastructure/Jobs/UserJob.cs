using Application.Abstractions;
using Application.Abstractions.Services;
using Application.Attributes;
using Application.Common;

namespace Infrastructure.Jobs
{
    [JobSchedule("0 * * * *")]
    public class UserJob(Settings settings, ILogService logService) : IJob
    {
        public async Task RunAsync()
        {
        }
    }
}