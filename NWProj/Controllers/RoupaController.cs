using Microsoft.AspNetCore.Mvc;

using System.Data;
using Microsoft.AspNetCore.Mvc.Rendering;
using NWProj.Models;
using NWProj.DataAcess;


namespace SitedeRoupas.Controllers
{
    public class RoupaController : Controller
    {
        public IActionResult Pagcuidados()
        {
            return View("Pagcuidados");
        }
        public IActionResult index1()
        {
            return View("IndexPublicoView");
        }
        public IActionResult index2()
        {
            return View("IndexPublicoView2");
        }
        public IActionResult index3()
        {
            return View("IndexPublicoView3");
        }
        public IActionResult index4()
        {
            return View("IndexPublicoView4");
        }

        public IActionResult Selecionar()
        {
            Roupa o_Roupa = new Roupa();

            DataTable dtRoupa;

            dtRoupa = o_Roupa.SelecionarTodos();


            return View("ViewPaginaPerfil", dtRoupa);

        }

        public IActionResult EspecificacaoProd(int Id_Produto)
        {
            RoupaViewModel o_RoupaViewModel = new RoupaViewModel();

            Roupa o_Roupa = new Roupa();
            DataTable dtBusca;
            o_Roupa.id_Roupa = Id_Produto;
            dtBusca = o_Roupa.SelecionarPorId();
            
            o_RoupaViewModel.Titulo= dtBusca.Rows[0]["Titulo"].ToString();
            o_RoupaViewModel.Descricao = dtBusca.Rows[0]["Descricao"].ToString();
            o_RoupaViewModel.CaminhoImg = dtBusca.Rows[0]["Img"].ToString();
            o_RoupaViewModel.Genero = dtBusca.Rows[0]["Categoria"].ToString();
            o_RoupaViewModel.Tamanho = dtBusca.Rows[0]["Tamanho"].ToString();
            o_RoupaViewModel.Valor = decimal.Parse(dtBusca.Rows[0]["Valor"].ToString());
            o_RoupaViewModel.Cor = dtBusca.Rows[0]["Cor"].ToString();
            o_RoupaViewModel.Id_roupa = int.Parse(dtBusca.Rows[0]["Id_CadastroRoupa"].ToString()); ;
           

            return View("EspecificacaoProdView", dtBusca);
        }

        //-----------------------------------------------------------
        // INSERIR - EXIBIR
        //-----------------------------------------------------------
        public IActionResult InserirExibir()
        {

            RoupaViewModel o_RoupaViewModel = new RoupaViewModel();

            RoupaViewModel o_ColaboradorViewModel = new RoupaViewModel();

            Roupa o_Roupa = new Roupa();

            o_Roupa.titulo = o_RoupaViewModel.Titulo;
            o_Roupa.descricao = o_RoupaViewModel.Descricao;
            o_Roupa.caminhoImg = o_RoupaViewModel.CaminhoImg;
            o_Roupa.genero = o_RoupaViewModel.Genero;
            o_Roupa.tamanho = o_RoupaViewModel.Tamanho;
            o_Roupa.valor = o_RoupaViewModel.Valor;
            o_Roupa.cor = o_RoupaViewModel.Cor;
            o_Roupa.genero = o_RoupaViewModel.Genero;

            o_Roupa.SelecionarTodos();  
            

            return View("ViewInserirRoupa", o_RoupaViewModel);
        }


        //-----------------------------------------------------------
        // INSERIR - PROCESSAR
        //-----------------------------------------------------------
        public IActionResult InserirProcessar(RoupaViewModel o_RoupaViewModel)
        {
            Roupa o_Roupa = new Roupa();
            string diretorio = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/Roupas");

            if (!Directory.Exists(diretorio))
            {
                Directory.CreateDirectory(diretorio);
            }

            string limitedGuid = Guid.NewGuid().ToString("N").Substring(0, 12);
            string nomeArqFoto = limitedGuid + Path.GetExtension(o_RoupaViewModel.File.FileName);
            string FotoPerfil = Path.Combine(diretorio, nomeArqFoto);

            o_RoupaViewModel.CaminhoImg = $"Roupas/{nomeArqFoto}";

            using (var stream = new FileStream(FotoPerfil, FileMode.Create))
            {
                o_RoupaViewModel.File.CopyTo(stream);
            }
           
            o_Roupa.titulo = o_RoupaViewModel.Titulo;
            o_Roupa.descricao = o_RoupaViewModel.Descricao;
            o_Roupa.caminhoImg = o_RoupaViewModel.CaminhoImg;
            o_Roupa.genero = o_RoupaViewModel.Genero;
            o_Roupa.tamanho = o_RoupaViewModel.Tamanho;
            o_Roupa.valor = o_RoupaViewModel.Valor;
            o_Roupa.cor = o_RoupaViewModel.Cor;
            o_Roupa.genero = o_RoupaViewModel.Genero;
            

            o_Roupa.Inserir();
            
           
            return RedirectToAction("Selecionar");
        }


