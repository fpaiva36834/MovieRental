using Microsoft.EntityFrameworkCore;
using MovieRental.Data;
using MovieRental.DTOs;

namespace MovieRental.Customer
{
	public class CustomerFeatures : ICustomerFeatures
	{
		private readonly MovieRentalDbContext _movieRentalDb;

		public CustomerFeatures(MovieRentalDbContext movieRentalDb)
		{
			_movieRentalDb = movieRentalDb;
		}

		/// <summary>
		/// Guarda um novo cliente na base de dados.
		/// </summary>
		/// <param name="request">Dados do cliente.</param>
		/// <returns>Cliente criado (apenas Id e Nome).</returns>
		/// <exception cref="ArgumentException">Dados inválidos ou em falta.</exception>
		public async Task<CustomerResponse> SaveAsync(CustomerRequest request)
		{
			if (request == null)
			{
				throw new ArgumentException("Os dados do cliente não podem estar vazios.");
			}

			if (string.IsNullOrWhiteSpace(request.Name))
			{
				throw new ArgumentException("O nome do cliente é obrigatório.");
			}

			var entidadeEF = new CustomerDataEF
			{
				Name = request.Name,
				Email = request.Email,
				Phone = request.Phone
			};

			_movieRentalDb.Customers.Add(entidadeEF);
			await _movieRentalDb.SaveChangesAsync();

			return new CustomerResponse(entidadeEF.Id, entidadeEF.Name);
		}

		/// <summary>
		/// Devolve uma lista paginada de clientes (apenas Id e Nome).
		/// </summary>
		/// <exception cref="ArgumentException">Página inválida.</exception>
		public async Task<IEnumerable<CustomerResponse>> GetAll(int page = 1, int pageSize = 20)
		{
			if (page < 1)
			{
				throw new ArgumentException("O número da página deve ser maior ou igual a 1.");
			}

			return await _movieRentalDb.Customers
				.AsNoTracking()
				.OrderBy(c => c.Name)
				.Skip((page - 1) * pageSize)
				.Take(pageSize)
				.Select(c => new CustomerResponse(c.Id, c.Name))
				.ToListAsync();
		}

		/// <summary>
		/// Devolve os dados completos de um cliente e os seus alugueres.
		/// </summary>
		/// <param name="id">ID do cliente.</param>
		/// <exception cref="ArgumentException">ID inválido.</exception>
		/// <exception cref="KeyNotFoundException">Cliente não encontrado.</exception>
		public async Task<CustomerDetailResponse> GetByIdAsync(int id)
		{
			if (id < 1)
			{
				throw new ArgumentException("O ID do cliente é obrigatório.");
			}

			var customer = await _movieRentalDb.Customers
				.AsNoTracking()
				.Where(c => c.Id == id)
				.Select(c => new
				{
					c.Id,
					c.Name,
					c.Email,
					c.Phone,
					Rentals = c.Rentals.Select(r => new CustomerRentalInfo(
						r.Id,
						r.MovieData.Title,
						r.DaysRented,
						r.DaysRented * r.MovieData.PricePerDay
					)).ToList()
				})
				.FirstOrDefaultAsync();

			if (customer == null)
			{
				throw new KeyNotFoundException($"Cliente com ID {id} não encontrado.");
			}

			return new CustomerDetailResponse(
				customer.Id,
				customer.Name,
				customer.Email,
				customer.Phone,
				customer.Rentals
			);
		}
	}
}
