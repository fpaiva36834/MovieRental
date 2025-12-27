using Microsoft.AspNetCore.Mvc;
using MovieRental.Customer;
using MovieRental.DTOs;
using MovieRental.Rental;

namespace MovieRental.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class CustomerController : ControllerBase
    {
        private readonly ICustomerFeatures _features;
        private readonly IRentalFeatures _rentalFeatures;

        public CustomerController(ICustomerFeatures features, IRentalFeatures rentalFeatures)
        {
            _features = features;
            _rentalFeatures = rentalFeatures;
        }

        /// <summary>
        /// Obtém todos os clientes da primeira página.
        /// </summary>
        /// <returns>Lista de clientes da página 1</returns>
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var customers = await _features.GetAll();
            return Ok(customers);
        }

        /// <summary>
        /// Obtém todos os clientes de uma página específica.
        /// </summary>
        /// <param name="page">Número da página</param>
        /// <returns>Lista paginada de clientes</returns>
        [HttpGet("{page:int}")]
        public async Task<IActionResult> GetByPage(int page)
        {
            var customers = await _features.GetAll(page);
            return Ok(customers);
        }

        /// <summary>
        /// Obtém um cliente pelo ID, incluindo os seus alugueres.
        /// </summary>
        /// <param name="id">ID do cliente</param>
        /// <returns>Dados do cliente com alugueres</returns>
        [HttpGet("id/{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var customer = await _features.GetByIdAsync(id);
            return Ok(customer);
        }

        /// <summary>
        /// Obtém os alugueres de um cliente pelo nome.
        /// </summary>
        /// <param name="customerName">Nome do cliente</param>
        /// <returns>Lista de alugueres do cliente</returns>
        [HttpGet("{customerName}/rentals")]
        public async Task<IActionResult> GetRentalsByCustomerName(string customerName)
        {
            var rentals = await _rentalFeatures.GetRentalsByCustomerNameAsync(customerName);
            return Ok(rentals);
        }

        /// <summary>
        /// Cria um novo cliente.
        /// </summary>
        /// <param name="request">Dados do cliente a criar</param>
        /// <returns>Cliente criado</returns>
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] CustomerRequest request)
        {
            var result = await _features.SaveAsync(request);
            return Ok(result);
        }
    }
}
