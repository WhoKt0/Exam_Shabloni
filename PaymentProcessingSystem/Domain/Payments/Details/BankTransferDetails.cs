namespace PaymentProcessingSystem.Domain.Payments.Details;

public sealed record BankTransferDetails(
    string BankName,
    string ReceiverName,
    string IbanOrAccountNumber
) : IPaymentDetails;