        //-----------------------------------------------------------
        // ALTERAR - EXIBIR
        //-----------------------------------------------------------
        public IActionResult AlterarExibir(int IdRoupa)
        {
            RoupaViewModel o_RoupaViewModel = new RoupaViewModel();

            Roupa o_Roupa = new Roupa();
            o_Roupa.id_Roupa = IdRoupa;

            DataTable dtBusca = o_Roupa.SelecionarPorId();



                o_RoupaViewModel.Id_roupa = Convert.ToInt32(dtBusca.Rows[0]["Id_CadastroRoupa"]);
                o_RoupaViewModel.Titulo = dtBusca.Rows[0]["Titulo"].ToString();
                o_RoupaViewModel.Valor = Convert.ToDecimal(dtBusca.Rows[0]["Valor"]);
                o_RoupaViewModel.Descricao = dtBusca.Rows[0]["Descricao"].ToString();
                o_RoupaViewModel.Cor = dtBusca.Rows[0]["Cor"].ToString();
                o_RoupaViewModel.Tamanho = dtBusca.Rows[0]["Tamanho"].ToString();
                o_RoupaViewModel.Genero = dtBusca.Rows[0]["Categoria"].ToString();
                o_RoupaViewModel.CaminhoImg = dtBusca.Rows[0]["Img"].ToString();
            

            return View("ViewAlterarRoupa", o_RoupaViewModel);
        }

        //-----------------------------------------------------------
        // ALTERAR - PROCESSAR
        //-----------------------------------------------------------
        public IActionResult AlterarProcessar(RoupaViewModel o_RoupaViewModel)
        {

            Roupa o_Roupa = new Roupa();
           
            o_Roupa.titulo = o_RoupaViewModel.Titulo;
            o_Roupa.descricao = o_RoupaViewModel.Descricao;
            o_Roupa.caminhoImg = o_RoupaViewModel.CaminhoImg;
            o_Roupa.genero = o_RoupaViewModel.Genero;
            o_Roupa.tamanho = o_RoupaViewModel.Tamanho;
            o_Roupa.valor = o_RoupaViewModel.Valor;
            o_Roupa.cor = o_RoupaViewModel.Cor;
            o_Roupa.genero = o_RoupaViewModel.Genero;

            o_Roupa.Alterar();


            return RedirectToAction("Selecionar");

        }

        //-----------------------------------------------------------
        // EXCLUIR - EXIBIR
        //----------------------------------------------------------- 
        public IActionResult ExcluirExibir(int IdRoupa)
        {

            RoupaViewModel o_RoupaViewModel = new RoupaViewModel();

            Roupa o_Roupa = new Roupa();
            DataTable dtBusca;
            o_Roupa.id_Roupa = IdRoupa;
            dtBusca = o_Roupa.SelecionarPorId();

            o_RoupaViewModel.Id_roupa = int.Parse(dtBusca.Rows[0]["Id_CadastroRoupa"].ToString());
            o_RoupaViewModel.Titulo = dtBusca.Rows[0]["Titulo"].ToString();
            o_RoupaViewModel.Descricao = dtBusca.Rows[0]["Descricao"].ToString();
            o_RoupaViewModel.Valor = decimal.Parse(dtBusca.Rows[0]["Valor"].ToString());
            o_RoupaViewModel.CaminhoImg = dtBusca.Rows[0]["Img"].ToString();
            o_RoupaViewModel.Genero = dtBusca.Rows[0]["Categoria"].ToString();
            o_RoupaViewModel.Cor = dtBusca.Rows[0]["Cor"].ToString();
            o_RoupaViewModel.Tamanho = dtBusca.Rows[0]["Tamanho"].ToString();

            return Content("ExcluirProcessar");

        }

        //-----------------------------------------------------------
        // EXCLUIR - PROCESSAR
        //-----------------------------------------------------------
        public IActionResult ExcluirProcessar(int Id_roupa)
        {
            Roupa o_Roupa = new Roupa();

            o_Roupa.id_Roupa = Id_roupa;

            o_Roupa.Excluir();

            return RedirectToAction("Selecionar");
        }

    }

}
