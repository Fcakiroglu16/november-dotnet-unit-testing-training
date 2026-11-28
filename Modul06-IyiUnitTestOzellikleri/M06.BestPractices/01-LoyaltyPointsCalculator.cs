namespace M06.BestPractices;

public enum MemberTier { Standard = 0, Silver = 1, Gold = 2 }

public static class LoyaltyPointsCalculator
{
    public const decimal MinimumSpend = 100m;

    public const int MaximumPoints = 5_000;

    /// <summary>100 TL altı puan yok; her 10 TL 1 puan; Silver %25, Gold %50 bonus; kampanya günü 2 kat; en fazla 5000 puan.</summary>
    public static int Calculate(decimal amountSpent, MemberTier tier, bool isCampaignDay)
    {
        if (amountSpent < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(amountSpent), "Harcama negatif olamaz.");
        }

        if (amountSpent < MinimumSpend)
        {
            return 0;
        }

        var basePoints = (int)(amountSpent / 10m);

        var multiplier = tier switch
        {
            MemberTier.Gold => 1.50m,
            MemberTier.Silver => 1.25m,
            _ => 1.00m,
        };

        if (isCampaignDay)
        {
            multiplier *= 2m;
        }

        var points = (int)(basePoints * multiplier);

        return Math.Min(points, MaximumPoints);
    }
}
