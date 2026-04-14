using System;

namespace LegacyRenewalApp
{
    public class SubscriptionRenewalService
    
    {
        private IRenewalValidate _renewalValidate;
        private ICustomerRepository _customerRepository;
        private IPlanRepository _planRepository;
        private ICalculateDiscount _calculateDiscount;
        private ISupportFee _supportFeeCalculator;
        private IPaymentFee _paymentFeeCalculator;
        private ITaxCalc _taxCalc;
        private IBillingGatewayEmail _renewalEmail;
        private ICreateInvoice _invoice;

        public SubscriptionRenewalService()
            : this(new RenewalValidate(), 
                new CustomerRepository(), 
                new SubscriptionPlanRepository(),  
                new CalculateDiscount(), 
                new SupportFeeCalculator(), 
                new PaymentFeeCalculator(), 
                new TaxCalculator(), 
                new BillingGatewayEmailSender(), 
                new CreateInvoice())
        {
        }
        public SubscriptionRenewalService(
            IRenewalValidate inputValidator,
            ICustomerRepository customerRepository,
            IPlanRepository planRepository,
            ICalculateDiscount calculateDiscount,
            ISupportFee supportFeeCalculator,
            IPaymentFee paymentFeeCalculator,
            ITaxCalc taxCalc,
            IBillingGatewayEmail renewalEmail,
            ICreateInvoice createInvoice)
        {
            _renewalValidate = inputValidator;
            _customerRepository = customerRepository;
            _planRepository = planRepository;
            _calculateDiscount = calculateDiscount;
            _supportFeeCalculator = supportFeeCalculator;
            _paymentFeeCalculator = paymentFeeCalculator;
            _taxCalc =  taxCalc;
            _renewalEmail = renewalEmail;
            _invoice = createInvoice;
        }

        public RenewalInvoice CreateRenewalInvoice(
            int customerId,
            string planCode,
            int seatCount,
            string paymentMethod,
            bool includePremiumSupport,
            bool useLoyaltyPoints)
        {
            _renewalValidate.Validate(customerId, planCode, seatCount, paymentMethod);
            string normalizedPlanCode = planCode.Trim().ToUpperInvariant();
            string normalizedPaymentMethod = paymentMethod.Trim().ToUpperInvariant();
            var customer = _customerRepository.GetById(customerId);
            var plan = _planRepository.GetByCode(normalizedPlanCode);
            if (!customer.IsActive)
            {
                throw new InvalidOperationException("Inactive customers cannot renew subscriptions");
            }
            
            decimal baseAmount = (plan.MonthlyPricePerSeat * seatCount * 12m) + plan.SetupFee;
            var discountResult = _calculateDiscount.CalculateTotalDiscount(customer, plan, seatCount, useLoyaltyPoints, baseAmount);
            decimal discountAmount = discountResult.DiscountAmount;
            string notes = discountResult.Notes;
            decimal subtotalAfterDiscount = baseAmount - discountAmount;
            if (subtotalAfterDiscount < 300m)
            {
                subtotalAfterDiscount = 300m;
                notes += "minimum discounted subtotal applied; ";
            }
            var supportResult = _supportFeeCalculator.Calculate(includePremiumSupport, normalizedPlanCode);
            decimal supportFee = supportResult.FeeAmount;
            notes += supportResult.Notes;
            
            decimal amountForPaymentCalculation = subtotalAfterDiscount + supportFee;
            var paymentResult = _paymentFeeCalculator.Calculate(normalizedPaymentMethod, amountForPaymentCalculation);
            decimal paymentFee = paymentResult.FeeAmount;
            notes += paymentResult.Notes;
            
            decimal taxRate = _taxCalc.CalculateRate(customer.Country);
            decimal taxBase = subtotalAfterDiscount + supportFee + paymentFee;
            decimal taxAmount = taxBase * taxRate;
            decimal finalAmount = taxBase + taxAmount;

            if (finalAmount < 500m)
            {
                finalAmount = 500m;
                notes += "minimum invoice amount applied; ";
            }

            var invoice = _invoice.Create(
                customerId, 
                customer, 
                normalizedPlanCode, 
                normalizedPaymentMethod, 
                seatCount, 
                baseAmount, 
                discountAmount, 
                supportFee, 
                paymentFee, 
                taxAmount, 
                finalAmount, 
                notes
            );

            _renewalEmail.Save(invoice);

            if (!string.IsNullOrWhiteSpace(customer.Email))
            {
                string subject = "Subscription renewal invoice";
                string body =
                    $"Hello {customer.FullName}, your renewal for plan {normalizedPlanCode} " +
                    $"has been prepared. Final amount: {invoice.FinalAmount:F2}.";

                _renewalEmail.SendEmail(customer.Email, subject,  subject);
            }

            return invoice;
        }
    }
}
