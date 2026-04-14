namespace LegacyRenewalApp;

public class BillingGatewayEmailSender : IBillingGatewayEmail
{
    public void Save(RenewalInvoice invoice)
    {
        LegacyBillingGateway.SaveInvoice(invoice);
    }

    public void SendEmail(string to, string subject, string body)
    {
        LegacyBillingGateway.SendEmail(to, subject, body);
    }
}