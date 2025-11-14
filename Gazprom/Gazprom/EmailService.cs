using System.Net;
using System.Net.Mail;

public class EmailService
{
    public static void SendEmail(string email, string subject, string body)
    {
        using (var smtpClient = new SmtpClient("smtp.your-email-provider.com", 587))
        {
            smtpClient.Credentials = new NetworkCredential("your-email@example.com", "your-email-password");
            smtpClient.EnableSsl = true;

            var mailMessage = new MailMessage
            {
                From = new MailAddress("your-email@example.com"),
                Subject = subject,
                Body = body,
                IsBodyHtml = true,
            };

            mailMessage.To.Add(email);

            smtpClient.Send(mailMessage);
        }
    }
}
