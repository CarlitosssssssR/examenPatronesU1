namespace SOLIDPrinciples_STUPID.Application.Interfaces;

using System;
using System.Collections.Generic;
using System.Text;
using CleanTeeth.Domain.ValueObjects;

public interface IEmailNotificationService
{
    void Send(Email email);
}
