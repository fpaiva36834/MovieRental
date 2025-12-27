using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MovieRental.Movie
{
	public class MovieData
	{
		[Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
		public int Id { get; set; }
		public string Title { get; set; }
        public double PricePerDay { get; set; }

        public MovieData()
            : this(0, string.Empty, 0)
        { }

        public MovieData(MovieData m)
            : this(m.Id, m.Title, m.PricePerDay)
        { }

        public MovieData(int id, string title, double pricePerDay)
        {
            Id = id;
            Title = title;
            PricePerDay = pricePerDay;
        }
    }
}
