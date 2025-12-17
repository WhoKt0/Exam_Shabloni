namespace PaymentProcessingSystem.Domain.Payments.Details;

public sealed record CreditCardDetails(
    string CardNumber,
    string CardHolderName,
    string ExpiryMonthYear,
    string Cvv
) : IPaymentDetails;
