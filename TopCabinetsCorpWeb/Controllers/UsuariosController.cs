using Microsoft.AspNetCore.Mvc;

namespace TopCabinetsCorpWeb.Controllers
{
    public class UsuariosController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
