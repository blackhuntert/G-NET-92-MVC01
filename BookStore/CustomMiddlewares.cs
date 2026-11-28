using System;
using System.Diagnostics;

namespace BookStore.CustomMiddlewares
{
    public class RequestTimingMiddleware
    {
        private readonly RequestDelegate _next;

        public RequestTimingMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext context)
        {
            var stopwatch = Stopwatch.StartNew();

            context.Response.OnStarting(() =>
            {
                context.Response.Headers["X-Response-Time-ms"] =
                    stopwatch.ElapsedMilliseconds.ToString();
                return Task.CompletedTask;
            });

            await _next(context);

            stopwatch.Stop();
            Console.WriteLine(
                $"[Timing] {context.Request.Method} {context.Request.Path} " +
                $"took {stopwatch.ElapsedMilliseconds} ms");
        }
    }

    public static class RequestTimingMiddlewareExtensions
    {
        public static IApplicationBuilder UseRequestTiming(this IApplicationBuilder app)
        {
            return app.UseMiddleware<RequestTimingMiddleware>();
        }
    }
}
