namespace LegacyRenewalApp;

public interface IDiscountTypes
{
    DiscountResult Calculate(Customer customer, SubscriptionPlan plan, int seatCount, bool useLoyaltyPoints, decimal baseAmount);
}
