namespace MovieRental.PaymentProviders
{
    public class MbWayProvider : IPaymentProvider
    {
        public string ProviderName => "MBWay";

        public Task<bool> Pay(double price)
        {
            // Implementação real aqui
            return Task.FromResult(true);
        }
    }
}
