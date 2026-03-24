using CleanTeeth.Domain.Entities;
using CleanTeeth.Domain.ValueObjects;
using SOLIDPrinciples_STUPID.Application.Interfaces;
using SOLIDPrinciples_STUPID.Infrastructure.Notifications;
using SOLIDPrinciples_STUPID.Infrastructure.Persistence;

namespace SOLIDPrinciples_STUPID;

internal class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("╔════════════════════════════════════════════════════════════╗");
        Console.WriteLine("║  PRINCIPIOS SOLID                                          ║");
        Console.WriteLine("║  CÓDIGO CON ANTIPATRONES (STUPID)                          ║");
        Console.WriteLine("║  Sistema CleanTeeth                                        ║");
        Console.WriteLine("╚════════════════════════════════════════════════════════════╝\n");
        
        // Crear Email del paciente
        Email patientEmail = new Email("johndoe@email.com");

        // Crear paciente
        Patient patient = new Patient("John Doe", patientEmail);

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


        //Intanciar interfaces
            IAppointmentRepository appointmentRepository = new AppointmentRepositoryService();
            IEmailNotificationService notificationService = new EmailNotificationService();
        // Crear el servicio de citas
        AppointmentService appointmentService = new AppointmentService(appointmentRepository, notificationService);

        // Agendar la cita
        string resultMessage = appointmentService.Schedule(appointment, patientEmail);

        Console.WriteLine(resultMessage);
    }
}