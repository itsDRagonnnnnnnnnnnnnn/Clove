using System.Diagnostics;
using Microsoft.AspNetCore.Http.Extensions;
using Clove.Website.Lib;

namespace Clove.Website.Middleware;

public class CloveLoggingMiddleware
{
    private RequestDelegate _next;
    public CloveLoggingMiddleware(RequestDelegate next)
    {
        _next = next;
    }
    
    public async Task InvokeAsync(HttpContext ctx)
    {
        var watch = new Stopwatch();
        watch.Start();
        await _next(ctx);
        watch.Stop();

        var str = $"[{ctx.Request.Method.ToUpper()}] {ctx.Request.GetEncodedUrl()} - {watch.ElapsedMilliseconds}ms";
        Console.WriteLine(str);
    }
}

public static class CloveLoggingMiddlewareExtensions
{
    public static IApplicationBuilder UseCloveLoggingMiddleware(this IApplicationBuilder builder)
    {
        return builder.UseMiddleware<CloveLoggingMiddleware>();
    }
}