using CleanTeeth.Domain.Entities;
using CleanTeeth.Domain.ValueObjects;
using SOLIDPrinciples.Application;
using SOLIDPrinciples.Infrastructure.Notifications;
using SOLIDPrinciples.Infrastructure.Persistence;
using SOLIDPrinciples.Application.interfaces;

namespace SOLIDPrinciples;

internal class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("╔══════════════════════════════════════════════════════════════════════════════════════╗");
        Console.WriteLine("║  PRINCIPIOS SOLID                                                                    ║");
        Console.WriteLine("║  PASO 2: INTERFACE SEGREGATION PRINCIPLE (ISP) - PRINCIPIO DE SEGREACION DE INTERFAZ ║");
        Console.WriteLine("║  Sistema CleanTeeth - REFACTORIZADO                                                  ║");
        Console.WriteLine("╚══════════════════════════════════════════════════════════════════════════════════════╝\n");

        // Crear Email del paciente
        Email patientEmail = new Email("johndoe@email.com");

        PhoneNumber phoneNumber = new PhoneNumber("+593 967977374");

        // Crear paciente
        Patient patient = new Patient("John Doe", patientEmail, phoneNumber);

        // Crear Email del dentista
        Email dentistEmail = new Email("dentist@gmail.com");

        // Crear dentista
        Dentist dentist = new Dentist("Dr. Smith", dentistEmail);

        // Crear consultorio
        DentalOffice dentalOffice = new DentalOffice("Consultorio de limpieza dental");

        // Crear intervalo de tiempo
        TimeInterval timeInterval = new TimeInterval(
            DateTime.UtcNow.AddHours(1),
            DateTime.UtcNow.AddHours(2)
        );

        // Crear cita (Appointment)
        Appointment appointment = new Appointment(
            patient.Id,
            dentist.Id,
            dentalOffice.Id,
            timeInterval
        );

        // Crear el repositorio de citas y el servicio de notificaciones
        IAppointmentRepository repository = new AppointmentRepository();
        
        //Interfaz segregada para el servicio de notificaciones por Email
        IEmailNotificationService notification = new EmailNotificationService();

        //Interfaz segregada para el servicio de notificaciones por SMS
        ISmsNotificationService twiloSmsNotification = new TwiloSmsNotificationService();

        // Crear el servicio de citas
        AppointmentService appointmentService = new AppointmentService(repository, notification, twiloSmsNotification);

        // Agendar la cita
        string result = appointmentService.Schedule(appointment, patientEmail, phoneNumber);

        Console.WriteLine(result);
    }
}