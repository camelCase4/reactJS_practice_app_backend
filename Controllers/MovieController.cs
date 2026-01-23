using Microsoft.AspNetCore.Mvc;
using System.Data;
using System.Data.SqlClient;
using MovieAPI.Models;
using Newtonsoft.Json;


namespace WebApplication1.Controllers
{
    [ApiController]
    [Route("api/movie")]
    public class MovieController : Controller
    {
        private readonly MovieService _movieService;

        // this is a dependency injection, controller depends on a service via a constructor call with a parameter (MovieService) — that’s the “dependency.”
        // You don’t create it manually — it’s injected automatically by ASP.NET Core because you registered it in Program.cs.
        // this will prevent the creation of a new instance of MovieService every time this controller is created.
        // technically we can do something like a var MovieServie _movieService = new MovieServie(); but that will create a new instance every time.
        public MovieController(MovieService movieService)
        {
            _movieService = movieService;
        }

        [HttpGet("getMovies")] // simpler syntax
        public IActionResult GetMovies()
        {
            var movies = _movieService.GetSavedMovies();
            return Ok(movies); // automatically serialized to JSON
        }

        [HttpPost("saveMovies")] // simpler syntax
        public IActionResult SaveMovies([FromBody] MovieDatabase movie)
        {
            // the [FromBody] MovieDatabase movie in the parameter is the one that will tell the payload to get the body, and deserialize it to a MovieDatabase object
            // if there are any errors from that deserialization, it will return a bad request hence the if condition below
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            _movieService.SaveMovie(movie);

            return Ok(new { message = "Movie saved successfully" });
        }

        [HttpDelete("deleteMovies")]

        public IActionResult DeleteMovies(int[] movieIds)
        {
            _movieService.DeleteMovie(movieIds);
            return Ok(new { message = "Movie deleted successfully" });
        }

        [HttpPut("updateMovies")]

        public IActionResult UpdateMovies([FromBody] MovieDatabase movie)
        {
            _movieService.UpdateMovie(movie);
            return Ok(new { message = "Movie updated successfully" });
        }
    }
}
