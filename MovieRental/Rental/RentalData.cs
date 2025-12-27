using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MovieRental.Rental
{
	public class RentalData
	{
		[Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
		public int Id { get; set; }
		public int DaysRented { get; set; }
		public int MovieId { get; set; }
		public string PaymentMethod { get; set; }
		public string CustomerId { get; set; }

        public RentalData()
            : this (0, 0, 0, string.Empty, string.Empty)
        { }

        public RentalData(RentalData r)
            : this (r.Id, r.DaysRented, r.MovieId, r.PaymentMethod, r.CustomerId)
        { }

        public RentalData(int id, int daysRented, int movieId, string paymentMethod, string customerId)
        {
            Id = id;
            DaysRented = daysRented;
            MovieId = movieId;
            PaymentMethod = paymentMethod;
            CustomerId = customerId;
        }
    }
}
