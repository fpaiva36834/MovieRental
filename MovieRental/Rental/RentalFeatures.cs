using Microsoft.EntityFrameworkCore;
using MovieRental.Data;
using System.Drawing;

namespace MovieRental.Rental
{
	public class RentalFeatures : IRentalFeatures
	{
		private readonly MovieRentalDbContext _movieRentalDb;
		public RentalFeatures(MovieRentalDbContext movieRentalDb)
		{
			_movieRentalDb = movieRentalDb;
		}

        /// <summary>
        /// Registo de um novo aluguer.
        /// </summary>
        /// <param name="rental">Ficha do aluguer a registar.</param>
        /// <returns></returns>
        public async Task<Rental> SaveAsync(Rental rental)
		{
            // O AddAsync só é necessário quando existem geradores de valor assíncronos
            _movieRentalDb.Rentals.Add(rental); // Add síncrono é suficiente
            await _movieRentalDb.SaveChangesAsync();
			return rental;
		}

        /// <summary>
        /// Obtenção de todos os alugueres de um cliente pelo nome.
        /// </summary>
        /// <param name="customerName">Nome do cliente.</param>
        /// <returns></returns>
        public async Task<IEnumerable<Rental>> GetRentalsByCustomerNameAsync(string customerName)
		{
			var dados = await _movieRentalDb.Rentals
                .Include(x => x.Movie)
                .Where(x => string.Equals(x.CustomerName, customerName, StringComparison.OrdinalIgnoreCase))
				.ToListAsync();

			return dados;
        }
	}
}
