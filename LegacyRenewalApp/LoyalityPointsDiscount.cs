namespace LegacyRenewalApp;

public class LoyalityPointsDiscount : IDiscountTypes
{
    public DiscountResult Calculate(Customer customer, SubscriptionPlan plan, int seatCount, bool useLoyaltyPoints,
        decimal baseAmount)
    {
        if (useLoyaltyPoints && customer.LoyaltyPoints > 0)
        {
            int pointsToUse = customer.LoyaltyPoints > 200 ? 200 : customer.LoyaltyPoints;
            return new DiscountResult { DiscountAmount = pointsToUse, Notes = $"- loyalty points used: {pointsToUse}\n" };
        }
        return  new DiscountResult { DiscountAmount = 0m, Notes = string.Empty };
    }
}