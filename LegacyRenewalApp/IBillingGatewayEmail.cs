namespace LegacyRenewalApp;

public interface IBillingGatewayEmail
{
    void Save(RenewalInvoice invoice);
    void SendEmail(string to, string subject, string body);
}