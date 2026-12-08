
namespace PrimeTechAPI.Application.Abstraction;

public interface IEmailService
{
    void SendEmail(string to, string subject, string body);
}
