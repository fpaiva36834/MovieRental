using MovieRental.DTOs;

namespace MovieRental.Movie;

public interface IMovieFeatures
{
	Task<MovieResponse> SaveAsync(MovieRequest request);
	Task<IEnumerable<MovieResponse>> GetAll(int page = 1, int pageSize = 20);
}
