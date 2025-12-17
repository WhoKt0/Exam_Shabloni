namespace PaymentProcessingSystem.Domain.Payments;

public enum TransactionStatus
{
    NotStarted = 0,
    Pending = 1,
    Succeeded = 2,
    Failed = 3
}
