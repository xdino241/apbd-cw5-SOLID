namespace LegacyRenewalApp;

public interface IRenewalValidate
{
    void Validate(int customerId, string planCode, int seatCount, string paymentMethod);
}