using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Configuration;
using MimeKit;

namespace BarberShop.Web.Services;

public class MailKitEmailSender : IEmailSender
{
    private readonly IConfiguration _config;
    public MailKitEmailSender(IConfiguration config) => _config = config;

    public async Task SendContactAsync(string fromName, string fromEmail, string subject, string message)
    {
        // read from your "Mail" section
        var host = _config["Mail:Host"] ?? throw new Exception("Mail:Host missing.");
        var port = int.TryParse(_config["Mail:Port"], out var p) ? p : 587;
        var user = _config["Mail:User"] ?? throw new Exception("Mail:User missing.");
        var pass = _config["Mail:Pass"] ?? throw new Exception("Mail:Pass missing.");
        var toList = (_config["Mail:To"] ?? user) // default to same account
                       .Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
        var fromNameCfg = _config["Mail:FromName"] ?? "Website";

        var msg = new MimeMessage();
        msg.From.Add(new MailboxAddress(fromNameCfg, user)); // From = your SMTP account
        foreach (var to in toList) msg.To.Add(MailboxAddress.Parse(to));
        msg.Subject = string.IsNullOrWhiteSpace(subject) ? "New contact message" : subject.Trim();

        // body
        var bodyText = $@"Name: {fromName}
Email: {fromEmail}

Message:
{message}";
        msg.Body = new TextPart("plain") { Text = bodyText };

        // reply-to = user's email so you can reply directly
        if (!string.IsNullOrWhiteSpace(fromEmail))
            msg.ReplyTo.Add(MailboxAddress.Parse(fromEmail.Trim()));

        using var client = new SmtpClient();
        await client.ConnectAsync(host, port, SecureSocketOptions.StartTls);
        await client.AuthenticateAsync(user, pass);
        await client.SendAsync(msg);
        await client.DisconnectAsync(true);
    }
}
