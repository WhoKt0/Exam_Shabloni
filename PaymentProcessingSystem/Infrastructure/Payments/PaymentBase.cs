using PaymentProcessingSystem.Application.Validation;
using PaymentProcessingSystem.Domain.Payments;
using PaymentProcessingSystem.Domain.Payments.Details;

namespace PaymentProcessingSystem.Infrastructure.Payments;





public abstract class PaymentBase<TDetails> : IPayment
    where TDetails : IPaymentDetails
{
    private TransactionStatus _status = TransactionStatus.NotStarted;

    protected PaymentBase(TDetails details, IValidator<TDetails> validator)
    {
        Details = details ?? throw new ArgumentNullException(nameof(details));
        Validator = validator ?? throw new ArgumentNullException(nameof(validator));
    }

    protected TDetails Details { get; }
    protected IValidator<TDetails> Validator { get; }

    public ValidationResult ValidatePaymentDetails()
    {
        var result = Validator.Validate(Details);
        _status = result.IsValid ? TransactionStatus.Pending : TransactionStatus.Failed;
        return result;
    }

    public void ProcessPayment()
    {
        
        if (_status == TransactionStatus.NotStarted)
            _status = TransactionStatus.Pending;

        try
        {
            DoProcessPayment();
            _status = TransactionStatus.Succeeded;
        }
        catch
        {
            _status = TransactionStatus.Failed;
            throw;
        }
    }

    public string GetTransactionStatus() => _status.ToString();

    protected abstract void DoProcessPayment();
}
