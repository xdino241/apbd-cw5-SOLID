namespace LegacyRenewalApp;

public interface ISupportFee
{
    FeeResult Calculate(bool includePremiumSupport, string normalizedPlanCode);
}