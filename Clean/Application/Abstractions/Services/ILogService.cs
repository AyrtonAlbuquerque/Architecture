using Microsoft.AspNetCore.Http;

namespace Application.Abstractions.Services
{
    public interface ILogService
    {
        void LogWarning(HttpRequest request, Exception e = null);
        Task LogWarningAsync(HttpRequest request, Exception e = null);
        void LogError(HttpRequest request, Exception e = null);
        Task LogErrorAsync(HttpRequest request, Exception e = null);
        void LogCritical(HttpRequest request, Exception e = null);
        Task LogCriticalAsync(HttpRequest request, Exception e = null);
        void Log(string message, int type = 0);
        Task LogAsync(string message, int type = 0);
        void Log(string message, Exception e, int type = 0);
        Task LogAsync(string message, Exception e, int type = 0);
        void Log(HttpRequest request, Exception e = null, int type = 0);
        Task LogAsync(HttpRequest request, Exception e = null, int type = 0);
    }
}