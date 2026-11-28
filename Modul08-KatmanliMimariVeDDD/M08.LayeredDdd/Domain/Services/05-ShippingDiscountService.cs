using M08.LayeredDdd.Domain.Entities;
using M08.LayeredDdd.Domain.ValueObjects;

namespace M08.LayeredDdd.Domain.Services;

public static class ShippingDiscountService
{
    public static readonly Money FreeShippingThreshold = Money.Try(2_000m);

    public const decimal LoyalCustomerRate = 0.05m;

    public static Money CalculateDiscount(Order order, bool isLoyalCustomer, Money shippingCost)
    {
        ArgumentNullException.ThrowIfNull(order);

        var discount = Money.Try(0m);

        if (order.Total.Amount >= FreeShippingThreshold.Amount)
        {
            discount = discount.Add(shippingCost);
        }

        if (isLoyalCustomer)
        {
            discount = discount.Add(Money.Try(order.Total.Amount * LoyalCustomerRate));
        }

        return discount;
    }
}
