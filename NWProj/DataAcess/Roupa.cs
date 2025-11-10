using Microsoft.CodeAnalysis.Elfie.Diagnostics;
using NWProj.Models;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;

namespace NWProj.DataAcess
{
    public class Roupa
    {
        
        private SqlConnection con;
        

        public int id_Roupa;
        public int id_Categoria;
        public string titulo;
        public decimal valor;
        public string descricao;
        public string cor;
        public string tamanho;
        public string genero;
        public string caminhoImg;

        
        public Roupa()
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
                string cmdSQL = $"Insert Into Roupa(Titulo, Valor, Descricao, Cor, Tamanho, Img, Categoria)" +
                                                $"Values (@Titulo, @Valor, @Descricao, @Cor, @Tamanho, @Img, @Categoria)";

                SqlCommand cmd = new SqlCommand(cmdSQL, con);


                cmd.Parameters.Add("@Titulo", SqlDbType.VarChar);
                cmd.Parameters.Add("@Valor", SqlDbType.Decimal);
                cmd.Parameters.Add("@Descricao", SqlDbType.VarChar);
                cmd.Parameters.Add("@Cor", SqlDbType.VarChar);
                cmd.Parameters.Add("@Tamanho", SqlDbType.VarChar);
                cmd.Parameters.Add("@Categoria", SqlDbType.VarChar);
                cmd.Parameters.Add("@Img", SqlDbType.VarChar);

                cmd.Parameters["@Titulo"].Value = titulo;
                cmd.Parameters["@Valor"].Value = valor;
                cmd.Parameters["@Descricao"].Value = descricao;
                cmd.Parameters["@Cor"].Value = cor;
                cmd.Parameters["@Tamanho"].Value = tamanho;
                cmd.Parameters["@Categoria"].Value = genero;
                cmd.Parameters["@Img"].Value = caminhoImg;
                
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
                string cmdSQL = $"UPDATE Roupa SET Titulo = @Titulo, Valor = @Valor, Descricao = @Descricao, Cor = @Cor, Tamanho = @Tamanho, Categoria = @Categoria WHERE Id_CadastroRoupa = @Id_CadastroRoupa";

                SqlCommand cmd = new SqlCommand(cmdSQL, con);

                cmd.Parameters.Add("@Id_CadastroRoupa", SqlDbType.Int);
                cmd.Parameters.Add("@Titulo", SqlDbType.VarChar);
                cmd.Parameters.Add("@Valor", SqlDbType.Decimal);
                cmd.Parameters.Add("@Descricao", SqlDbType.VarChar);
                cmd.Parameters.Add("@Cor", SqlDbType.VarChar);
                cmd.Parameters.Add("@Tamanho", SqlDbType.VarChar);
                cmd.Parameters.Add("@Genero", SqlDbType.VarChar);
                cmd.Parameters.Add("@Categoria", SqlDbType.Int);

                cmd.Parameters["@Id_CadastroRoupa"].Value = id_Roupa;
                cmd.Parameters["@Titulo"].Value = titulo;
                cmd.Parameters["@Valor"].Value = valor;
                cmd.Parameters["@Descricao"].Value = descricao;
                cmd.Parameters["@Cor"].Value = cor;
                cmd.Parameters["@Tamanho"].Value = tamanho;
                cmd.Parameters["@Genero"].Value = genero;
                cmd.Parameters["@Categoria"].Value = id_Categoria;
                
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

                string cmdSQL = $"delete From Roupa  where Id_CadastroRoupa = @Id_CadastroRoupa";
                SqlCommand cmd = new SqlCommand(cmdSQL, con);

                cmd.Parameters.Add("@Id_CadastroRoupa", SqlDbType.Int);
                cmd.Parameters["@Id_CadastroRoupa"].Value = id_Roupa;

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
                string cmdSQL = "SELECT Id_CadastroRoupa, R.Titulo, R.Valor, R.Descricao , R.Cor, R.Tamanho, R.Img, R.Categoria FROM Roupa R Order By Id_CadastroRoupa";

                SqlDataAdapter daPesquisa = new SqlDataAdapter(cmdSQL, con);

                con.Open();

                DataTable dtRoupa = new DataTable();

                daPesquisa.Fill(dtRoupa);

                con.Close();

                return dtRoupa;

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
                string cmdSQL = "Select * From Roupa Where Id_CadastroRoupa= @Id_CadastroRoupa Order By Id_CadastroRoupa";

                SqlDataAdapter daPesq = new SqlDataAdapter(cmdSQL, con);

                daPesq.SelectCommand.Parameters.Add("@Id_CadastroRoupa", SqlDbType.Int);

                daPesq.SelectCommand.Parameters["@Id_CadastroRoupa"].Value = id_Roupa;

                con.Open();

                DataTable dtRoupa = new DataTable();

                int qtdLinhasAfetada = daPesq.Fill(dtRoupa);

                con.Close();

                return dtRoupa;

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

    }
}
