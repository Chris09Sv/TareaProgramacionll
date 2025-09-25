using ActividadUnidad1.Models;
using Microsoft.AspNetCore.Mvc;

namespace ActividadUnidad1.Controllers
{
    public class NumeroController : Controller
    {
        public IActionResult Index()
        {
            return View("Signo");
        }
        public IActionResult Signo(int numero)
        {
            var value = "Cero";
            if (numero > 0)
            {
                value = "Positivo";
            }
            else
            {
                value = "Negativo";
            }    
            //else;
            return View(model: value);
        }

        //http
        public IActionResult Tabla(int numero)
        {

            return View(model:numero);
                
        }
    }
}
