namespace SOLIDPrinciples.Infrastructure.Notifications;

using System;
using System.Collections.Generic;
using System.Text;
using CleanTeeth.Domain.ValueObjects;
using SOLIDPrinciples.Application.interfaces;

public class BrevoNotificationService : IEmailNotificationServices
{
    public void Send(Email patientEmail)
    {
        // Simulación de configuración de API
        string apiKey = "BREVO_API_KEY_FAKE";
        string sender = "clinic@cleanteeth.com";

        // Simulación de armado del mensaje
        string subject = "Confirmación de cita";
        string body = $"Hola, tu cita ha sido confirmada. Correo destino: {patientEmail.Value}";

        // Simulación de envío (como si fuera HTTP request)
        Console.WriteLine("🔵 Conectando con Brevo API...");
        Console.WriteLine($"🔑 API KEY: {apiKey}");
        Console.WriteLine($"📨 Enviando email desde: {sender}");
        Console.WriteLine($"📩 Para: {patientEmail.Value}");
        Console.WriteLine($"📝 Asunto: {subject}");
        Console.WriteLine($"📄 Mensaje: {body}");
        Console.WriteLine("✅ Email enviado correctamente usando Brevo (simulado)");
    }
}
