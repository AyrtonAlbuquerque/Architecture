using System.Reflection;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;
using Application.Abstractions.Services;
using Application.Attributes;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Services
{
    public class LogService(ILogger<LogService> logger) : ILogService
    {
        private const string Mask = "********";

        public void LogWarning(HttpRequest request, Exception e = null)
        {
            Log(request, e, 2);
        }

        public async Task LogWarningAsync(HttpRequest request, Exception e = null)
        {
            await LogAsync(request, e, 2);
        }

        public void LogError(HttpRequest request, Exception e = null)
        {
            Log(request, e, 1);
        }

        public async Task LogErrorAsync(HttpRequest request, Exception e = null)
        {
            await LogAsync(request, e, 1);
        }

        public void LogCritical(HttpRequest request, Exception e = null)
        {
            Log(request, e, 0);
        }

        public async Task LogCriticalAsync(HttpRequest request, Exception e = null)
        {
            await LogAsync(request, e, 0);
        }

        public void Log(string message, int type = 0)
        {
            try
            {
                if (type == 0)
                    logger.LogCritical(message);
                else if (type == 1)
                    logger.LogError(message);
                else
                    logger.LogWarning(message);
            }
            catch (Exception ex)
            {
                logger.LogCritical("Erro ao gravar log de erros: {Message}", (ex.InnerException ?? ex).Message);
            }
        }

        public async Task LogAsync(string message, int type = 0)
        {
            try
            {
                if (type == 0)
                    logger.LogCritical(message);
                else if (type == 1)
                    logger.LogError(message);
                else
                    logger.LogWarning(message);
            }
            catch (Exception ex)
            {
                logger.LogCritical("Erro ao gravar log de erros: {Message}", (ex.InnerException ?? ex).Message);
            }
        }

        public void Log(string message, Exception e, int type = 0)
        {
            try
            {
                var sb = new StringBuilder();

                sb.AppendLine("----------------------------------- Message -----------------------------------");
                sb.AppendLine($"Message: {message}");
                sb.AppendLine("---------------------------------- Exception ----------------------------------");
                sb.AppendLine($"Exception: {e?.Message}");
                sb.AppendLine($"Inner Exception: {e?.InnerException?.Message}");
                sb.AppendLine($"Stack Trace: {e?.StackTrace}");
                sb.AppendLine($"Target Site: {e?.TargetSite}");
                sb.AppendLine($"Source: {e?.Source}");

                if (type == 0)
                    logger.LogCritical(sb.ToString());
                else if (type == 1)
                    logger.LogError(sb.ToString());
                else
                    logger.LogWarning(sb.ToString());
            }
            catch (Exception ex)
            {
                logger.LogCritical("Erro ao gravar log de erros: {Message}", (ex.InnerException ?? ex).Message);
            }
        }

        public async Task LogAsync(string message, Exception e, int type = 0)
        {
            try
            {
                var sb = new StringBuilder();

                sb.AppendLine("----------------------------------- Message -----------------------------------");
                sb.AppendLine($"Message: {message}");
                sb.AppendLine("---------------------------------- Exception ----------------------------------");
                sb.AppendLine($"Exception: {e?.Message}");
                sb.AppendLine($"Inner Exception: {e?.InnerException?.Message}");
                sb.AppendLine($"Stack Trace: {e?.StackTrace}");
                sb.AppendLine($"Target Site: {e?.TargetSite}");
                sb.AppendLine($"Source: {e?.Source}");

                if (type == 0)
                    logger.LogCritical(sb.ToString());
                else if (type == 1)
                    logger.LogError(sb.ToString());
                else
                    logger.LogWarning(sb.ToString());
            }
            catch (Exception ex)
            {
                logger.LogCritical("Erro ao gravar log de erros: {Message}", (ex.InnerException ?? ex).Message);
            }
        }

        public void Log(HttpRequest request, Exception e = null, int type = 0)
        {
            try
            {
                request.Body.Position = 0;

                var sb = new StringBuilder();
                var headers = new StringBuilder();
                var body = request.Method != HttpMethods.Get ? MaskBody(request, new StreamReader(request.Body, Encoding.UTF8).ReadToEnd()) : string.Empty;

                request?.Headers.ToList().ForEach(x => headers.Append($"{x.Key}: {x.Value} "));

                sb.AppendLine("----------------------------------- Message -----------------------------------");
                sb.AppendLine($"Message: {e?.Message}");
                sb.AppendLine("----------------------------------- Request -----------------------------------");
                sb.AppendLine($"Request: {request?.Method} {request?.Path}");
                sb.AppendLine($"Headers: {headers}");
                sb.AppendLine($"Body: {JsonSerializer.Serialize(body)}");
                sb.AppendLine($"Query: {request?.QueryString}");
                sb.AppendLine("---------------------------------- Exception ----------------------------------");
                sb.AppendLine($"Exception: {e?.Message}");
                sb.AppendLine($"Inner Exception: {e?.InnerException?.Message}");
                sb.AppendLine($"Stack Trace: {e?.StackTrace}");
                sb.AppendLine($"Target Site: {e?.TargetSite}");
                sb.AppendLine($"Source: {e?.Source}");

                if (type == 0)
                    logger.LogCritical(sb.ToString());
                else if (type == 1)
                    logger.LogError(sb.ToString());
                else
                    logger.LogWarning(sb.ToString());
            }
            catch (Exception ex)
            {
                logger.LogCritical("Erro ao gravar log de erros: {Message}", (ex.InnerException ?? ex).Message);
            }
        }

        public async Task LogAsync(HttpRequest request, Exception e = null, int type = 0)
        {
            try
            {
                request.Body.Position = 0;

                var sb = new StringBuilder();
                var headers = new StringBuilder();
                var body = request.Method != HttpMethods.Get ? MaskBody(request, await new StreamReader(request.Body, Encoding.UTF8).ReadToEndAsync()) : string.Empty;

                request?.Headers.ToList().ForEach(x => headers.Append($"{x.Key}: {x.Value} "));

                sb.AppendLine("----------------------------------- Message -----------------------------------");
                sb.AppendLine($"Message: {e?.Message}");
                sb.AppendLine("----------------------------------- Request -----------------------------------");
                sb.AppendLine($"Request: {request?.Method} {request?.Path}");
                sb.AppendLine($"Headers: {headers}");
                sb.AppendLine($"Body: {JsonSerializer.Serialize(body)}");
                sb.AppendLine($"Query: {request?.QueryString}");
                sb.AppendLine("---------------------------------- Exception ----------------------------------");
                sb.AppendLine($"Exception: {e?.Message}");
                sb.AppendLine($"Inner Exception: {e?.InnerException?.Message}");
                sb.AppendLine($"Stack Trace: {e?.StackTrace}");
                sb.AppendLine($"Target Site: {e?.TargetSite}");
                sb.AppendLine($"Source: {e?.Source}");

                if (type == 0)
                    logger.LogCritical(sb.ToString());
                else if (type == 1)
                    logger.LogError(sb.ToString());
                else
                    logger.LogWarning(sb.ToString());
            }
            catch (Exception ex)
            {
                logger.LogCritical("Erro ao gravar log de erros: {Message}", (ex.InnerException ?? ex).Message);
            }
        }

        private static object MaskBody(HttpRequest request, string raw)
        {
            var node = JsonNode.Parse(raw);
            var names = GetSensitiveNames(request);

            if (names.Count > 0)
                MaskNode(node, names);

            return node;
        }

        private static HashSet<string> GetSensitiveNames(HttpRequest request)
        {
            var visited = new HashSet<Type>();
            var names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var endpoint = request.HttpContext.Features.Get<IExceptionHandlerFeature>()?.Endpoint ?? request.HttpContext.GetEndpoint();
            var method = endpoint?.Metadata.GetMetadata<MethodInfo>();

            if (method is null)
                return names;

            foreach (var parameter in method.GetParameters())
                CollectSensitiveNames(parameter.ParameterType, names, visited);

            return names;
        }

        private static void CollectSensitiveNames(Type type, HashSet<string> names, HashSet<Type> visited)
        {
            type = Nullable.GetUnderlyingType(type) ?? type;

            if (type.IsGenericType && type.GetGenericArguments().Length == 1 && typeof(System.Collections.IEnumerable).IsAssignableFrom(type))
                type = type.GetGenericArguments()[0];
            else if (type.IsArray)
                type = type.GetElementType();

            if (type.IsPrimitive || type.IsEnum || type.Namespace?.StartsWith("System") == true || !visited.Add(type))
                return;

            foreach (var property in type.GetProperties(BindingFlags.Public | BindingFlags.Instance))
            {
                if (property.IsDefined(typeof(SensitiveInformationAttribute), true))
                    names.Add(property.GetCustomAttribute<JsonPropertyNameAttribute>()?.Name ?? property.Name);

                CollectSensitiveNames(property.PropertyType, names, visited);
            }
        }

        private static void MaskNode(JsonNode node, HashSet<string> names)
        {
            if (node is JsonObject obj)
            {
                foreach (var key in obj.Select(x => x.Key).ToList())
                {
                    if (names.Contains(key))
                        obj[key] = Mask;
                    else
                        MaskNode(obj[key], names);
                }
            }
            else if (node is JsonArray array)
            {
                foreach (var item in array)
                    MaskNode(item, names);
            }
        }
    }
}