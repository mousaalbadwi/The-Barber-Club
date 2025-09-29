namespace BarberShop.Web.Services;

public interface IEmailSender
{
    Task SendContactAsync(string fromName, string fromEmail, string subject, string message);
}
