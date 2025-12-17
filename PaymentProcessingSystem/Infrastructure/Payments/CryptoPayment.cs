using PaymentProcessingSystem.Application.Validation;
using PaymentProcessingSystem.Domain.Payments.Details;

namespace PaymentProcessingSystem.Infrastructure.Payments;




public sealed class CryptoPayment : PaymentBase<CryptoDetails>
{
    public CryptoPayment(CryptoDetails details, IValidator<CryptoDetails> validator)
        : base(details, validator) { }

    protected override void DoProcessPayment()
    {
        
        Thread.Sleep(500);
    }
}
