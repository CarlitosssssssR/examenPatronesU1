namespace SOLIDPrinciples.Infrastructure.Notifications;

using CleanTeeth.Domain.ValueObjects;
using SOLIDPrinciples.Application.interfaces;

public class TwiloSmsNotificationService : ISmsNotificationService
{
    public void Send(PhoneNumber patientPhone)
    {
        Console.WriteLine($"SMS enviado con Twilio para {patientPhone.Value}");
    }
}
