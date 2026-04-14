namespace LegacyRenewalApp;

public interface IPlanRepository
{
    SubscriptionPlan GetByCode(string code);
}