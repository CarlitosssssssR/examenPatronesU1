using CleanTeeth.Domain.Entities;
using CleanTeeth.Domain.ValueObjects;
using SOLIDPrinciples.Infrastructure.Notifications;
using SOLIDPrinciples.Infrastructure.Persistence;
using SOLIDPrinciples.Application.interfaces;

namespace SOLIDPrinciples.Application;

public class AppointmentService
{

    private readonly IAppointmentRepository _repository;
    private readonly IEmailNotificationService _notification;
    private readonly ISmsNotificationService _msNotification;

    public AppointmentService(
        IAppointmentRepository repository,
        IEmailNotificationService notification,
        ISmsNotificationService msNotificationService
    )
    {
        _repository = repository;
        _notification = notification;
        _msNotification = msNotificationService;
    }

    public string Schedule(Appointment appointment, Email patientEmail, PhoneNumber phoneNumber)
    {
        Console.WriteLine("Programar cita...");

        // VALIDACIÓN REGLA DE NEGOCIO: Verificar que el dentista no tenga otra cita en el mismo horario
        if (_repository.ExistsAppointmentForDentistAt(appointment.DentistId, appointment.TimeInterval.Start))
        {
            return "El dentista esta ocupado en este momento";
        }

        // GUARDAR EN ARCHIVO
        _repository.Save(appointment);

        // ENVIAR CORREO ELECTRÓNICO AL PACIENTE
        _notification.Send(patientEmail);

        //ENVIAR SMS AL PACIENTE
        _msNotification.Send(phoneNumber);

        // VISUALIZAR MENSAJE DE CONFIRMACIÓN
        return "Cita programada con éxito.";
    }
}
