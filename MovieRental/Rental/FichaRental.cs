using MovieRental.Customer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace MovieRental.Rental
{
    public class FichaRental : RentalData
    {
        public FichaCustomer Customer { get; set; }
        public FichaRental()
            : this(0, 0, 0, string.Empty, string.Empty)
        { }

        public FichaRental(FichaRental r)
            : this(r.Id, r.DaysRented, r.MovieId, r.PaymentMethod, r.CustomerId)
        { }

        public FichaRental(int id, int daysRented, int movieId, string paymentMethod, string customerId)
            : base(id, daysRented, movieId, paymentMethod, customerId)
        {
           Customer = new FichaCustomer();
        }

        /// <summary>
        /// Expression para projection de RentalDataEF para FichaRental.
        /// Usa-se em queries LINQ to Entities para gerar SQL otimizado.
        /// Exemplo de uso: _dbContext.Rentals.Select(FichaRental.ProjectionExpression)
        /// </summary>
        public static Expression<Func<RentalDataEF, FichaRental>> ProjectionParcial =>
            x => new FichaRental
            (
                x.Id,
                x.DaysRented,
                x.MovieId,
                x.PaymentMethod,
                x.CustomerId
            );
    }
}
