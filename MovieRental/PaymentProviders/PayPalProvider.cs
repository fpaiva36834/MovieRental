namespace MovieRental.PaymentProviders
{
    public class PayPalProvider : IPaymentProvider
    {
        public string ProviderName => "PayPal";

        public Task<bool> Pay(double price)
        {
            // Implementação real aqui
            return Task.FromResult(true);
        }
    }
}
