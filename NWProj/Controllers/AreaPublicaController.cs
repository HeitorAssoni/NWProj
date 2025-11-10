using Microsoft.AspNetCore.Mvc;

namespace PaginaDeLoginNEWOLD.Controllers
{
    public class AreaPublicaController : Controller
    {
        public IActionResult IndexPublico()
        {
            return View("IndexPublicoView");
        }
    }
}
