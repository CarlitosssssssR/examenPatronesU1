using CleanTeeth.Domain.ValueObjects;
using SOLIDPrinciples.Application.interfaces;
namespace SOLIDPrinciples.Infrastructure.Notifications;


public class SmsNotificationService : IEmailNotificationServices
{
    public void Send(Email patientEmail)
    {
        Console.WriteLine($"[SMS] Enviando mensaje de texto confirmando cita al usuario con correo: {patientEmail.Value}");
    }
}
