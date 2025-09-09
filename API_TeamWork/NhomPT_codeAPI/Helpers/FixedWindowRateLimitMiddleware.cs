using Microsoft.Extensions.Caching.Memory;

namespace NhomPT_codeAPI.Helper
{
    public class FixedWindowRateLimitMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly IMemoryCache _cache;
        private readonly int _requestLimit;
        private readonly TimeSpan _timeWindow;

        public FixedWindowRateLimitMiddleware(RequestDelegate next, IMemoryCache cache, int requestLimit, TimeSpan timeWindow)
        {
            _next = next;
            _cache = cache;
            _requestLimit = requestLimit;
            _timeWindow = timeWindow;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var clientIp = context.Connection.RemoteIpAddress?.ToString();

            if (string.IsNullOrEmpty(clientIp))
            {
                await _next(context);
                return;
            }

            var cacheKey = $"RateLimit_{clientIp}";
            var requestCount = _cache.GetOrCreate(cacheKey, entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = _timeWindow;
                return 0;
            });

            if (requestCount >= _requestLimit)
            {
                context.Response.StatusCode = StatusCodes.Status429TooManyRequests;
                await context.Response.WriteAsync("Quá nhiều yêu cầu. Vui lòng thử lại sau.");
                return;
            }

            _cache.Set(cacheKey, ++requestCount);
            await _next(context);
        }
    }
}
