using System.Net;
using System.Security.Principal;
using Microsoft.AspNetCore.Authorization;

namespace TigrinyaLingo.Authorization;

public static class LocalContentEditing
{
    public const string Policy = "LocalContentEditing";

    public static bool IsOwnerInstallation(string? ownerSid)
    {
        if (!OperatingSystem.IsWindows() || string.IsNullOrWhiteSpace(ownerSid)) return false;
        using var identity = WindowsIdentity.GetCurrent();
        return string.Equals(identity.User?.Value, ownerSid, StringComparison.Ordinal);
    }

    public static void Configure(AuthorizationOptions options, bool development, bool ownerInstallation)
    {
        options.AddPolicy(Policy, policy => policy.RequireAuthenticatedUser().RequireAssertion(context =>
            development && ownerInstallation && context.Resource is HttpContext http
            && http.Connection.RemoteIpAddress is { } address && IPAddress.IsLoopback(address)
            && (string.Equals(http.Request.Host.Host, "localhost", StringComparison.OrdinalIgnoreCase)
                || IPAddress.TryParse(http.Request.Host.Host, out var host) && IPAddress.IsLoopback(host))
            && !http.Request.Headers.ContainsKey("Forwarded")
            && !http.Request.Headers.Keys.Any(key => key.StartsWith("X-Forwarded-", StringComparison.OrdinalIgnoreCase))));
    }
}
