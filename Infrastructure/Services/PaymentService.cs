namespace ProIdentity.Infrastructure.Services
{
    public class PaymentService
    {
        public async Task<bool> ProcessPayment(decimal amount)
        {
            // Integrate Razorpay / Stripe later
            return await Task.FromResult(true);
        }
    }
}
