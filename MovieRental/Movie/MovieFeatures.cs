using Microsoft.EntityFrameworkCore;
using MovieRental.Data;

namespace MovieRental.Movie
{
	public class MovieFeatures : IMovieFeatures
	{
		private readonly MovieRentalDbContext _movieRentalDb;
		public MovieFeatures(MovieRentalDbContext movieRentalDb)
		{
			_movieRentalDb = movieRentalDb;
		}
		
		public async Task<FichaMovie> SaveAsync(FichaMovie movie)
		{
			var entidadeEF = movie.ToEF();

            _movieRentalDb.Movies.Add(entidadeEF);
			await _movieRentalDb.SaveChangesAsync();
			return movie;
		}
        /// <summary>
        /// Obtenção de todos os filmes com paginação.
        /// Usa a projection definida em FichaMovie.ProjectionParcial para otimizar a query.
        /// </summary>
        public async Task<IEnumerable<FichaMovie>> GetAll(int page = 1, int pageSize = 20)
        {
            return await _movieRentalDb.Movies
                .AsNoTracking()                      // Não faz tracking (performance)
                .OrderBy(m => m.Title)               // Ordenação consistente
                .Skip((page - 1) * pageSize)         // Paginação
                .Take(pageSize)
                .Select(FichaMovie.ProjectionParcial) // Usa a projection definida em FichaMovie
                .ToListAsync();                      // Assíncrono
        }
    }
}
