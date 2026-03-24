namespace SOLIDPrinciples_STUPID.Infrastructure.Notifications;

using System;
using System.Collections.Generic;
using System.Text;
using CleanTeeth.Domain.ValueObjects;
using SOLIDPrinciples_STUPID.Application.Interfaces;

public class EmailNotificationService : IEmailNotificationService
{
    public void Send(Email email)
    {
        Console.WriteLine($"Email enviado para: {email.Value}");
    }
}
