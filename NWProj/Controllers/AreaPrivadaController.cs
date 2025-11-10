using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using NWProj.DataAcess;
using NWProj.Models;
using System.Data;

namespace PaginaDeLoginNEWOLD.Controllers
{
    [Authorize]    
    public class AreaPrivadaController : Controller
    {
        public IActionResult IndexPrivado()
        {
            Roupa o_Roupa = new Roupa();

            DataTable dtRoupa;

            dtRoupa = o_Roupa.SelecionarTodos();

            return View("IndexPrivadoView", dtRoupa);
        }
    }
}
