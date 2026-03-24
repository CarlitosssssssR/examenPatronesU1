using CleanTeeth.Domain.ValueObjects;
using SOLIDPrinciples.Application.interfaces;

namespace SOLIDPrinciples.Infrastructure.Notifications;

public class EmailNotificationService : IEmailNotificationService
{
    public void Send(Email emailPatient)
    {
        Console.WriteLine($"Email enviado para: {emailPatient.Value}");
    }
}
