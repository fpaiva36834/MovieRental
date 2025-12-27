namespace MovieRental.Rental;

public interface IRentalFeatures
{
	Task<RentalData> SaveAsync(RentalData rental);
	Task<IEnumerable<RentalData>> GetRentalsByCustomerNameAsync(string customerName);
}