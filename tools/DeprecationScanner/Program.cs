using DeprecationScanner.Services;

var repoRoot = GetArg(args, "--repo-root") ?? throw new ArgumentException("--repo-root is required.");
var baseRef = GetArg(args, "--base-ref") ?? "origin/main";
var recipientsRaw = GetArg(args, "--recipients") ?? throw new ArgumentException("--recipients is required.");
var emailProvider = GetArg(args, "--email-provider") ?? "smtp";
var dryRun = args.Contains("--dry-run");
var failOnDeprecation = args.Contains("--fail-on-deprecation");

try
{
    Console.WriteLine($"[DeprecationScanner] Scanning {repoRoot} against {baseRef}");

    var changedFiles = GetChangedFiles(repoRoot, baseRef);
    Console.WriteLine($"[DeprecationScanner] {changedFiles.Count} changed .cs file(s) found.");

    var endpoints = RoslynParser.ParseDirectory(repoRoot, changedFiles);

    if (endpoints.Count == 0)
    {
        Console.WriteLine("[DeprecationScanner] No newly deprecated endpoints detected. Exiting.");
        return 0;
    }

    Console.WriteLine($"[DeprecationScanner] {endpoints.Count} newly deprecated endpoint(s) detected:");
    foreach (var ep in endpoints)
        Console.WriteLine($"  - {ep.Controller}.{ep.Action} | sunset: {ep.SunsetDate:yyyy-MM-dd} | reason: {ep.Reason}");

    var recipients = recipientsRaw
        .Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
        .ToList();

    var buildId = Environment.GetEnvironmentVariable("BUILD_BUILDID") ?? "local";
    var branch = Environment.GetEnvironmentVariable("BUILD_SOURCEBRANCH") ?? baseRef;

    var subject = EmailComposer.ComposeSubject(endpoints);
    var html = EmailComposer.ComposeHtml(endpoints, buildId, branch);

    if (dryRun)
    {
        Console.WriteLine($"[DeprecationScanner] [DRY-RUN] Would send to: {string.Join(", ", recipients)}");
        Console.WriteLine($"[DeprecationScanner] [DRY-RUN] Subject: {subject}");
    }
    else
    {
        var sender = BuildEmailSender(emailProvider);
        await sender.SendAsync(subject, html, recipients);
        Console.WriteLine($"[DeprecationScanner] Notification sent to {recipients.Count} recipient(s).");
    }

    return failOnDeprecation ? 2 : 0;
}
catch (Exception ex)
{
    Console.Error.WriteLine($"[DeprecationScanner] ERROR: {ex.Message}");
    return 1;
}

static string? GetArg(string[] args, string name)
{
    var idx = Array.IndexOf(args, name);
    return idx >= 0 && idx + 1 < args.Length ? args[idx + 1] : null;
}

static IReadOnlyList<string> GetChangedFiles(string repoRoot, string baseRef)
{
    try
    {
        var psi = new System.Diagnostics.ProcessStartInfo("git", $"diff --name-only {baseRef} HEAD")
        {
            WorkingDirectory = repoRoot,
            RedirectStandardOutput = true,
            UseShellExecute = false
        };
        using var process = System.Diagnostics.Process.Start(psi)!;
        var output = process.StandardOutput.ReadToEnd();
        process.WaitForExit();
        return output.Split('\n', StringSplitOptions.RemoveEmptyEntries)
                     .Where(f => f.EndsWith(".cs", StringComparison.OrdinalIgnoreCase))
                     .ToList();
    }
    catch
    {
        Console.WriteLine("[DeprecationScanner] Could not run git diff — scanning all .cs files.");
        return Directory.GetFiles(repoRoot, "*.cs", SearchOption.AllDirectories);
    }
}

static IEmailSender BuildEmailSender(string provider)
{
    if (provider.Equals("acs", StringComparison.OrdinalIgnoreCase))
    {
        var connStr = Environment.GetEnvironmentVariable("ACS_CONNECTION_STRING")
            ?? throw new InvalidOperationException("ACS_CONNECTION_STRING env var is required for ACS provider.");
        var fromAddr = Environment.GetEnvironmentVariable("ACS_FROM_ADDRESS")
            ?? throw new InvalidOperationException("ACS_FROM_ADDRESS env var is required for ACS provider.");
        return new AcsEmailSender(connStr, fromAddr);
    }

    var smtpHost = Environment.GetEnvironmentVariable("SMTP_HOST") ?? "localhost";
    var smtpPort = int.TryParse(Environment.GetEnvironmentVariable("SMTP_PORT"), out var p) ? p : 587;
    var smtpFrom = Environment.GetEnvironmentVariable("SMTP_FROM") ?? "deprecation-scanner@insurance.local";
    var smtpUser = Environment.GetEnvironmentVariable("SMTP_USER");
    var smtpPass = Environment.GetEnvironmentVariable("SMTP_PASS");
    return new SmtpEmailSender(smtpHost, smtpPort, smtpFrom, smtpUser, smtpPass);
}
