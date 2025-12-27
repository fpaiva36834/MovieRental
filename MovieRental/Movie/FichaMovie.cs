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
           : this(0, string.Empty,0, null)
            { }

        public FichaMovie(FichaMovie m)
            : this(m.Id, m.Title, m.PricePerDay, m.Rentals)
        { }

        public FichaMovie(int id, string title, double pricePerDay, IEnumerable<FichaRental> rentals)
        : base(id, title, pricePerDay)
        {
            Rentals = rentals?.ToList() ?? new List<FichaRental>();
        }

        public MovieDataEF ToEF()
        {
            return new MovieDataEF(this);
        }

        /// <summary>
        /// Expression para projection de MovieDataEF para FichaMovie.
        /// Usa-se em queries LINQ to Entities para gerar SQL otimizado.
        /// Exemplo de uso: _dbContext.Movies.Select(FichaMovie.Projection)
        /// </summary>
        public static Expression<Func<MovieDataEF, FichaMovie>> Projection =>
            x => new FichaMovie
            (
                x.Id,
                x.Title,
                x.PricePerDay,
                null
            );

        /// <summary>
        /// Função para usar em projections aninhadas (dentro de outras Expressions).
        /// Exemplo: new FichaRental(..., FichaMovie.FromEF(x.MovieData), ...)
        /// </summary>
        public static FichaMovie FromEF(MovieDataEF x) =>
            new FichaMovie(x.Id, x.Title, x.PricePerDay, null);
    }
}
