using Microsoft.AspNetCore.Mvc.Rendering;

namespace NWProj.Models
{
    public class RoupaViewModel
    {

        public int Id_roupa { get; set; }

        public string Titulo { get; set; }

        public decimal Valor { get; set; }

        public string Descricao { get; set; }

        public string Cor { get; set; }

        public string Tamanho { get; set; }

        public string Genero { get; set; }

        public string CaminhoImg { get; set; }

        public IFormFile File { get; set; }

    }
}
