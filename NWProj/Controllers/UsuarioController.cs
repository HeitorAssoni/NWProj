using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using NWProj.Models;
using System.Data;
using NWProj.DataAcess;

namespace PaginaDeLoginNEWOLD.Controllers
{
    public class UsuarioController : Controller
    {
        public IActionResult index1()
        {
            return View("JaquetaViewindex");
        }
        public IActionResult index2()
        {
            return View("BlusaMascMarromVIew");
        }
        public IActionResult index3()
        {
            return View("BlusaBrancaindexView");
        }
        public IActionResult index4()
        {
            return View("ViewCalcaIndex");
        }
       
        public IActionResult Selecionar()
        {
            UsuarioViewModel dtUsuario = new UsuarioViewModel();
            Usuario usuario = new Usuario();

            usuario.SelecionarTodos();

            return View("ViewSelecionar", dtUsuario);
        }

        //-----------------------------------------------------------
        // INSERIR - EXIBIR
        //----------------------------------------------------------- 
        public IActionResult InserirExibir()
        {



            UsuarioViewModel o_UsuarioViewModel = new UsuarioViewModel();

            Usuario o_Usuario = new Usuario();
            DataTable tabUsuario = o_Usuario.SelecionarTodos();

            o_UsuarioViewModel.Usuarios = (from DataRow dr in tabUsuario.Rows
                                           select new SelectListItem()
                                           {
                                               Value = dr["IdUsuario"].ToString(),
                                               Text = dr["Email"].ToString(),
                                           }).ToList();


            return View("ViewInserirExibir", o_UsuarioViewModel);
        }


        //-----------------------------------------------------------
        // INSERIR - PROCESSAR
        //-----------------------------------------------------------
        public IActionResult InserirProcessar(UsuarioViewModel o_UsuarioVM)
        {

            Usuario o_Colaborador = new Usuario();

            o_Colaborador.email = o_UsuarioVM.Email;
            o_Colaborador.nome_completo = o_UsuarioVM.Nome_Completo;
            o_Colaborador.senha = o_UsuarioVM.Senha;
            o_Colaborador.dataNasc = o_UsuarioVM.DataNasc;
            o_Colaborador.telefone = o_UsuarioVM.Telefone;

            o_Colaborador.Inserir();

            return RedirectToRoute(new { controller = "AreaPublica", action = "IndexPublico" });

        }


        //-----------------------------------------------------------
        // ALTERAR - EXIBIR
        //-----------------------------------------------------------
        public IActionResult AlterarExibir(int IdUsuario)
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
            o_UsuarioViewModel.DataNasc = DateTime.Parse(dtBusca.Rows[0]["DataNasc"].ToString());
            o_UsuarioViewModel.Telefone = dtBusca.Rows[0]["Telefone"].ToString(); ;


            Usuario usuario = new Usuario();
            DataTable tabUsuario = o_Usuario.SelecionarTodos();

            o_UsuarioViewModel.Usuarios = (from DataRow dr in tabUsuario.Rows
                                           select new SelectListItem()
                                           {
                                               Value = dr["IdUsuario"].ToString(),
                                               Text = dr["Email"].ToString(),
                                           }).ToList();

            if (dtBusca != null)
            {
                return View("ViewAlterarExibir");
            }

            return Ok("Ocorreu um problema.");

        }


        //-----------------------------------------------------------
        // ALTERAR - PROCESSAR
        //-----------------------------------------------------------
        public IActionResult AlterarProcessar(UsuarioViewModel o_UsuarioVM)
        {

            Usuario o_Usuario = new Usuario();

            o_Usuario.idUsuario = o_UsuarioVM.IdUsuario;
            o_Usuario.email = o_UsuarioVM.Email;
            o_Usuario.nome_completo = o_UsuarioVM.Nome_Completo;
            o_Usuario.senha = o_UsuarioVM.Senha;
            o_Usuario.dataNasc = o_UsuarioVM.DataNasc;
            o_Usuario.telefone = o_UsuarioVM.Telefone;
            o_Usuario.Alterar();


            return RedirectToAction("Selecionar");

        }


        //-----------------------------------------------------------
        // EXCLUIR - EXIBIR
        //----------------------------------------------------------- 
        public IActionResult ExcluirExibir(int IdUsuario)
        {
            UsuarioViewModel o_UsuarioViewModel = new UsuarioViewModel();

            Usuario o_Usuario = new Usuario();

            DataTable dtBusca;

            o_Usuario.idUsuario = IdUsuario;
            dtBusca = o_Usuario.SelecionarPorId();

            o_UsuarioViewModel.IdUsuario = int.Parse(dtBusca.Rows[0]["IdUsuario"].ToString());
            o_UsuarioViewModel.Email = dtBusca.Rows[0]["Email"].ToString();
            o_UsuarioViewModel.Nome_Completo = dtBusca.Rows[0]["Nome_Completo"].ToString();
            o_UsuarioViewModel.Senha = dtBusca.Rows[0]["Senha"].ToString();
            o_UsuarioViewModel.DataNasc = DateTime.Parse(dtBusca.Rows[0]["DataNasc"].ToString());
            o_UsuarioViewModel.Telefone = dtBusca.Rows[0]["Telefone"].ToString();
            o_UsuarioViewModel.Permissao = dtBusca.Rows[0]["Permissao"].ToString();

            return View("ViewExcluirExibir", o_UsuarioViewModel);

        }

        //-----------------------------------------------------------
        // EXCLUIR - PROCESSAR
        //-----------------------------------------------------------
        public IActionResult ExcluirProcessar(UsuarioViewModel o_UsuarioVM)
        {
            Usuario o_Usuario = new Usuario();

            o_Usuario.idUsuario = o_UsuarioVM.IdUsuario;
            o_Usuario.Excluir();


            return RedirectToAction("Selecionar");

        }
    }
}
