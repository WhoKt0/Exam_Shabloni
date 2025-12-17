using PaymentProcessingSystem.Domain.Payments.Details;

namespace PaymentProcessingSystem.Application.Validation;

public sealed class EWalletDetailsValidator : IValidator<EWalletDetails>
{
    public ValidationResult Validate(EWalletDetails instance)
    {
        var result = new ValidationResult();

        if (string.IsNullOrWhiteSpace(instance.Provider))
            result.AddError("Провайдер электронного кошелька не должен быть пустым.");

        if (string.IsNullOrWhiteSpace(instance.WalletEmailOrId))
            result.AddError("Email/ID кошелька не должен быть пустым.");

        return result;
    }
}
