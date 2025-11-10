using Microsoft.AspNetCore.Mvc.Rendering;

namespace NWProj.Models
{
    public class UsuarioViewModel
    {
        public int IdUsuario { get; set; }

        public string Email { get; set; }

        public string Nome_Completo { get; set; }

        public string Senha { get; set; }

        public DateTime DataNasc { get; set; }

        public string Telefone { get; set; }

        public List<SelectListItem> Usuarios { get; set; }
        public string Permissao { get; set; }

    }
}
