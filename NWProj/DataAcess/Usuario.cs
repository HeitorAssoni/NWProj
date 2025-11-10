using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages;
using System.Data;
using System.Data.SqlClient;

namespace NWProj.DataAcess
{
    public class Usuario
    {
        DataTable Usuarios = new DataTable();

        private SqlConnection con;

        public int idUsuario;
        public string email;
        public string nome_completo;
        public string senha;
        public DateTime dataNasc;
        public string telefone;
        public string permissao;

        public Usuario()
        {



            try
            {
                string StrCon;

                IConfigurationRoot o_Config = new ConfigurationBuilder()
                    .SetBasePath(Directory
                    .GetCurrentDirectory())
                    .AddJsonFile(@".\Configurations\SistemaLogin.json")
                    .Build();

                StrCon = o_Config.GetConnectionString(@"StringConexaoSQLServer");

                con = new SqlConnection(StrCon);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public bool Inserir()
        {
            try
            {
                string cmdSQL = $"Insert Into Usuario(email, nome_completo, senha, data_nascimento, telefone)" +
                                                $"Values (@Email, @Nome_Completo, @Senha, @DataNasc, @Telefone)";

                SqlCommand cmd = new SqlCommand(cmdSQL, con);

                cmd.Parameters.Add("@Email", SqlDbType.VarChar);
                cmd.Parameters.Add("@Nome_Completo", SqlDbType.VarChar);
                cmd.Parameters.Add("@Senha", SqlDbType.VarChar);
                cmd.Parameters.Add("@DataNasc", SqlDbType.Date);
                cmd.Parameters.Add("@Telefone", SqlDbType.VarChar);

                cmd.Parameters["@Email"].Value = email;
                cmd.Parameters["@Nome_Completo"].Value = nome_completo;
                cmd.Parameters["@Senha"].Value = senha;
                cmd.Parameters["@DataNasc"].Value = dataNasc;
                cmd.Parameters["@Telefone"].Value = telefone;




                con.Open();

                cmd.ExecuteNonQuery();

                con.Close();

                return true;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

        }
        public bool Alterar()
        {
            try
            {
                string cmdSQL = @"UPDATE Usuario 
                          SET Email = @Email, 
                              Nome_Completo = @Nome_Completo, 
                              Senha = @Senha, 
                              Data_Nascimento = @Data_nascimento, 
                              Telefone = @Telefone, 
                              Permissao = @Permissao 
                          WHERE IdUsuario = @IdUsuario"; // Corrigido: Adicionada cláusula WHERE

                SqlCommand cmd = new SqlCommand(cmdSQL, con);

                // Adicionando parâmetros
                cmd.Parameters.Add("@Email", SqlDbType.VarChar);
                cmd.Parameters.Add("@Nome_Completo", SqlDbType.VarChar);
                cmd.Parameters.Add("@Senha", SqlDbType.VarChar);
                cmd.Parameters.Add("@Data_nascimento", SqlDbType.Date);
                cmd.Parameters.Add("@Telefone", SqlDbType.VarChar);
                cmd.Parameters.Add("@Permissao", SqlDbType.VarChar);
                cmd.Parameters.Add("@IdUsuario", SqlDbType.Int); // Novo parâmetro para o ID

                // Atribuindo valores aos parâmetros
                cmd.Parameters["@Email"].Value = email;
                cmd.Parameters["@Nome_Completo"].Value = nome_completo;
                cmd.Parameters["@Senha"].Value = senha;
                cmd.Parameters["@Data_nascimento"].Value = dataNasc;
                cmd.Parameters["@Telefone"].Value = telefone;
                cmd.Parameters["@Permissao"].Value = permissao;
                cmd.Parameters["@IdUsuario"].Value = idUsuario; // Passando o ID do usuário

                con.Open();

                cmd.ExecuteNonQuery();

                con.Close();

                return true;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        public bool Excluir()
        {
            try
            {

                string cmdSQL = $"delete From Usuario  where IdUsuario = @IdUsuario";
                SqlCommand cmd = new SqlCommand(cmdSQL, con);

                cmd.Parameters.Add("@IdUsuario", SqlDbType.Int);
                cmd.Parameters["@IdUsuario"].Value = idUsuario;

                con.Open();

                cmd.ExecuteNonQuery();

                con.Close();
                return true;
            }
            catch (Exception ex)
            {


                throw new Exception(ex.Message);
            }
        }

        public DataTable SelecionarTodos()
        {
            try
            {
                string cmdSQL = " SELECT IdUsuario, U.email, U.nome_completo, U.senha, U.data_nascimento, U.telefone, U.permissao" +
                    " FROM Usuario U " +
                    " order by IdUsuario ";

                SqlDataAdapter daPesq = new SqlDataAdapter(cmdSQL, con);

                con.Open();

                DataTable dtUsuario = new DataTable();

                int qtdLinhasAfetada = daPesq.Fill(dtUsuario);

                con.Close();

                return dtUsuario;

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public DataTable SelecionarPorId()
        {
            try
            {
                string cmdSQL = "Select * From Usuario Where IdUsuario= @IdUsuario Order By IdUsuario";

                SqlDataAdapter daPesq = new SqlDataAdapter(cmdSQL, con);

                daPesq.SelectCommand.Parameters.Add("@IdUsuario", SqlDbType.Int);

                daPesq.SelectCommand.Parameters["@IdUsuario"].Value = idUsuario;

                con.Open();

                DataTable dtUsuario = new DataTable();

                int qtdLinhasAfetada = daPesq.Fill(dtUsuario);

                con.Close();

                return dtUsuario;

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        public DataTable ValidarLogin()
        {
            try
            {
                // Consulta SQL para validar o login diretamente no banco de dados
                string cmdSQL = "SELECT * FROM Usuario WHERE Email = @Email AND Senha = @Senha";

                SqlDataAdapter daPesq = new SqlDataAdapter(cmdSQL, con);

                // Adiciona os parâmetros da consulta
                daPesq.SelectCommand.Parameters.Add(new SqlParameter("@Email", SqlDbType.VarChar) { Value = email });
                daPesq.SelectCommand.Parameters.Add(new SqlParameter("@Senha", SqlDbType.VarChar) { Value = senha });

                DataTable dtUsuario = new DataTable();

                con.Open();
                daPesq.Fill(dtUsuario);
                con.Close();

                // Verifica se encontrou algum resultado
                if (dtUsuario.Rows.Count > 0)
                {
                    return dtUsuario;
                }

                return null;
            }
            catch (Exception ex)
            {
                throw new Exception("Erro ao validar login: " + ex.Message);
            }
        }
    }
}
