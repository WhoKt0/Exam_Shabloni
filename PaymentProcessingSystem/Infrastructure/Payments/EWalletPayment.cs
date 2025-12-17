using PaymentProcessingSystem.Application.Validation;
using PaymentProcessingSystem.Domain.Payments.Details;

namespace PaymentProcessingSystem.Infrastructure.Payments;




public sealed class EWalletPayment : PaymentBase<EWalletDetails>
{
    public EWalletPayment(EWalletDetails details, IValidator<EWalletDetails> validator)
        : base(details, validator) { }

    protected override void DoProcessPayment()
    {
        Thread.Sleep(200);
    }
}
