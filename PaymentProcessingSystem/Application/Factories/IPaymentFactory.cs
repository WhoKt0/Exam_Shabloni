using PaymentProcessingSystem.Domain.Payments;
using PaymentProcessingSystem.Domain.Payments.Details;

namespace PaymentProcessingSystem.Application.Factories;

public interface IPaymentFactory
{
    IPayment CreatePayment(PaymentType type, IPaymentDetails details);
}
