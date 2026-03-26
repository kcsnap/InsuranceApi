namespace DeprecationScanner.Services;

public interface IEmailSender
{
    Task SendAsync(string subject, string htmlBody, IReadOnlyList<string> recipients, CancellationToken ct = default);
}
