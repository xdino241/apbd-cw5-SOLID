namespace LegacyRenewalApp;

public class MemembershipDiscount : IDiscountTypes
{
    public DiscountResult Calculate(Customer customer, SubscriptionPlan plan, int seatCount, bool useLoyaltyPoints,
        decimal baseAmount)
    {
        if (customer.Segment == "Silver")
        {
            return new DiscountResult{DiscountAmount = baseAmount * 0.05m, Notes = " - silver discount; \n"};
        }
        else if (customer.Segment == "Gold")
        {
            return new DiscountResult{DiscountAmount = baseAmount * 0.10m, Notes = " - gold discount; \n"};
        }
        else if (customer.Segment == "Platinum")
        {
            return new DiscountResult{DiscountAmount = baseAmount * 0.15m, Notes = " - platinum discount; \n"};
        }
        else if (customer.Segment == "Education" && plan.IsEducationEligible)
        {
            return new DiscountResult{DiscountAmount = baseAmount * 0.20m, Notes = " - education discount; \n"};
        }
        return new DiscountResult{DiscountAmount = 0m, Notes = string.Empty};
    }
}