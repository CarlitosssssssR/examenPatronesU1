namespace SOLIDPrinciples_STUPID.Application.Interfaces;

using System;
using System.Collections.Generic;
using System.Text;
using CleanTeeth.Domain.Entities;

public interface IAppointmentRepository
{
    bool ExistsAppointmentForDentistAt(Guid dentistId, DateTime startTime);
    void Save(Appointment appointment);
}
