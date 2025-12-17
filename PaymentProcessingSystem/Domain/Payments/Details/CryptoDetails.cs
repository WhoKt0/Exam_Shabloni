namespace PaymentProcessingSystem.Domain.Payments.Details;

public sealed record CryptoDetails(
    string Network,      
    string WalletAddress
) : IPaymentDetails;
