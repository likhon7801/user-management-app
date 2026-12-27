using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;

namespace UserManagementApp.Services
{
    public class EmailSender(IConfiguration config, ILogger<EmailSender> logger)
    {
        // Important: a mail failure must not break registration.
        public async Task SendAsync(string to, string link)
        {
            try
            {
                var message = new MimeMessage();
                message.From.Add(MailboxAddress.Parse(config["Email:Address"]!));
                message.To.Add(MailboxAddress.Parse(to));
                message.Subject = "Confirm your e-mail";
                message.Body = new TextPart("plain") { Text = $"Confirm your account: {link}" };
                // Note: skips only the revocation lookup, which fails on this network.
                using var client = new SmtpClient();
                // Note: skips only the revocation lookup, which fails on this network.
                client.CheckCertificateRevocation = false;
                await client.ConnectAsync("smtp.gmail.com", 587, SecureSocketOptions.StartTls);
                await client.AuthenticateAsync(config["Email:Address"]!, config["Email:AppPassword"]!);
                await client.SendAsync(message);
                logger.LogInformation("Confirmation e-mail sent to {To}", to);
                await client.DisconnectAsync(true);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Confirmation e-mail failed.");
            }
        }
    }
}