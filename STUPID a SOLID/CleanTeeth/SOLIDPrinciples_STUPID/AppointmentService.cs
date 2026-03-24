using CleanTeeth.Domain.Entities;
using CleanTeeth.Domain.ValueObjects;
using SOLIDPrinciples_STUPID.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace SOLIDPrinciples_STUPID;

public class AppointmentService
{
    private readonly IAppointmentRepository _appointmentRepository;
    private readonly IEmailNotificationService _notificationService;


    public AppointmentService(IAppointmentRepository appointmentRepository, IEmailNotificationService notificationService)
    {
        _appointmentRepository = appointmentRepository;
        _notificationService = notificationService;
    }

    public string Schedule(Appointment appointment, Email patientEmail)
    {
        Console.WriteLine("Programar cita...");

        // VALIDACIÓN REGLA DE NEGOCIO: Verificar que el dentista no tenga otra cita en el mismo horario
        if ( _appointmentRepository.ExistsAppointmentForDentistAt(appointment.DentistId, appointment.TimeInterval.Start))
        { 
            return "El dentista está ocupadO en ese momento.";
        }

        // AGREGAR LA CITA AL LISTADO DE CITAS
        _appointmentRepository.Save(appointment);

        // GUARDAR EN ARCHIVO

        // ENVIAR CORREO ELECTRÓNICO AL PACIENTE
        _notificationService.Send(patientEmail);
        // VISUALIZAR MENSAJE DE CONFIRMACIÓN
        return "Cita programada con éxito.";
    }
}

