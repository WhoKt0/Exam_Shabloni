namespace PaymentProcessingSystem.Domain.Payments.Details;

public sealed record EWalletDetails(
    string Provider,     
    string WalletEmailOrId
) : IPaymentDetails;
