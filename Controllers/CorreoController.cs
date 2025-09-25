using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages.Manage;

namespace ActividadUnidad1.Controllers
{
    public class CorreoController : Controller
    {
        public IActionResult Index()
        {
            return View("Usuario");
        }
        [HttpGet]
        public IActionResult Usuario(string email = "")
        {
            ViewBag.Email = email;
            ViewBag.Usuario = (!string.IsNullOrWhiteSpace(email) && email.Contains('@'))
                ? email[..email.IndexOf('@')]
                : null;

            return View(); // Views/Correo/Usuario.cshtml
        }
    }
 }

