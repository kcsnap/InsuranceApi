using MailKit.Net.Smtp;
using MimeKit;

namespace DeprecationScanner.Services;

public class SmtpEmailSender(string host, int port, string fromAddress, string? username, string? password) : IEmailSender
{
    public async Task SendAsync(string subject, string htmlBody, IReadOnlyList<string> recipients, CancellationToken ct = default)
    {
        var message = new MimeMessage();
        message.From.Add(MailboxAddress.Parse(fromAddress));
        foreach (var recipient in recipients)
            message.To.Add(MailboxAddress.Parse(recipient));

        message.Subject = subject;
        message.Body = new TextPart("html") { Text = htmlBody };

        using var client = new SmtpClient();
        await client.ConnectAsync(host, port, MailKit.Security.SecureSocketOptions.StartTlsWhenAvailable, ct);

        if (!string.IsNullOrEmpty(username))
            await client.AuthenticateAsync(username, password, ct);

        await client.SendAsync(message, ct);
        await client.DisconnectAsync(true, ct);
    }
}
