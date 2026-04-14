using System;

namespace LegacyRenewalApp;

public class PaymentFeeCalculator : IPaymentFee
{
    public FeeResult Calculate(string normalizedPaymentMethod, decimal currentTotalAmount)
    {
        if (normalizedPaymentMethod == "CARD")
        {
            return new FeeResult { FeeAmount = currentTotalAmount * 0.02m, Notes = "- card payment fee; \n" };
        }
        
        if (normalizedPaymentMethod == "BANK_TRANSFER")
        {
            return new FeeResult { FeeAmount = currentTotalAmount * 0.01m, Notes = "- bank transfer fee; \n" };
        }
        
        if (normalizedPaymentMethod == "PAYPAL")
        {
            return new FeeResult { FeeAmount = currentTotalAmount * 0.035m, Notes = "- paypal fee; \n" };
        }
        
        if (normalizedPaymentMethod == "INVOICE")
        {
            return new FeeResult { FeeAmount = 0m, Notes = "- invoice payment; \n" };
        }
        throw new ArgumentException("Invalid payment method");
    }
}