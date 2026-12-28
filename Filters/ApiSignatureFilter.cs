using DotnetMvcFirst.Security;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Options;

namespace DotnetMvcFirst.Filters;

public class ApiSignatureFilter(IOptions<ApiClientOptions> options) : IAsyncAuthorizationFilter
{
    public const string AppKeyHeader = "X-App-Key";
    public const string TimestampHeader = "X-Timestamp";
    public const string SignatureHeader = "X-Signature";

    public Task OnAuthorizationAsync(AuthorizationFilterContext context)
    {
        var settings = options.Value;
        var request = context.HttpContext.Request;

        if (string.IsNullOrWhiteSpace(settings.AppKey) || string.IsNullOrWhiteSpace(settings.SecretKey))
        {
            context.Result = new UnauthorizedResult();
            return Task.CompletedTask;
        }

        if (!request.Headers.TryGetValue(AppKeyHeader, out var appKey) ||
            !request.Headers.TryGetValue(TimestampHeader, out var timestamp) ||
            !request.Headers.TryGetValue(SignatureHeader, out var signature))
        {
            context.Result = new UnauthorizedResult();
            return Task.CompletedTask;
        }

        if (!ApiSignature.Matches(settings.AppKey, appKey.ToString()))
        {
            context.Result = new UnauthorizedResult();
            return Task.CompletedTask;
        }

        if (!long.TryParse(timestamp.ToString(), out var unixSeconds))
        {
            context.Result = new UnauthorizedResult();
            return Task.CompletedTask;
        }

        var requestTime = DateTimeOffset.FromUnixTimeSeconds(unixSeconds);
        var age = DateTimeOffset.UtcNow - requestTime;
        if (age.Duration() > TimeSpan.FromSeconds(settings.TimestampToleranceSeconds))
        {
            context.Result = new UnauthorizedResult();
            return Task.CompletedTask;
        }

        var pathAndQuery = $"{request.Path}{request.QueryString}";
        var payload = ApiSignature.CreatePayload(request.Method, pathAndQuery, timestamp.ToString());
        var expected = ApiSignature.Compute(settings.SecretKey, payload);

        if (!ApiSignature.Matches(expected, signature.ToString().Trim().ToLowerInvariant()))
        {
            context.Result = new UnauthorizedResult();
            return Task.CompletedTask;
        }

        return Task.CompletedTask;
    }
}
