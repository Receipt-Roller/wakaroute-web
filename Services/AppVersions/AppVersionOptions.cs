namespace wakaroute_web.Services.AppVersions;

/// <summary>
/// What the apps are told about their own version, per platform. Set in App Service
/// settings (for example <c>AppVersions__ios__MinimumVersion</c>), so a version can be
/// stopped without a deploy.
/// </summary>
/// <remarks>
/// Raise <see cref="AppVersionRequirement.MinimumVersion"/> only when an old build would
/// really break: every student below it is locked out until they update, possibly the
/// night before an exam. "Please use the new features" belongs in
/// <see cref="AppVersionRequirement.LatestVersion"/>.
/// </remarks>
public sealed class AppVersionOptions
{
    public const string SectionName = "AppVersions";

    /// <summary>Keyed by platform: <c>ios</c> or <c>android</c>.</summary>
    public Dictionary<string, AppVersionRequirement> Platforms { get; set; } =
        new(StringComparer.OrdinalIgnoreCase);
}

public sealed class AppVersionRequirement
{
    /// <summary>Builds below this cannot be used until updated.</summary>
    public string? MinimumVersion { get; set; }

    /// <summary>Builds below this may be offered an update they can dismiss.</summary>
    public string? LatestVersion { get; set; }

    /// <summary>Shown to the student on the update screen.</summary>
    public string? Message { get; set; }

    /// <summary>Where the update button goes.</summary>
    public string? StoreUrl { get; set; }
}
