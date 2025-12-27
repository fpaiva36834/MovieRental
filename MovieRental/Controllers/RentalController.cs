using Microsoft.AspNetCore.Mvc;
using MovieRental.DTOs;
using MovieRental.Rental;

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

        /// <summary>
        /// Obtém todos os alugueres da primeira página.
        /// </summary>
        /// <returns>Lista de alugueres da página 1</returns>
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var rentals = await _features.GetAllAsync(page: 1);
            return Ok(rentals);
        }

        /// <summary>
        /// Obtém todos os alugueres de uma página específica.
        /// </summary>
        /// <param name="page">Número da página</param>
        /// <returns>Lista paginada de alugueres</returns>
        [HttpGet("{page:int}")]
        public async Task<IActionResult> GetByPage(int page)
        {
            var rentals = await _features.GetAllAsync(page);
            return Ok(rentals);
        }

        /// <summary>
        /// Obtém todos os alugueres de um cliente pelo nome.
        /// </summary>
        /// <param name="customerName">Nome do cliente</param>
        /// <returns>Lista de alugueres do cliente</returns>
        [HttpGet("customer/{customerName}")]
        public async Task<IActionResult> GetByCustomerNameAsync(string customerName)
        {
            var rentals = await _features.GetRentalsByCustomerNameAsync(customerName);
            return Ok(rentals);
        }

        /// <summary>
        /// Cria um novo aluguer.
        /// </summary>
        /// <param name="request">Dados do aluguer a criar</param>
        /// <returns>Aluguer criado</returns>
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] RentalRequest request)
        {
            var result = await _features.SaveAsync(request);
            return Ok(result);
        }
    }
}
