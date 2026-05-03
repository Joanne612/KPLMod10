using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace TP_MODUL10_103022400114.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FilmController : ControllerBase
    {
        private static List<Film> _dataFilm = new List<Film>
        {
            new Film("Inception", "Christopher Nolan", "2010", "Sci-Fi", "9.0"),
            new Film("Interstellar", "Christopher Nolan", "2014", "Sci-Fi", "8.7"),
            new Film("Parasite", "Bong Joon-ho", "2019", "Thriller", "8.6")
        };

        [HttpGet]
        public IEnumerable<Film> Get()
        {
            return _dataFilm;
        }

        [HttpGet("{id}")]
        public ActionResult<Film> Get(int id)
        {
            int index = id - 1;

            if (index < 0 || index >= _dataFilm.Count)
                return NotFound();

            return _dataFilm[index];
        }

        [HttpPost]
        public void Post([FromBody] Film newFilm)
        {
            _dataFilm.Add(newFilm);
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            int index = id - 1;

            if (index < 0 || index >= _dataFilm.Count)
            {
                return NotFound("Film tidak ditemukan.");
            }

            _dataFilm.RemoveAt(index);
            return Ok();
        }
    }
}
