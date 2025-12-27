using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MovieRental.Rental
{
    public class RentalDataEF : RentalData
    {
        [ForeignKey(nameof(MovieId))]
        public virtual Movie.MovieDataEF MovieData { get; set; }
        [ForeignKey(nameof(CustomerId))]
        public virtual Customer.CustomerDataEF CustomerData { get; set; }

        public RentalDataEF()
            : base()
        { }

        public RentalDataEF(RentalData r)
            : base(r)
        { }
    }
}
