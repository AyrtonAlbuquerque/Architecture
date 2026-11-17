using Api.Abstractions;
using Api.Abstractions.Services;
using Api.Attributes;
using Api.Common;

namespace Api.Infrastructure.Jobs
{
    [JobSchedule("0 * * * *")]
    public class UserJob(Settings settings, ILogService logService) : IJob
    {
        public async Task RunAsync()
        {
        }
    }
}