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
        public async Task<RentalData> SaveAsync(RentalData rental)
		{
			// Converte RentalData para RentalDataEF para persistência
			var rentalEF = new RentalDataEF
			{
				DaysRented = rental.DaysRented,
				MovieId = rental.MovieId,
				PaymentMethod = rental.PaymentMethod,
				CustomerId = rental.CustomerId
			};

            _movieRentalDb.Rentals.Add(rentalEF);
            await _movieRentalDb.SaveChangesAsync();

			// Retorna como RentalData
			return new RentalData(rentalEF);
		}

        /// <summary>
        /// Obtenção de todos os alugueres de um cliente pelo nome.
        /// Usa projection para otimizar a query, carregando apenas os dados necessários.
        /// </summary>
        /// <param name="customerName">Nome do cliente.</param>
        /// <returns></returns>
        public async Task<IEnumerable<RentalData>> GetRentalsByCustomerNameAsync(string customerName)
		{
			// Usa projection para carregar apenas os dados necessários
			// Evita carregar toda a entidade EF com suas navegações
			var dados = await _movieRentalDb.Rentals
                .Where(x => x.CustomerData.Name.ToLower() == customerName.ToLower())
				.Select(x => new RentalData
				{
					Id = x.Id,
					DaysRented = x.DaysRented,
					MovieId = x.MovieId,
					PaymentMethod = x.PaymentMethod,
					CustomerId = x.CustomerId
				})
				.ToListAsync();

			return dados;
        }
	}
}
