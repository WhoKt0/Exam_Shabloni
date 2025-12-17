using System.Text.RegularExpressions;
using PaymentProcessingSystem.Domain.Payments.Details;

namespace PaymentProcessingSystem.Application.Validation;

public sealed class CreditCardDetailsValidator : IValidator<CreditCardDetails>
{
    public ValidationResult Validate(CreditCardDetails instance)
    {
        var result = new ValidationResult();

        var digitsOnly = Regex.Replace(instance.CardNumber ?? string.Empty, "\D", "");
        if (digitsOnly.Length is < 13 or > 19)
            result.AddError("Номер карты должен содержать от 13 до 19 цифр.");

        if (string.IsNullOrWhiteSpace(instance.CardHolderName))
            result.AddError("Имя держателя карты не должно быть пустым.");

        
        if (string.IsNullOrWhiteSpace(instance.ExpiryMonthYear) ||
            !Regex.IsMatch(instance.ExpiryMonthYear.Trim(), "^(0[1-9]|1[0-2])\/(\d{2}|\d{4})$"))
            result.AddError("Срок действия должен быть в формате MM/YY или MM/YYYY.");

        var cvvDigits = Regex.Replace(instance.Cvv ?? string.Empty, "\D", "");
        if (cvvDigits.Length is < 3 or > 4)
            result.AddError("CVV должен содержать 3-4 цифры.");

        return result;
    }
}
