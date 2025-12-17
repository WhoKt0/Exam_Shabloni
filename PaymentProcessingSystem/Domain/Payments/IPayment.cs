using PaymentProcessingSystem.Application.Validation;

namespace PaymentProcessingSystem.Domain.Payments;

public interface IPayment
{
    
    void ProcessPayment();

    
    ValidationResult ValidatePaymentDetails();

    
    string GetTransactionStatus();
}
