using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using NWProj.DataAcess;
using NWProj.Models;
using System.Data;

namespace PaginaDeLoginNEWOLD.Controllers
{
    [Authorize]
    [Authorize(Policy = "PermUsuAdm")]
    public class AreaAdministrativaController : Controller
    {

        public IActionResult IndexAdministrativo()
        {

            Roupa o_Roupa = new Roupa();

            DataTable dtRoupa;

            dtRoupa = o_Roupa.SelecionarTodos();

            return View("IndexAdministrativoView", dtRoupa);

        }

        public IActionResult SelecionarUsu()
        {

            Usuario o_Usuario = new Usuario();

            DataTable dtUsuario;

            dtUsuario = o_Usuario.SelecionarTodos();

            return View("SelecionarUsuario", dtUsuario);
        }

        //-----------------------------------------------------------
        // INSERIR - EXIBIR
        //----------------------------------------------------------- 
        public IActionResult InserirExibirUsu()
        {
            UsuarioViewModel o_UsuarioViewModel = new UsuarioViewModel();

            return View("InserirExibirUsu", o_UsuarioViewModel);
        }

        public IActionResult InserirProcessarUsu(UsuarioViewModel o_UsuarioVM)
        {

            Usuario o_Usuario = new Usuario();

            o_Usuario.email = o_UsuarioVM.Email;
            o_Usuario.nome_completo = o_UsuarioVM.Nome_Completo;
            o_Usuario.senha = o_UsuarioVM.Senha;
            o_Usuario.dataNasc = o_UsuarioVM.DataNasc;
            o_Usuario.telefone = o_UsuarioVM.Telefone;
            o_Usuario.permissao = o_UsuarioVM.Permissao;

            o_Usuario.Inserir();

            return RedirectToAction("SelecionarUsu");

        }

        public IActionResult AlterarExibirUsu(int IdUsuario)
        {
            int idUsuario = int.Parse(User.FindFirst("IdUsuario").Value);

            UsuarioViewModel o_UsuarioViewModel = new UsuarioViewModel();

            Usuario o_Usuario = new Usuario();

            DataTable dtBusca;

            o_Usuario.idUsuario = IdUsuario;
            dtBusca = o_Usuario.SelecionarPorId();

            o_UsuarioViewModel.IdUsuario = int.Parse(dtBusca.Rows[0]["IdUsuario"].ToString());
            o_UsuarioViewModel.Email = dtBusca.Rows[0]["Email"].ToString();
            o_UsuarioViewModel.Nome_Completo = dtBusca.Rows[0]["Nome_Completo"].ToString();
            o_UsuarioViewModel.Senha = dtBusca.Rows[0]["Senha"].ToString();
            o_UsuarioViewModel.DataNasc = DateTime.Parse(dtBusca.Rows[0]["data_nascimento"].ToString());
            o_UsuarioViewModel.Telefone = dtBusca.Rows[0]["Telefone"].ToString(); 
            o_UsuarioViewModel.Permissao = dtBusca.Rows[0]["Permissao"].ToString();


            if (dtBusca != null)
            {
                return View("AlterarExibirUsuario");
            }

            return Ok("Ocorreu um problema.");

        }

        public IActionResult AlterarProcessarUsu(UsuarioViewModel o_UsuarioVM)
        {

            Usuario o_Usuario = new Usuario();

            o_Usuario.idUsuario = o_UsuarioVM.IdUsuario;
            o_Usuario.email = o_UsuarioVM.Email;
            o_Usuario.nome_completo = o_UsuarioVM.Nome_Completo;
            o_Usuario.senha = o_UsuarioVM.Senha;
            o_Usuario.dataNasc = o_UsuarioVM.DataNasc;
            o_Usuario.telefone = o_UsuarioVM.Telefone;
            o_Usuario.permissao = o_UsuarioVM.Permissao;
            
            o_Usuario.Alterar();

            return RedirectToAction("SelecionarUsu");

        }

        public IActionResult ExcluirProcessarUsu(int IdUsuario)
        {
            Usuario o_Usuario = new Usuario();

            o_Usuario.idUsuario = IdUsuario;

            o_Usuario.Excluir();

            return RedirectToAction("SelecionarUsu");
        }










        public IActionResult AlterarExibirPubli(int IdPublicacao)
        {
           

            RoupaViewModel o_roupaViewModel = new RoupaViewModel();

            Roupa o_Roupa = new Roupa();

            DataTable dtBusca;

            o_Roupa.id_Roupa = IdPublicacao;
            dtBusca = o_Roupa.SelecionarPorId();

            o_roupaViewModel.Id_roupa = int.Parse(dtBusca.Rows[0]["Id_CadastroRoupa"].ToString());
            o_roupaViewModel.Titulo = dtBusca.Rows[0]["Titulo"].ToString();
            o_roupaViewModel.Valor = decimal.Parse(dtBusca.Rows[0]["Valor"].ToString());
            o_roupaViewModel.Descricao = dtBusca.Rows[0]["Descricao"].ToString();
            o_roupaViewModel.Cor = dtBusca.Rows[0]["Cor"].ToString();
            o_roupaViewModel.Tamanho = dtBusca.Rows[0]["Tamanho"].ToString();
            o_roupaViewModel.Genero = dtBusca.Rows[0]["Categoria"].ToString();
            o_roupaViewModel.CaminhoImg = dtBusca.Rows[0]["Img"].ToString();

            if (dtBusca != null)
            {
                return View("AlterarExibirPubli");
            }

            return Ok("Ocorreu um problema.");

        }

        public IActionResult AlterarProcessarPubli(RoupaViewModel o_RoupaVM)
        {

            Roupa o_Roupa = new Roupa();

            o_RoupaVM.Id_roupa = o_Roupa.id_Roupa;
            o_RoupaVM.Titulo = o_Roupa.titulo;
            o_RoupaVM.Valor = o_Roupa.valor;
            o_RoupaVM.Descricao = o_Roupa.descricao;
            o_RoupaVM.Cor = o_Roupa.cor;
            o_RoupaVM.Tamanho = o_Roupa.tamanho;
            o_RoupaVM.Genero = o_Roupa.genero;
            o_RoupaVM.CaminhoImg = o_Roupa.caminhoImg;

            o_Roupa.Alterar();

            return RedirectToAction("IndexAdministrativo");

        }

        public IActionResult ExcluirProcessarPubli(int IdPublicacao)
        {
            Roupa o_Roupa = new Roupa();

            o_Roupa.id_Roupa = IdPublicacao;

            o_Roupa.Excluir();

            return RedirectToAction("IndexAdministrativo");
        }

    }
}
