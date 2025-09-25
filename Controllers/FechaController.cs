using Microsoft.AspNetCore.Mvc;
using System.Globalization;

namespace ActividadUnidad1.Controllers
{
    public class FechaController : Controller
    {
        public IActionResult Index()
        {
            return View("DiaSemana");
        }

        [HttpGet]
        public IActionResult DiaSemana(DateTime? fecha)
        {
            if (fecha != null)
            {
                var dia = fecha.Value.ToString("dddd", new CultureInfo("es-ES"));
                ViewBag.Fecha = fecha.Value.ToString("yyyy-MM-dd");
                ViewBag.Dia = char.ToUpper(dia[0]) + dia[1..];
            }
            return View(); 

        }
    }
}
