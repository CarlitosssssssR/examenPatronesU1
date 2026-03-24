namespace SOLIDPrinciples.Application.interfaces;

using CleanTeeth.Domain.ValueObjects;


public interface ISmsNotificationService
{
    void Send(PhoneNumber patientPhone);
}
