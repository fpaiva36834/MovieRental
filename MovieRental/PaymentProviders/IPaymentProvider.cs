using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MovieRental.PaymentProviders
{
    public interface IPaymentProvider
    {
        string ProviderName { get; }
        Task<bool> Pay(double price);
    }
}
