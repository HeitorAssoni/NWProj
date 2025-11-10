using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using NWProj.Models;
using System.Data;
using System.Security.Claims;
using NWProj.DataAcess;

namespace PaginaDeLoginNEWOLD.Controllers
{
    public class CredencialController : Controller
    {
        public IActionResult LoginExibir(string returnURL)
        {
            return View("IndexPrivadoView");
        }
        public async Task<IActionResult> LoginProcessar(UsuarioViewModel o_UsuariolVM)
        {
            try
            {
                Usuario o_Usuario = new Usuario();
                DataTable dtbusca;

                o_Usuario.email = o_UsuariolVM.Email;
                o_Usuario.senha = o_UsuariolVM.Senha;
                dtbusca = o_Usuario.ValidarLogin();

                // Verifica as credenciais
                if (dtbusca != null && dtbusca.Rows.Count > 0)
                {
                    int idUsuario = int.Parse(dtbusca.Rows[0]["IdUsuario"].ToString());
                    string email = dtbusca.Rows[0]["Email"].ToString();
                    string permissao = dtbusca.Rows[0]["Permissao"].ToString();

                    //-------------------------------------------------
                    //          Declarações ::  Claim
                    //-------------------------------------------------
                    List<Claim> usuarioDeclaracoes = new List<Claim>{
                        new Claim("IdUsuario", idUsuario.ToString()),
                        new Claim("Email", email),
                        new Claim("Permissao", permissao)
                    };

                    //-------------------------------------------------
                    //               I D E N T I T Y
                    //-------------------------------------------------
                    ClaimsIdentity o_Identidade = new ClaimsIdentity(usuarioDeclaracoes,
                                                                     "CookieAuntenticacao");


                    //-------------------------------------------------
                    //               P R I N C I P A L
                    //-------------------------------------------------
                    ClaimsPrincipal o_Principal = new ClaimsPrincipal(o_Identidade);

                    //-------------------------------------------------
                    //        CRIA O CONTEXTO DE SEGURANÇA
                    //-------------------------------------------------
                    await HttpContext.SignInAsync(o_Principal);

                    if (permissao == "ADM")
                    {
                        // Redireciona para a página Index
                        return RedirectToRoute(new { controller = "AreaAdministrativa", action = "IndexAdministrativo" });
                    }
                    else
                    {
                        // Redireciona para a página Index
                        return RedirectToRoute(new { controller = "AreaPrivada", action = "IndexPrivado" });
                    }
                }

                return View("ViewErroLogin");
            }
            catch (Exception ex)
            {
                // Log de erro (substituir por um sistema de log adequado, ex.: Serilog, NLog)
                Console.WriteLine($"Erro ao processar login: {ex.Message}");
                Console.WriteLine($"Stack Trace: {ex.StackTrace}");

                // Opcional: Exibir uma mensagem amigável no log ou capturar detalhes para análise posterior.
                // Pode também implementar um mecanismo de captura de exceções global com middleware.

                // Redireciona para a página de erro
                return View("ViewErroLogin");
            }
        }

        public async Task<IActionResult> Logout()
        {
            //int idUsuario = int.Parse(User.FindFirst("IdUsuario").Value);
            //string nome = User.FindFirst("Nome").Value;
            //string permissao = User.FindFirst("Permissao").Value;

            await HttpContext.SignOutAsync("CookieAuntenticacao");

            // Redireciona para a página Index
            return RedirectToRoute(new { controller = "AreaPublica", action = "IndexPublico" });
        }
    }
}
