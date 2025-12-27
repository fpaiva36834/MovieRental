using MovieRental.DTOs;

namespace MovieRental.Rental;

public interface IRentalFeatures
{
	Task<RentalResponse> SaveAsync(RentalRequest request);
	Task<IEnumerable<RentalResponse>> GetAllAsync(int page = 1, int pageSize = 20);
	Task<IEnumerable<RentalResponse>> GetRentalsByCustomerNameAsync(string customerName);
}
