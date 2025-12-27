using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MovieRental.Movie
{
    public class MovieDataEF : MovieData
    {
        public virtual ICollection<MovieRental.Rental.RentalDataEF> Rentals { get; set; }

        public MovieDataEF()
            : base()
        { }

        public MovieDataEF(MovieData m)
            : base(m)
        { }
    }
}
