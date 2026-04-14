namespace LegacyRenewalApp;

public interface IPaymentFee
{
    FeeResult Calculate(string normalizedPaymentMethod, decimal currentTotalAmount);
}