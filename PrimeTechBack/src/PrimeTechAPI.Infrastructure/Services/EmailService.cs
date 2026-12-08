
using PrimeTechAPI.Application.Abstraction;
using System.Net;
using System.Net.Mail;

namespace PrimeTechAPI.Infrastructure.Services;

public class EmailService : IEmailService
{
    public void SendEmail(string to, string subject, string body)
    {
        MailMessage mail = new MailMessage();
        mail.From = new MailAddress("g.kokolashvili017@gmail.com");
        mail.To.Add(to);
        mail.Subject = subject;
        mail.Body = body;
        mail.IsBodyHtml = true;

        SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587);
        smtp.Credentials = new NetworkCredential("g.kokolashvili017@gmail.com", "gedw qsim gvih qwfv");
        smtp.UseDefaultCredentials = false;
        smtp.EnableSsl = true;

        smtp.Send(mail);
    }
}
