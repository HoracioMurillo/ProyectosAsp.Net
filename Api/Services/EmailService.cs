using System.Net;
using System.Net.Mail;

namespace PortafolioNet.Services
{
    public class EmailService : IEmailService
    {
        private readonly IConfiguration _config;

        public EmailService(IConfiguration config)
        {
            _config = config;
        }

        public async Task SendAsync(string to, string subject, string body)
        {
            var smtp = new SmtpClient
            {
                Host = _config["Email:Host"],
                Port = int.Parse(_config["Email:Port"]),
                EnableSsl = true,
                Credentials = new NetworkCredential(
                    _config["Email:User"],
                    _config["Email:Password"]
                )
            };

            var mail = new MailMessage(
                _config["Email:User"],
                to,
                subject,
                body
            );

            await smtp.SendMailAsync(mail);
        }
    }
}
