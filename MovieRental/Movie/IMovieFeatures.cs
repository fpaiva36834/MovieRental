namespace MovieRental.Movie;

public interface IMovieFeatures
{
	Task<FichaMovie> SaveAsync(FichaMovie movie);
	Task<IEnumerable<FichaMovie>> GetAll(int page = 1, int pageSize = 20);
}