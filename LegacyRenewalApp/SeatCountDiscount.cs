namespace LegacyRenewalApp;

public class SeatCountDiscount : IDiscountTypes
{
    public DiscountResult Calculate(Customer customer, SubscriptionPlan plan, int seatCount, bool useLoyaltyPoints,
        decimal baseAmount)
    {
        if (seatCount >= 50)
        {
            return new DiscountResult{DiscountAmount =  baseAmount * 0.12m, Notes = "- large team discount; \n"};
        }
        else if (seatCount >= 20)
        {
            return new DiscountResult{DiscountAmount = baseAmount * 0.08m, Notes = "- medium team discount; \n"};
        }
        else if (seatCount >= 10)
        {
            return new DiscountResult { DiscountAmount = baseAmount * 0.04m, Notes = "- small team discount; \n" };
        }
        return new DiscountResult{DiscountAmount = 0, Notes = string.Empty};
    }
}