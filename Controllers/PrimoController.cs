using Microsoft.AspNetCore.Mvc;

namespace ActividadUnidad1.Controllers
{
    public class PrimoController : Controller
    {
        public IActionResult Index()
        {
            return View("Verificar");
        }

        public IActionResult Verificar(int n = 0)
        {
            ViewBag.N = n;
            ViewBag.EsPrimo = EsPrimo(n);
            return View(); // Views/Primo/Verificar.cshtml
        }

        private static bool EsPrimo(int n)
        {
            if (n <= 1) return false;
            if (n <= 3) return true;
            if (n % 2 == 0 || n % 3 == 0) return false;
            for (int i = 5; i * i <= n; i += 6)
                if (n % i == 0 || n % (i + 2) == 0) return false;
            return true;
        }





    }
}
