using MovieRental.DTOs;

namespace MovieRental.Customer;

public interface ICustomerFeatures
{
	Task<CustomerResponse> SaveAsync(CustomerRequest request);
	Task<IEnumerable<CustomerResponse>> GetAll(int page = 1, int pageSize = 20);
	Task<CustomerDetailResponse> GetByIdAsync(int id);
}
