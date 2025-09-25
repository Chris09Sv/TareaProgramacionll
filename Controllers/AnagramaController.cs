using Microsoft.AspNetCore.Mvc;
using System.Globalization;
using System.Text;

namespace ActividadUnidad1.Controllers
{
    public class AnagramaController : Controller
    {
        public IActionResult Index()
        {
            return View("Verificar");
        }

        public IActionResult Verificar(string texto1="", string texto2 ="")
        {
            bool? anagrama = null;

            if (!string.IsNullOrEmpty(texto1) || !string.IsNullOrEmpty(texto2))
            {
                var a = normalizar(texto1);
                var b = normalizar(texto2);

                anagrama = a.SequenceEqual(b);
            }
            ViewBag.Texto1 = texto1;
            ViewBag.Texto2 = texto2;
            ViewBag.Resultado = anagrama;
            

            return View();
        }

        private static string normalizar(string s)
        {
            return new string(s
                .ToLowerInvariant()
                .Where(c => !char.IsWhiteSpace(c))
                .OrderBy(c => c)
                .ToArray());
        }
    }
}
