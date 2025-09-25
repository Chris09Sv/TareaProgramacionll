using Microsoft.AspNetCore.Mvc;
using System.Text.RegularExpressions;

namespace ActividadUnidad1.Controllers
{
    public class SeguridadController : Controller
    {
        public IActionResult Index()
        {
            return View("ClaveFuerte");
        }
        [HttpGet]
        public IActionResult ClaveFuerte(string clave = "")
        {
            ViewBag.Clave = clave;
            ViewBag.Segura = !string.IsNullOrEmpty(clave) &&
                             Regex.IsMatch(clave, @"^(?=.*[A-Z])(?=.*[a-z])(?=.*\d).{8,}$");
            return View(); // Views/Seguridad/ClaveFuerte.cshtml
        }
    }
}
