using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MovieRental.PaymentProviders
{
    public interface IPaymentProviderFactory
    {
        IPaymentProvider GetProvider(string paymentMethod);
    }

    public class PaymentProviderFactory : IPaymentProviderFactory
    {
        private readonly IEnumerable<IPaymentProvider> _providers;

        public PaymentProviderFactory(IEnumerable<IPaymentProvider> providers)
        {
            _providers = providers;
        }

        public IPaymentProvider GetProvider(string paymentMethod)
        {
            var provider = _providers.FirstOrDefault(p =>
                p.ProviderName.Equals(paymentMethod, StringComparison.OrdinalIgnoreCase));

            if (provider == null)
            {
                throw new ArgumentException($"Payment provider '{paymentMethod}' não suportado");
            }

            return provider;
        }
    }
}
