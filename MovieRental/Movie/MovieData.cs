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

        public MovieData()
            : this(0, string.Empty)
        { }

        public MovieData(MovieData m)
            : this(m.Id, m.Title)
        { }

        public MovieData(int id, string title)
        {
            Id = id;
            Title = title;
        }
    }
}
