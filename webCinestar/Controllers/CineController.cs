using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using webCinestar.Models;

namespace webCinestar.Controllers
{
    public class CineController : Controller
    {
        private readonly ILogger<CineController> _logger;
        private readonly dao.daoCine _daoCine;

        public CineController(ILogger<CineController> logger, IConfiguration configuration)
        {
            _logger = logger;
            _daoCine = new dao.daoCine(configuration);  
        }

        //Obtenemos las peliculas
        public IActionResult Inicio() 
        {
            return View();
        }

        public IActionResult verCines()
        {
            return View(_daoCine.getVerCines());
        }

        public IActionResult verCine(int idCine)
        {

            var Cine = _daoCine.getCine(idCine);
            ViewBag.lstCineTarifas = _daoCine.getCineTarifas(idCine);
            ViewBag.lstCinePeliculas = _daoCine.getCinePeliculas(idCine);
            Debug.WriteLine(idCine);
            return View(Cine);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
