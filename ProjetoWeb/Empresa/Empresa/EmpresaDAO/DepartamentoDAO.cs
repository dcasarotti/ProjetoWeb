using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Depatamento.Classes;
using Empresa.DAO;

namespace Departamento.DAO
{
    public class DepartamentoBaseDAO
    {
        public List<DepartamentoBase> GetDepartamentoBases()
        {
            List<DepartamentoBase> retorno = new List<DepartamentoBase>();
            string sql = "Select * from tbDepartamentos";
            using (SqlConnection conn = dbBase.Conexao)
            {
                using (SqlCommand command = new SqlCommand())
                {
                    command.Connection = conn;
                    command.CommandText = sql;
                    conn.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            retorno.Add(DB2DepartamentoBase(reader));
                        }
                    }
                    conn.Close();
                }
            }
            return retorno;
        }
        public DepartamentoBase GetDepartamentoBasesByCodigo(int codigo)
        {
            DepartamentoBase retorno = new DepartamentoBase();
            string sql = "Select * from tbDepartamentos Where codigo = @CODIGO ";

            using (SqlConnection conn = dbBase.Conexao)
            {
                using (SqlCommand command = new SqlCommand())
                {
                    command.Connection = conn;
                    command.CommandText = sql;
                    command.Parameters.AddWithValue("@CODIGO", codigo);

                    conn.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            retorno = DB2DepartamentoBase(reader);
                        }
                    }
                    conn.Close();
                }
            }
            return retorno;
        }
        public List<DepartamentoBase> GetDepartamentoPesquisa(List<CriterioPesquisa> criterios)
        {
            List<DepartamentoBase> retorno = new List<DepartamentoBase>();
            string sql = "Select * from tbDepartamentos Where 1=1 " + dbBase.GetStringCriteriosPesquisa(criterios);
            using (SqlConnection conn = dbBase.Conexao)
            {
                using (SqlCommand command = new SqlCommand())
                {
                    command.Connection = conn;
                    command.CommandText = sql;
                    conn.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            retorno.Add(DB2DepartamentoBase(reader));
                        }
                    }
                    conn.Close();
                }
            }
            return retorno;
        }
        public int InsertDepartamento(DepartamentoBase departamento)
        {
            string sql = @"INSERT INTO tbDepartamentos (NOME, IsAtivo, Sigla) 
                            OUTPUT INSERTED.CODIGO 
                            VALUES (@NOME, @ISATIVO, @SIGLA)";

            using (SqlConnection conn = dbBase.Conexao)
            {
                using (SqlCommand command = new SqlCommand())
                {
                    command.Connection = conn;
                    command.CommandText = sql;
                    command.Parameters.AddWithValue("@NOME", departamento.Nome);
                    command.Parameters.AddWithValue("@ISATIVO", departamento.IsAtivo);
                    command.Parameters.AddWithValue("@SIGLA", departamento.Sigla);
                    conn.Open();
                    departamento.Codigo = (int)command.ExecuteScalar();
                    conn.Close();
                }
            }
            return departamento.Codigo;
        }
        public void UpdateDepartamento(DepartamentoBase departamento)
        {
            string sql = @" Update tbDepartamentos
                                Set Nome = @NOME,
                                IsAtivo  = @ISATIVO,
                                Sigla    = @SIGLA
                            Where Codigo = @CODIGO;";

            using (SqlConnection conn = dbBase.Conexao)
            {
                using (SqlCommand command = new SqlCommand())
                {
                    command.Connection = conn;
                    command.CommandText = sql;
                    command.Parameters.AddWithValue("@CODIGO", departamento.Codigo);
                    command.Parameters.AddWithValue("@NOME", departamento.Nome);
                    command.Parameters.AddWithValue("@ISATIVO", departamento.IsAtivo);
                    command.Parameters.AddWithValue("@SIGLA", departamento.Sigla);
                    conn.Open();
                    command.ExecuteNonQuery();
                    conn.Close();
                }
            }
        }
        public int DeleteDepartamento(int codigo)
        {
            string sql = @"Delete From tbDepartamentos Where Codigo = @Codigo;";

            using (SqlConnection conn = dbBase.Conexao)
            {
                using (SqlCommand command = new SqlCommand())
                {
                    command.Connection = conn;
                    command.CommandText = sql;
                    command.Parameters.AddWithValue("@Codigo", codigo);

                    conn.Open();
                    command.ExecuteNonQuery();
                    conn.Close();
                }
            }
            return codigo;
        }
        public DepartamentoBase DB2DepartamentoBase(IDataReader reader)
        {
            return new DepartamentoBase()
            {
                Codigo = int.Parse(reader["Codigo"].ToString()),
                Nome = reader["Nome"].ToString(),
                IsAtivo = bool.Parse(reader["IsAtivo"].ToString()),
                Sigla = reader["Sigla"].ToString()
            };
        }

    }
}
