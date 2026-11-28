using M05.TestableDesign.Domain;
using M05.TestableDesign.Ports;
using Microsoft.Extensions.Logging;

namespace M05.TestableDesign.CheckoutFeature;

public sealed record CheckoutResult(bool IsSuccessful, string? Reference, Money Charged, string? Failure)
{
    public static CheckoutResult Success(string reference, Money charged) =>
        new(true, reference, charged, null);

    public static CheckoutResult Failed(string reason) =>
        new(false, null, Money.Try(0m), reason);
}

public sealed class CheckoutService(
    IPaymentGateway paymentGateway,
    ICouponRepository couponRepository,
    TimeProvider timeProvider,
    ILogger<CheckoutService> logger)
{
    public static readonly EventId CouponRejected = new(1001, nameof(CouponRejected));

    public async Task<CheckoutResult> PayAsync(
        Money total,
        string? couponCode,
        CancellationToken cancellationToken = default)
    {
        if (total.Amount <= 0)
        {
            return CheckoutResult.Failed("Tutar pozitif olmalıdır.");
        }

        var payable = total;

        if (!string.IsNullOrWhiteSpace(couponCode))
        {
            var coupon = await couponRepository.FindAsync(couponCode, cancellationToken);

            var now = timeProvider.GetUtcNow();

            if (coupon is null || !coupon.IsValidAt(now))
            {
                logger.LogWarning(
                    CouponRejected,
                    "Kupon reddedildi. Kod: {CouponCode}",
                    couponCode);
            }
            else
            {
                var discount = Money.Try(
                    decimal.Round(total.Amount * coupon.DiscountRate, 2, MidpointRounding.AwayFromZero));
                payable = total.Subtract(discount);
            }
        }

        var authorization = await paymentGateway.AuthorizeAsync(payable, cancellationToken);

        if (!authorization.Approved)
        {
            return CheckoutResult.Failed(authorization.DeclineReason ?? "Ödeme reddedildi.");
        }

        await paymentGateway.CaptureAsync(authorization.Reference!, payable, cancellationToken);

        return CheckoutResult.Success(authorization.Reference!, payable);
    }
}
