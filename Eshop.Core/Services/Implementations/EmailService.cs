using Microsoft.Extensions.Configuration;
using Eshop.Core.Services.Interfaces;
using System.Net;
using System.Net.Mail;

namespace Eshop.Core.Services.Implementations;

public class EmailService : IEmailService
{
    private readonly IConfiguration _configuration;

    public EmailService(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public async Task<bool> SendEmail(string to, string subject, string body)
    {
        try
        {
            var smtpSection = _configuration.GetRequiredSection("Smtp");
            if (smtpSection == null)
                throw new ArgumentNullException(nameof(smtpSection));

            var mail = new MailMessage
            {
                From = new MailAddress(
                    smtpSection.GetRequiredSection("UserName").Value ?? throw new ArgumentNullException("Smtp.UserName"),
                    smtpSection["DisplayName"]
                ),
                Subject = subject,
                Body = body,
                IsBodyHtml = true
            };

            mail.To.Add(to);

            using var smtpServer = new SmtpClient(smtpSection["Host"])
            {
                Port = int.Parse(smtpSection.GetRequiredSection("Port").Value ?? throw new ArgumentNullException("Smtp.Port")),
                EnableSsl = bool.Parse(smtpSection.GetRequiredSection("EnableSsl").Value ?? throw new ArgumentNullException("Smtp.EnableSsl")),
                Credentials = new NetworkCredential(
                    smtpSection["UserName"],
                    smtpSection["Password"]
                )
            };

            await smtpServer.SendMailAsync(mail);
            return true;
        }
        catch (Exception)
        {
            return false;
        }
    }
}