using CleanTeeth.Domain.ValueObjects;
using SOLIDPrinciples.Application.interfaces;
namespace SOLIDPrinciples.Infrastructure.Notifications;


public class SmsNotificationService : ISmsNotificationService
{
    public void Send(PhoneNumber patientPhone)
    {
        Console.WriteLine($"[SMS] Enviando confirmación al número: {patientPhone.Value}");
    }
}