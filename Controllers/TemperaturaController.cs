using ActividadUnidad1.Models;
using Microsoft.AspNetCore.Mvc;

namespace ActividadUnidad1.Controllers
{
    public class TemperaturaController : Controller
    {
        public IActionResult Index()
        {
            return View("Convertir",new Temperatura());
        }

        public IActionResult Convertir (double fahrenheit = 0)
        {
            var s = new Temperatura
            {
                Fahrenheit = fahrenheit,
                Celsius = (fahrenheit - 32) * 5.0 / 9.0
            };

            return View(s);
        }
    }
}
