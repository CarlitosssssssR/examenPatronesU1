namespace CleanTeeth.Domain.ValueObjects;

using System.Text.RegularExpressions;
using CleanTeeth.Domain.Entities;
using CleanTeeth.Domain.Exceptions;

public class PhoneNumber
{
    public string Value { get; } = null!;

    public PhoneNumber(string phoneNumber)
    {
        if (string.IsNullOrWhiteSpace(phoneNumber))
        {
            throw new BusinessRuleException($"El {nameof(phoneNumber)} es requerido");
        }

        // Validar formato ecuatoriano: +593 seguido de 9 dígitos
        var regex = new Regex(@"^\+593 \d{9}$");

        if (!regex.IsMatch(phoneNumber))
        {
            throw new BusinessRuleException($"El {nameof(phoneNumber)} no es válido. Debe tener formato +593XXXXXXXXX");
        }

        Value = phoneNumber;
    }
}
