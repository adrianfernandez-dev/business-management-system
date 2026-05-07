using Microsoft.AspNetCore.Mvc;

namespace TopCabinetsCorpWeb.Controllers
{
    public class AuthController : Controller
    {
        // Acción para mostrar la pantalla de login
        public IActionResult Login()
        {
            return View();
        }
    }
}