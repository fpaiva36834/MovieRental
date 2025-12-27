using MovieRental.Movie;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MovieRental.Customer
{
    public class CustomerDataEF : CustomerData
    {
        public virtual ICollection<MovieRental.Rental.RentalDataEF> Rentals { get; set; }

        public CustomerDataEF()
            : base()
        { }

        public CustomerDataEF(CustomerData c)
            : base(c)
        { }
    }
}
