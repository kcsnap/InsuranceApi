using Azure.Communication.Email;

namespace DeprecationScanner.Services;

public class AcsEmailSender(string connectionString, string fromAddress) : IEmailSender
{
    public async Task SendAsync(string subject, string htmlBody, IReadOnlyList<string> recipients, CancellationToken ct = default)
    {
        var client = new EmailClient(connectionString);

        var toRecipients = recipients
            .Select(r => new EmailAddress(r))
            .ToList();

        var message = new EmailMessage(
            senderAddress: fromAddress,
            recipients: new EmailRecipients(toRecipients),
            content: new EmailContent(subject) { Html = htmlBody });

        var operation = await client.SendAsync(Azure.WaitUntil.Completed, message, ct);

        if (operation.Value.Status != EmailSendStatus.Succeeded)
            throw new InvalidOperationException($"ACS email send failed with status: {operation.Value.Status}");
    }
}
