using PaymentProcessingSystem.Application.Factories;
using PaymentProcessingSystem.Domain.Payments;
using PaymentProcessingSystem.Domain.Payments.Details;

namespace PaymentProcessingSystem.Application.Services;




public sealed class PaymentProcessor
{
    private readonly IPaymentFactory _factory;

    public PaymentProcessor(IPaymentFactory factory) => _factory = factory;

    public IPayment Process(PaymentType type, IPaymentDetails details)
    {
        var payment = _factory.CreatePayment(type, details);

        var validation = payment.ValidatePaymentDetails();
        if (!validation.IsValid)
            return payment;

        payment.ProcessPayment();
        return payment;
    }
}
