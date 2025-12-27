using Microsoft.EntityFrameworkCore;
using MovieRental.Data;
using MovieRental.DTOs;

namespace MovieRental.Movie
{
	public class MovieFeatures : IMovieFeatures
	{
		private readonly MovieRentalDbContext _movieRentalDb;
		public MovieFeatures(MovieRentalDbContext movieRentalDb)
		{
			_movieRentalDb = movieRentalDb;
		}

		/// <summary>
		/// Guarda um novo filme na base de dados.
		/// </summary>
		/// <param name="request">Dados do filme a guardar.</param>
		/// <returns>Filme criado com o ID gerado.</returns>
		/// <exception cref="ArgumentException">Dados inválidos ou em falta.</exception>
		public async Task<MovieResponse> SaveAsync(MovieRequest request)
		{
			if (request == null)
			{
				throw new ArgumentException("Os dados do filme não podem estar vazios.");
			}

			if (string.IsNullOrWhiteSpace(request.Title))
			{
				throw new ArgumentException("O título do filme é obrigatório.");
			}

			if (request.PricePerDay <= 0)
			{
				throw new ArgumentException("O preço por dia deve ser maior que zero.");
			}

			var entidadeEF = new MovieDataEF
			{
				Title = request.Title,
				PricePerDay = request.PricePerDay
			};

			_movieRentalDb.Movies.Add(entidadeEF);
			await _movieRentalDb.SaveChangesAsync();

			return new MovieResponse(entidadeEF.Id, entidadeEF.Title, entidadeEF.PricePerDay);
		}

		/// <summary>
		/// Devolve uma lista paginada de filmes ordenados por título.
		/// Ver ProblemasMovieFeatures.md para detalhes das otimizações aplicadas.
		/// </summary>
		/// <exception cref="ArgumentException">Página inválida.</exception>
		public async Task<IEnumerable<MovieResponse>> GetAll(int page = 1, int pageSize = 20)
		{
			if (page < 1)
			{
				throw new ArgumentException("O número da página deve ser maior ou igual a 1.");
			}

			return await _movieRentalDb.Movies
				.AsNoTracking()
				.OrderBy(m => m.Title)
				.Skip((page - 1) * pageSize)
				.Take(pageSize)
				.Select(m => new MovieResponse(m.Id, m.Title, m.PricePerDay))
				.ToListAsync();
		}
	}
}
