using CleanTeeth.Domain.ValueObjects;
namespace SOLIDPrinciples.Application.interfaces;


public interface IEmailNotificationServices
{
    void Send(Email patientEmail);
}
