using System.Net;
using System.Net.Mail;

namespace Abis.Shell.Web.Helpers;
public class EmailService
{
    private readonly IConfiguration _configuration;
    public EmailService(IConfiguration configuration)
    {
        _configuration = configuration;
    }
    public async Task SendEmailAsync(string toEmail, string subject, string body)
    {
        Console.WriteLine("📧 SendEmailAsync METODU ÇAĞRILDI");

        var smtpHost = _configuration["Smtp:Host"];
        var smtpPort = int.Parse(_configuration["Smtp:Port"]!);
        var smtpUser = _configuration["Smtp:Username"];
        var smtpPass = _configuration["Smtp:Password"];
        var fromEmail = _configuration["Smtp:FromEmail"];

        using var client = new SmtpClient(smtpHost, smtpPort)
        {
            EnableSsl = true,
            Credentials = new NetworkCredential(smtpUser, smtpPass)
        };

        var message = new MailMessage(fromEmail, toEmail, subject, body)
        {
            IsBodyHtml = true
        };

        try
        {
            await client.SendMailAsync(message);
            Console.WriteLine("✅ Mail başarıyla gönderildi.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("❌ E-posta gönderimi başarısız: " + ex.Message);
        }
    }
}
