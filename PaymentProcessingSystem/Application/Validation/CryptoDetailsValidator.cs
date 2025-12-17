using System.Text.RegularExpressions;
using PaymentProcessingSystem.Domain.Payments.Details;

namespace PaymentProcessingSystem.Application.Validation;

public sealed class CryptoDetailsValidator : IValidator<CryptoDetails>
{
    public ValidationResult Validate(CryptoDetails instance)
    {
        var result = new ValidationResult();

        if (string.IsNullOrWhiteSpace(instance.Network))
            result.AddError("Сеть (network) не должна быть пустой.");

        if (string.IsNullOrWhiteSpace(instance.WalletAddress))
        {
            result.AddError("Адрес кошелька не должен быть пустым.");
            return result;
        }

        
        var addr = instance.WalletAddress.Trim();
        if (addr.Length < 20)
            result.AddError("Адрес кошелька слишком короткий.");

        if (!Regex.IsMatch(addr, "^[a-zA-Z0-9]+$"))
            result.AddError("Адрес кошелька должен содержать только латинские буквы и цифры (упрощенная проверка).");

        return result;
    }
}
