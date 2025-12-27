using MovieRental.Customer;
using MovieRental.Rental;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace MovieRental.Movie
{
    public class FichaMovie : MovieData
    {
        public IEnumerable<FichaRental> Rentals { get; private set; }

        public FichaMovie()
           : this(0, string.Empty, null)
            { }

        public FichaMovie(FichaMovie m)
            : this(m.Id, m.Title, m.Rentals)
        { }

        public FichaMovie(int id, string title, IEnumerable<FichaRental> rentals)
        : base(id, title)
        {
            Rentals = rentals?.ToList() ?? new List<FichaRental>();
        }

        public MovieDataEF ToEF()
        {
            return new MovieDataEF(this);
        }

        /// <summary>
        /// Expression para projection de RentalDataEF para FichaRental.
        /// Usa-se em queries LINQ to Entities para gerar SQL otimizado.
        /// Exemplo de uso: _dbContext.Rentals.Select(FichaRental.ProjectionExpression)
        /// </summary>
        public static Expression<Func<MovieDataEF, FichaMovie>> ProjectionParcial =>
            x => new FichaMovie
            (
                x.Id,
                x.Title,
                null
            );
    }
}
