using Microsoft.EntityFrameworkCore;
using MovieRental.Data;
using MovieRental.DTOs;
using MovieRental.PaymentProviders;

namespace MovieRental.Rental
{
	public class RentalFeatures : IRentalFeatures
	{
		private readonly MovieRentalDbContext _movieRentalDb;
		private readonly IPaymentProviderFactory _paymentFactory;

		public RentalFeatures(MovieRentalDbContext movieRentalDb,
		IPaymentProviderFactory paymentFactory)
		{
			_movieRentalDb = movieRentalDb;
			_paymentFactory = paymentFactory;
		}

		/// <summary>
		/// Cria um novo aluguer após validar os dados e processar o pagamento.
		/// </summary>
		/// <param name="request">Dados do aluguer.</param>
		/// <returns>Aluguer criado com preço total calculado.</returns>
		/// <exception cref="ArgumentException">Dados inválidos ou em falta.</exception>
		/// <exception cref="KeyNotFoundException">Filme ou cliente não existe.</exception>
		/// <exception cref="InvalidOperationException">Pagamento falhou.</exception>
		public async Task<RentalResponse> SaveAsync(RentalRequest request)
		{
			if (request == null)
			{
				throw new ArgumentException("Os dados do aluguer não podem estar vazios.");
			}

			if (request.MovieId < 1)
			{
				throw new ArgumentException("O ID do filme é obrigatório.");
			}

			if (request.CustomerId < 1)
			{
				throw new ArgumentException("O ID do cliente é obrigatório.");
			}

			if (request.DaysRented < 1)
			{
				throw new ArgumentException("O número de dias alugados deve ser maior ou igual a 1.");
			}

			if (string.IsNullOrWhiteSpace(request.PaymentMethod))
			{
				throw new ArgumentException("O método de pagamento é obrigatório.");
			}

			var movie = await _movieRentalDb.Movies
				.AsNoTracking()
				.FirstOrDefaultAsync(m => m.Id == request.MovieId);

			if (movie == null)
			{
				throw new KeyNotFoundException($"Filme com ID {request.MovieId} não encontrado.");
			}

			var customer = await _movieRentalDb.Customers
				.AsNoTracking()
				.FirstOrDefaultAsync(c => c.Id == request.CustomerId);

			if (customer == null)
			{
				throw new KeyNotFoundException($"Cliente com ID {request.CustomerId} não encontrado.");
			}

			double totalPrice = request.DaysRented * movie.PricePerDay;

			var paymentProvider = _paymentFactory.GetProvider(request.PaymentMethod);
			bool paymentSuccess = await paymentProvider.Pay(totalPrice);

			if (!paymentSuccess)
			{
				throw new InvalidOperationException(
					$"Pagamento falhou com o método: {request.PaymentMethod}");
			}

			var entidadeEF = new RentalDataEF
			{
				MovieId = request.MovieId,
				CustomerId = request.CustomerId,
				DaysRented = request.DaysRented,
				PaymentMethod = request.PaymentMethod
			};

			_movieRentalDb.Rentals.Add(entidadeEF);
			await _movieRentalDb.SaveChangesAsync();

			return new RentalResponse(
				entidadeEF.Id,
				entidadeEF.DaysRented,
				entidadeEF.PaymentMethod,
				totalPrice,
				new RentalMovieInfo(movie.Id, movie.Title, movie.PricePerDay),
				new RentalCustomerInfo(customer.Id, customer.Name)
			);
		}

		/// <summary>
		/// Devolve uma lista paginada de alugueres.
		/// </summary>
		/// <exception cref="ArgumentException">Página inválida.</exception>
		public async Task<IEnumerable<RentalResponse>> GetAllAsync(int page = 1, int pageSize = 20)
		{
			if (page < 1)
			{
				throw new ArgumentException("O número da página deve ser maior ou igual a 1.");
			}

			return await _movieRentalDb.Rentals
				.AsNoTracking()
				.OrderByDescending(r => r.Id)
				.Skip((page - 1) * pageSize)
				.Take(pageSize)
				.Select(r => new RentalResponse(
					r.Id,
					r.DaysRented,
					r.PaymentMethod,
					r.DaysRented * r.MovieData.PricePerDay,
					new RentalMovieInfo(r.MovieData.Id, r.MovieData.Title, r.MovieData.PricePerDay),
					new RentalCustomerInfo(r.CustomerData.Id, r.CustomerData.Name)
				))
				.ToListAsync();
		}

		/// <summary>
		/// Devolve os alugueres de um cliente pelo nome.
		/// </summary>
		/// <param name="customerName">Nome do cliente.</param>
		/// <exception cref="ArgumentException">Nome em falta.</exception>
		/// <exception cref="KeyNotFoundException">Cliente sem alugueres.</exception>
		public async Task<IEnumerable<RentalResponse>> GetRentalsByCustomerNameAsync(string customerName)
		{
			if (string.IsNullOrWhiteSpace(customerName))
			{
				throw new ArgumentException("O nome do cliente não pode estar vazio.");
			}

			var dados = await _movieRentalDb.Rentals
				.AsNoTracking()
				.Where(r => r.CustomerData.Name.ToLower() == customerName.ToLower())
				.Select(r => new RentalResponse(
					r.Id,
					r.DaysRented,
					r.PaymentMethod,
					r.DaysRented * r.MovieData.PricePerDay,
					new RentalMovieInfo(r.MovieData.Id, r.MovieData.Title, r.MovieData.PricePerDay),
					new RentalCustomerInfo(r.CustomerData.Id, r.CustomerData.Name)
				))
				.ToListAsync();

			if (!dados.Any())
			{
				throw new KeyNotFoundException($"Nenhum aluguer encontrado para o cliente: {customerName}");
			}

			return dados;
		}
	}
}
