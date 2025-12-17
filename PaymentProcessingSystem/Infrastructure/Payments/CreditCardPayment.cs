using PaymentProcessingSystem.Application.Validation;
using PaymentProcessingSystem.Domain.Payments.Details;

namespace PaymentProcessingSystem.Infrastructure.Payments;




public sealed class CreditCardPayment : PaymentBase<CreditCardDetails>
{
    public CreditCardPayment(CreditCardDetails details, IValidator<CreditCardDetails> validator)
        : base(details, validator) { }

    protected override void DoProcessPayment()
    {
        
        
        Thread.Sleep(300);
    }
}
