using Microsoft.AspNetCore.Mvc;
using MovieRental.Movie;

namespace MovieRental.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class MovieController : ControllerBase
    {

        private readonly IMovieFeatures _features;

        public MovieController(IMovieFeatures features)
        {
            _features = features;
        }

        /// <summary>
        /// Obtém todos os filmes da primeira página.
        /// </summary>
        /// <returns>Lista de filmes da página 1</returns>
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var movies = await _features.GetAll(page: 1);
            return Ok(movies);
        }

        /// <summary>
        /// Obtém todos os filmes de uma página específica.
        /// </summary>
        /// <param name="page">Número da página</param>
        /// <returns>Lista paginada de filmes</returns>
        [HttpGet("{page:int}")]
        public async Task<IActionResult> GetByPage(int page)
        {
            if (page < 1)
            {
                return BadRequest("O número da página deve ser maior ou igual a 1.");
            }

            var movies = await _features.GetAll(page);
            return Ok(movies);
        }

        /// <summary>
        /// Cria um novo filme.
        /// </summary>
        /// <param name="movie">Dados do filme a criar</param>
        /// <returns>Filme criado</returns>
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] FichaMovie movie)
        {
            if (movie == null)
            {
                return BadRequest("Os dados do filme não podem estar vazios.");
            }

            var result = await _features.SaveAsync(movie);
            return Ok(result);
        }
    }
}
