using System.Collections.Generic;

namespace LegacyRenewalApp;

public class CalculateDiscount: ICalculateDiscount
{
    private List<IDiscountTypes> _results;

    public CalculateDiscount()
    {
        _results = new List<IDiscountTypes>();
        _results.Add(new MemembershipDiscount());
        _results.Add(new YearsWithCompanyDiscount());
        _results.Add(new LoyalityPointsDiscount());
        _results.Add(new SeatCountDiscount());
    }

    public DiscountResult CalculateTotalDiscount(Customer customer,SubscriptionPlan plan, int seatCount, bool useLoyaltyPoints,
        decimal baseAmount)
    {
        decimal totalDiscount = 0m;
        string totalNotes = string.Empty;

        foreach (var rule in _results)
        {
            var result = rule.Calculate(customer, plan, seatCount, useLoyaltyPoints, baseAmount);
            totalDiscount += result.DiscountAmount;
            totalNotes += result.Notes;
        }

        return new DiscountResult { DiscountAmount = totalDiscount, Notes = totalNotes };
    }
}