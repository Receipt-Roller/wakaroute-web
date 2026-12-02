using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using wakaroute_web.Services.AppVersions;

namespace wakaroute_web.Controllers;

/// <summary>
/// Tells the iOS and Android apps which of their versions may still be used
/// (t-1fa7241). The iOS app has called this since 1.0 and lets the student in
/// whenever the answer is missing or unreadable.
/// </summary>
/// <remarks>
/// The rule here is the same as in the app: stop a version only when told to in a
/// form that cannot be misread. Nothing configured is a 404, which the app treats as
/// "carry on". A version that is not plain numbers (a typo such as "1.3,0") is left
/// out with a warning rather than served, because a wrong minimum locks out every
/// student at once.
/// </remarks>
[ApiController]
[Route("api/app-version")]
public sealed partial class AppVersionApiController(
    IOptionsMonitor<AppVersionOptions> options,
    ILogger<AppVersionApiController> logger) : ControllerBase
{
    private static readonly string[] KnownPlatforms = ["ios", "android"];

    [HttpGet]
    public IActionResult Get(string? platform)
    {
        var key = platform?.Trim().ToLowerInvariant();
        if (key is null || !KnownPlatforms.Contains(key))
            return BadRequest(new ValidationProblemDetails(new Dictionary<string, string[]>
            {
                [nameof(platform)] = ["platform must be ios or android."]
            }));

        if (!options.CurrentValue.Platforms.TryGetValue(key, out var requirement))
            return NotFound();

        var minimum = Checked(key, nameof(requirement.MinimumVersion), requirement.MinimumVersion);
        var latest = Checked(key, nameof(requirement.LatestVersion), requirement.LatestVersion);
        var storeUrl = Uri.TryCreate(requirement.StoreUrl, UriKind.Absolute, out var store) &&
                       store.Scheme == Uri.UriSchemeHttps
            ? requirement.StoreUrl
            : null;

        if (minimum is null && latest is null)
            return NotFound();

        // Short enough that a raised minimum reaches students within minutes,
        // long enough that every app launch is not a request to the site.
        Response.Headers.CacheControl = "public,max-age=300";
        return Ok(new
        {
            MinimumVersion = minimum,
            LatestVersion = latest,
            Message = string.IsNullOrWhiteSpace(requirement.Message) ? null : requirement.Message.Trim(),
            StoreUrl = storeUrl
        });
    }

    private string? Checked(string platform, string name, string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return null;

        var trimmed = value.Trim();
        if (VersionPattern().IsMatch(trimmed))
            return trimmed;

        logger.LogWarning(
            "AppVersions:{Platform}:{Setting} is not a version number ({Value}); it is not served.",
            platform, name, trimmed);
        return null;
    }

    [GeneratedRegex(@"^\d+(\.\d+){0,2}$")]
    private static partial Regex VersionPattern();
}
