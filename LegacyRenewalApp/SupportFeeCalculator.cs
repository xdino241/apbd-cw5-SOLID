namespace LegacyRenewalApp;

public class SupportFeeCalculator : ISupportFee
{
    public FeeResult Calculate(bool includePremiumSupport, string normalizedPlanCode)
    {
        decimal supportFee = 0;
        if (includePremiumSupport)
        {
            if (normalizedPlanCode == "START")
            {
                supportFee = 200m;
            }
            else if (normalizedPlanCode == "PRO")
            {
                supportFee = 400m;
            }
            else if (normalizedPlanCode == "ENTERPRISE")
            {
                supportFee = 700m;
            }

            return new FeeResult{FeeAmount = supportFee , Notes = "- premium support included; \n"};
        }
        return new FeeResult{FeeAmount =  supportFee, Notes = string.Empty};
    }
}