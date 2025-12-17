using PaymentProcessingSystem.Domain.Payments;
using PaymentProcessingSystem.Domain.Payments.Details;

namespace PaymentProcessingSystem.Application.ConsoleUI;




public sealed class PaymentDetailsReader
{
    private readonly IUserInput _ui;

    public PaymentDetailsReader(IUserInput ui) => _ui = ui;

    public IPaymentDetails ReadDetails(PaymentType type) => type switch
    {
        PaymentType.CreditCard => ReadCreditCard(),
        PaymentType.EWallet => ReadEWallet(),
        PaymentType.BankTransfer => ReadBankTransfer(),
        PaymentType.Crypto => ReadCrypto(),
        _ => throw new ArgumentOutOfRangeException(nameof(type), type, "Неизвестный тип оплаты.")
    };

    private CreditCardDetails ReadCreditCard()
    {
        _ui.WriteLine("Введите данные кредитной карты:");
        var number = _ui.ReadLine("  Номер карты: ");
        var holder = _ui.ReadLine("  Держатель карты: ");
        var exp = _ui.ReadLine("  Срок действия (MM/YY): ");
        var cvv = _ui.ReadLine("  CVV: ");
        return new CreditCardDetails(number, holder, exp, cvv);
    }

    private EWalletDetails ReadEWallet()
    {
        _ui.WriteLine("Введите данные электронного кошелька:");
        var provider = _ui.ReadLine("  Провайдер (PayPal/ApplePay/...): ");
        var id = _ui.ReadLine("  Email/ID: ");
        return new EWalletDetails(provider, id);
    }

    private BankTransferDetails ReadBankTransfer()
    {
        _ui.WriteLine("Введите данные банковского перевода:");
        var bank = _ui.ReadLine("  Банк: ");
        var receiver = _ui.ReadLine("  Получатель: ");
        var iban = _ui.ReadLine("  IBAN/номер счета: ");
        return new BankTransferDetails(bank, receiver, iban);
    }

    private CryptoDetails ReadCrypto()
    {
        _ui.WriteLine("Введите данные криптоплатежа:");
        var network = _ui.ReadLine("  Сеть (BTC/ETH/...): ");
        var address = _ui.ReadLine("  Адрес кошелька: ");
        return new CryptoDetails(network, address);
    }
}
