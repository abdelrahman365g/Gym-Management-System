using GymManagementSystem.MailHelpers;
using MailKit;
using Microsoft.Extensions.Options;
using MimeKit;
using MailKit.Net.Smtp;
using IMailService = GymManagementSystem.Services.Interfaces.IMailService;

namespace GymManagementSystem.Services.Classes;

public class MailService : IMailService
{
    private readonly MailSettings _mailSettings;

    public MailService(IOptions<MailSettings> options)
    {
        _mailSettings = options.Value;
    }

    public async Task SendEmailAsync(Email email)
    {
        var mail = new MimeMessage { Subject = email.Subject };
        mail.From.Add(new MailboxAddress(_mailSettings.DisplayName, _mailSettings.Email));
        mail.To.Add(MailboxAddress.Parse(email.To));
        mail.Body = new TextPart(MimeKit.Text.TextFormat.Html) { Text = email.Body };

        using var smtp = new SmtpClient();

        var host = _mailSettings.Host;
        var port = _mailSettings.Port;
        await smtp.ConnectAsync(host, port, MailKit.Security.SecureSocketOptions.StartTls);
        await smtp.AuthenticateAsync(_mailSettings.Email, _mailSettings.Password);
        await smtp.SendAsync(mail);
        await smtp.DisconnectAsync(true);
    }
}