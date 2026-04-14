namespace LegacyRenewalApp;

public interface ICreateInvoice
{
    RenewalInvoice Create(
        int customerId,
        Customer customer,
        string planCode,
        string paymentMethod,
        int seatCount,
        decimal baseAmount,
        decimal discountAmount,
        decimal supportFee,
        decimal paymentFee,
        decimal taxAmount,
        decimal finalAmount,
        string notes);
}