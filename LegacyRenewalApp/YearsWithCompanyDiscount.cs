namespace LegacyRenewalApp;

public class YearsWithCompanyDiscount : IDiscountTypes
{
    public DiscountResult Calculate(Customer customer, SubscriptionPlan plan, int seatCount, bool useLoyaltyPoints,
        decimal baseAmount)
    {
        if (customer.YearsWithCompany >= 5)
        {
            return new DiscountResult { DiscountAmount = baseAmount * 0.07m, Notes = "- long-term loyalty discount; \n" };
        }
        else if (customer.YearsWithCompany >= 2)
        {
            return new DiscountResult { DiscountAmount = baseAmount * 0.03m, Notes = "- basic loyalty discount; \n" };
        }
        return new DiscountResult { DiscountAmount = 0, Notes = string.Empty };
    }
}