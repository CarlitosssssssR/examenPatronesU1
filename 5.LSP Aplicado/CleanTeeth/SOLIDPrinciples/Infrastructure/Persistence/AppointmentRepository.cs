using CleanTeeth.Domain.Entities;
using SOLIDPrinciples.Application.interfaces;
namespace SOLIDPrinciples.Infrastructure.Persistence;

public class AppointmentRepository : IAppointmentRepository
{
    public bool ExistsAppointmentForDentistAt(Guid dentistId, DateTime startTime) {
        return false;
    }
    public void Save(Appointment appointment)
    {
        File.AppendAllText("appointments.txt", appointment.Id + Environment.NewLine);
    }
}
