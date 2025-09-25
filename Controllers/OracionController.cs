using ActividadUnidad1.Models;
using Microsoft.AspNetCore.Mvc;

namespace ActividadUnidad1.Controllers
{
    public class OracionController : Controller
    {
        public IActionResult Index()
        {
            return View("ContarVocales", new Oracion());
        }
        [HttpGet]
        public IActionResult ContarVocales(string frase ="")
        {
            var v = new Oracion { Frase = frase ?? "" };
            var vocales = "aeiou";
            v.TotalVocales = v.Frase.ToLowerInvariant().Count(c => vocales.Contains(c));
            return View(v);

        }
    }
}
