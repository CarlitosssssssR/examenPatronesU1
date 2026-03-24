using CleanTeeth.Domain.Entities;
namespace SOLIDPrinciples.Application.interfaces;

public interface IAppointmentRepository
{
    bool ExistsAppointmentForDentistAt(Guid dentistId, DateTime startTime);
    void Save(Appointment appointment);

}
