using PaymentProcessingSystem.Application.ConsoleUI;
using PaymentProcessingSystem.Application.Factories;
using PaymentProcessingSystem.Application.Services;
using PaymentProcessingSystem.Application.Validation;
using PaymentProcessingSystem.Domain.Payments;
using PaymentProcessingSystem.Domain.Payments.Details;
using PaymentProcessingSystem.Infrastructure.Payments;

namespace PaymentProcessingSystem;

internal static class Program
{
    private static void Main()
    {
        
        IUserInput ui = new ConsoleUserInput();

        var detailsReader = new PaymentDetailsReader(ui);

        
        var factory = new PaymentFactory()
            .Register<CreditCardDetails>(
                PaymentType.CreditCard,
                details => new CreditCardPayment(details, new CreditCardDetailsValidator()))
            .Register<EWalletDetails>(
                PaymentType.EWallet,
                details => new EWalletPayment(details, new EWalletDetailsValidator()))
            .Register<BankTransferDetails>(
                PaymentType.BankTransfer,
                details => new BankTransferPayment(details, new BankTransferDetailsValidator()))
            .Register<CryptoDetails>(
                PaymentType.Crypto,
                details => new CryptoPayment(details, new CryptoDetailsValidator()));

        var processor = new PaymentProcessor(factory);

        
        ui.WriteLine("=== Payment Processing System ===");
        ui.WriteLine("Выберите метод оплаты:");
        ui.WriteLine("1) Credit Card");
        ui.WriteLine("2) E-Wallet");
        ui.WriteLine("3) Bank Transfer");
        ui.WriteLine("4) Crypto");
        ui.WriteLine("");

        var type = ReadPaymentType(ui);

        
        IPaymentDetails details = detailsReader.ReadDetails(type);

        
        var payment = factory.CreatePayment(type, details);

        ui.WriteLine("");
        ui.WriteLine("Проверка данных...");
        var validation = payment.ValidatePaymentDetails();

        if (!validation.IsValid)
        {
            ui.WriteLine("Ошибка: данные невалидны:");
            foreach (var err in validation.Errors)
                ui.WriteLine($" - {err}");
            ui.WriteLine($"Статус: {payment.GetTransactionStatus()}");
            return;
        }

        ui.WriteLine("Данные корректны. Обработка платежа...");
        payment.ProcessPayment();

        ui.WriteLine($"Готово. Статус: {payment.GetTransactionStatus()}");
    }

    private static PaymentType ReadPaymentType(IUserInput ui)
    {
        while (true)
        {
            var raw = ui.ReadLine("Введите номер (1-4): ").Trim();
            if (raw == "1") return PaymentType.CreditCard;
            if (raw == "2") return PaymentType.EWallet;
            if (raw == "3") return PaymentType.BankTransfer;
            if (raw == "4") return PaymentType.Crypto;

            ui.WriteLine("Некорректный выбор. Попробуйте снова.");
        }
    }
}
