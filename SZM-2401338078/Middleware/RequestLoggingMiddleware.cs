using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System.Diagnostics;
using System.Threading.Tasks;

namespace RoleBasedAuthSystem.Middleware;

public class RequestLoggingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<RequestLoggingMiddleware> _logger;

    public RequestLoggingMiddleware(RequestDelegate next, ILogger<RequestLoggingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        // 记录请求开始时间
        var stopwatch = Stopwatch.StartNew();
        
        // 记录请求信息
        _logger.LogInformation(
            "Incoming request: {Method} {Path} from {IpAddress}",
            context.Request.Method,
            context.Request.Path,
            context.Connection.RemoteIpAddress?.ToString());

        // 调用下一个中间件
        await _next(context);

        // 记录响应信息
        stopwatch.Stop();
        _logger.LogInformation(
            "Outgoing response: {StatusCode} for {Method} {Path} took {ElapsedMilliseconds}ms",
            context.Response.StatusCode,
            context.Request.Method,
            context.Request.Path,
            stopwatch.ElapsedMilliseconds);
    }
}
