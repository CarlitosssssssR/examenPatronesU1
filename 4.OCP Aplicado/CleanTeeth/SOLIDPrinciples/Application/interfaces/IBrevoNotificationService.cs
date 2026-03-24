namespace SOLIDPrinciples.Application.interfaces
{
    using System;
    using System.Collections.Generic;
    using System.Text;
    using CleanTeeth.Domain.ValueObjects;

    public interface IBrevoNotificationService
    {
        void Send(Email patientEmail);
    }
}
