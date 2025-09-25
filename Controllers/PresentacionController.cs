using ActividadUnidad1.Models;
using Microsoft.AspNetCore.Mvc;

namespace ActividadUnidad1.Controllers
{
    public class PresentacionController : Controller
    {
        public IActionResult Saludo()
        {

           var s  = new Saludo
           {
               Matricula = "MT-2023-00553",
               Apellido= "SOLANO CARVAJAL",
               Nombre= "CRISTHOFER ERNESTO"
           };

            return View(model: s);
        }
    }
}
