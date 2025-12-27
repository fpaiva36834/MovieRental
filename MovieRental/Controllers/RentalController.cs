using Microsoft.AspNetCore.Mvc;
using MovieRental.Movie;
using MovieRental.Rental;
using System.Threading.Tasks;

namespace MovieRental.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class RentalController : ControllerBase
    {

        private readonly IRentalFeatures _features;

        public RentalController(IRentalFeatures features)
        {
            _features = features;
        }


        [HttpPost]
        public async Task<IActionResult> Post([FromBody] Rental.RentalData rental)
        {
	        return Ok(await _features.SaveAsync(rental));
        }

        [HttpGet("customer/{customerName}")]
        public async Task<IActionResult> GetByCustomerNameAsync(string customerName)
        {
            if(string.IsNullOrWhiteSpace(customerName))
            {
                return BadRequest("O nome do cliente não pode estar vazio.");
            }

            var rentals = await _features.GetRentalsByCustomerNameAsync(customerName);

            if (!rentals.Any())
            {
                return NotFound($"Nenhum aluguer encontrado para o cliente: {customerName}");
            }

            return Ok(rentals);
        }

    }
}
