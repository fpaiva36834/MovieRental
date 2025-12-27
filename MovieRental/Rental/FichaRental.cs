using MovieRental.Customer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Linq.Expressions;
using System.Threading.Tasks;
using MovieRental.Movie;

namespace MovieRental.Rental
{
    public class FichaRental : RentalData
    {
        public FichaCustomer CustomerData { get; set; }
        public FichaMovie MovieData { get; set; }

        public FichaRental()
            : this(0, 0, 0, string.Empty, 0, null, null)
        { }

        public FichaRental(FichaRental r)
            : this(r.Id, r.DaysRented, r.MovieId, r.PaymentMethod, r.CustomerId, r.CustomerData, r.MovieData)
        { }

        public FichaRental(int id, int daysRented, int movieId, string paymentMethod, int customerId)
            : this(id, daysRented, movieId, paymentMethod, customerId, null, null)
        { }

        public FichaRental(int id, int daysRented, int movieId, string paymentMethod, int customerId,
            FichaCustomer customerData, FichaMovie movieData)
            : base(id, daysRented, movieId, paymentMethod, customerId)
        {
            CustomerData = customerData ?? new FichaCustomer();
            MovieData = movieData ?? new FichaMovie();
        }

        public RentalDataEF ToEF()
        {
            return new RentalDataEF(this);
        }

        /// <summary>
        /// Expression para projection de RentalDataEF para FichaRental.
        /// Usa-se em queries LINQ to Entities para gerar SQL otimizado.
        /// Inclui os dados do Customer e Movie relacionados.
        /// Exemplo de uso: _dbContext.Rentals.Select(FichaRental.Projection)
        /// </summary>
        public static Expression<Func<RentalDataEF, FichaRental>> Projection =>
            x => new FichaRental
            (
                x.Id,
                x.DaysRented,
                x.MovieId,
                x.PaymentMethod,
                x.CustomerId,
                FichaCustomer.FromEF(x.CustomerData),
                FichaMovie.FromEF(x.MovieData)
            );
    }
}
