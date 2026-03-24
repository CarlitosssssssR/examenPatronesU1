using CleanTeeth.Domain.ValueObjects;
namespace SOLIDPrinciples.Application.interfaces;


public interface IEmailNotificationService
{
    void Send(Email patientEmail);
}
