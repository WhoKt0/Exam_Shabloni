using PaymentProcessingSystem.Application.Validation;
using PaymentProcessingSystem.Domain.Payments.Details;

namespace PaymentProcessingSystem.Infrastructure.Payments;




public sealed class BankTransferPayment : PaymentBase<BankTransferDetails>
{
    public BankTransferPayment(BankTransferDetails details, IValidator<BankTransferDetails> validator)
        : base(details, validator) { }

    protected override void DoProcessPayment()
    {
        
        Thread.Sleep(400);
    }
}
