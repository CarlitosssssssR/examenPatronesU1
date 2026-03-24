namespace SOLIDPrinciples_STUPID.Infrastructure.Persistence;

using System;
using System.Collections.Generic;
using System.Text;
using CleanTeeth.Domain.Entities;
using SOLIDPrinciples_STUPID.Application.Interfaces;

public class AppointmentRepositoryService : IAppointmentRepository
{
    private static readonly List<Appointment> _appointments = new();

    public bool ExistsAppointmentForDentistAt(Guid dentistId, DateTime startTime)
    {
        return _appointments.Any(a =>
            a.DentistId == dentistId &&
            a.TimeInterval.Start == startTime);
    }

    public void Save(Appointment appointment)
    {
        // Guardar en la "base de datos" en memoria
        _appointments.Add(appointment);

        // El comportamiento específico de Infraestructura (guardar en archivo)
        File.AppendAllText("appointments.txt", appointment.Id + Environment.NewLine);
    }
}
