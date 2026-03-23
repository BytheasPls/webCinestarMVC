using Microsoft.AspNetCore.Mvc;

namespace webCinestar.Controllers
{
    public class PeliculaController : Controller
    {
        private readonly ILogger<PeliculaController> _logger;
        private readonly dao.daoPelicula _daoPelicula;

        public PeliculaController(ILogger<PeliculaController> logger, IConfiguration configuration)
        {
            _logger = _logger;
            _daoPelicula = new dao.daoPelicula(configuration);
        }


        public IActionResult verPeliculas( int id)
        {
            return View(_daoPelicula.getVerPeliculas(id));
        }

        public IActionResult verPelicula(int idPelicula)
        {
            var oPelicula = _daoPelicula.getVerPelicula(idPelicula);
            ViewBag.Pelicula = oPelicula;
            return View();
        }
    }
}
