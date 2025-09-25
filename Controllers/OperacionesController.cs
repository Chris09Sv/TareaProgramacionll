using ActividadUnidad1.Models;
using Microsoft.AspNetCore.Mvc;

namespace ActividadUnidad1.Controllers
{
    public class OperacionesController : Controller
    {

        private IActionResult Mostrar(string op, double a, double b, string resultado)
            => View("Resultado", new Operacion { operacion = op, A = a, B = b, Resultado = resultado });

        [HttpGet]
        public IActionResult Sumar(double a, double b)
            => Mostrar("Sumar", a, b, (a + b).ToString());

        [HttpGet]
        public IActionResult Restar(double a, double b)
            => Mostrar("Restar", a, b, (a - b).ToString());

        [HttpGet]
        public IActionResult Multiplicar(double a, double b)
            => Mostrar("Multiplicar", a, b, (a * b).ToString());


        [HttpGet]
        public IActionResult Residuo(int a, int b)
        {
            if (b == 0) return BadRequest("El divisor no puede ser cero.");
            var r = a % b;
            return Mostrar("Residuo", a, b, r.ToString());
        }
    }
}
