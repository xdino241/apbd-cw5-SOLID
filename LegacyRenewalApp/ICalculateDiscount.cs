namespace LegacyRenewalApp;

public interface ICalculateDiscount
{
    public DiscountResult CalculateTotalDiscount(Customer customer, SubscriptionPlan plan, int seatCount,
        bool useLoyaltyPoints, decimal baseAmount);
}