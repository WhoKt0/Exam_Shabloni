using PaymentProcessingSystem.Domain.Payments.Details;

namespace PaymentProcessingSystem.Application.Validation;

public sealed class BankTransferDetailsValidator : IValidator<BankTransferDetails>
{
    public ValidationResult Validate(BankTransferDetails instance)
    {
        var result = new ValidationResult();

        if (string.IsNullOrWhiteSpace(instance.BankName))
            result.AddError("Название банка не должно быть пустым.");

        if (string.IsNullOrWhiteSpace(instance.ReceiverName))
            result.AddError("Имя получателя не должно быть пустым.");

        if (string.IsNullOrWhiteSpace(instance.IbanOrAccountNumber) || instance.IbanOrAccountNumber.Trim().Length < 10)
            result.AddError("IBAN/номер счета должен быть указан (минимум 10 символов).");

        return result;
    }
}
