using PaymentProcessingSystem.Domain.Payments;
using PaymentProcessingSystem.Domain.Payments.Details;

namespace PaymentProcessingSystem.Application.Factories;





public sealed class PaymentFactory : IPaymentFactory
{
    private readonly Dictionary<PaymentType, Func<IPaymentDetails, IPayment>> _creators = new();

    public PaymentFactory Register<TDetails>(PaymentType type, Func<TDetails, IPayment> creator)
        where TDetails : IPaymentDetails
    {
        _creators[type] = details =>
        {
            if (details is not TDetails typed)
                throw new ArgumentException($"Ожидались данные типа {typeof(TDetails).Name} для {type}, но получен {details.GetType().Name}.");

            return creator(typed);
        };

        return this;
    }

    public IPayment CreatePayment(PaymentType type, IPaymentDetails details)
    {
        if (!_creators.TryGetValue(type, out var creator))
            throw new NotSupportedException($"Тип оплаты '{type}' не зарегистрирован в фабрике.");

        return creator(details);
    }
}
