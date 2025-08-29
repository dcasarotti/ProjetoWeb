using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Empresa.Classes;

namespace Empresa.DAO
{    public class EmpresaBaseDAO
    {
        public List<EmpresaBase> GetEmpresaBases()
        {
            List<EmpresaBase> retorno = new List<EmpresaBase>();
            string sql = "Select * from tbEmpresas";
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
                            retorno.Add(DB2EmpresaBase(reader));
                        }
                    }
                    conn.Close();
                }
            }
            return retorno;
        }
        public EmpresaBase GetEmpresaBasesByCodigo(int codigo)
        {
            EmpresaBase retorno = new EmpresaBase();
            string sql = "Select * from tbEmpresas Where codigo = @CODIGO ";
            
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
                            retorno = DB2EmpresaBase(reader);
                        }
                    }
                    conn.Close();
                }
            }
            return retorno;
        }
        public int InsertEmpresa(EmpresaBase empresa)
        {
            string sql = @"INSERT INTO tbEmpresas (Nome, Cnpj, Tipo) 
                                OUTPUT Inserted.Codigo 
                                VALUES (@Nome, @Cnpj, @Tipo)";

            using (SqlConnection conn = dbBase.Conexao)
            {
                using (SqlCommand command = new SqlCommand())
                {
                    command.Connection = conn;
                    command.CommandText = sql;
                    command.Parameters.AddWithValue("@Nome", empresa.Nome);
                    command.Parameters.AddWithValue("@Cnpj", empresa.Cnpj);
                    command.Parameters.AddWithValue("@Tipo", empresa.Tipo);
                    conn.Open();
                    empresa.Codigo = (int)command.ExecuteScalar();
                    conn.Close();
                }
            }
            return empresa.Codigo;
        }
        public void UpdateEmpresa(EmpresaBase empresa) 
        {
            string sql = @"Update tbEmpresas Set Nome = @NOME, Cnpj = @CNPJ, Tipo = @TIPO Where Codigo = @CODIGO;";

            using (SqlConnection conn = dbBase.Conexao)
            {
                using (SqlCommand command = new SqlCommand())
                {
                    command.Connection = conn;
                    command.CommandText = sql;
                    command.Parameters.AddWithValue("@NOME", empresa.Nome);
                    command.Parameters.AddWithValue("@CNPJ", empresa.Cnpj);
                    command.Parameters.AddWithValue("@TIPO", (int)empresa.Tipo);
                    command.Parameters.AddWithValue("@CODIGO", empresa.Codigo);

                    conn.Open();
                    command.ExecuteNonQuery();
                    conn.Close();
                }
            }
        }
        public int DeleteEmpresa(int codigo)
        {
            string sql = @"Delete From tbEmpresas Where Codigo = @Codigo;";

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
        public List<EmpresaBase> GetEmpresaPesquisa(List<CriterioPesquisa> criterios)
        {
            List<EmpresaBase> retorno = new List<EmpresaBase>();
            string sql = "Select * from tbEmpresas Where 1=1 " + dbBase.GetStringCriteriosPesquisa(criterios);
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
                            retorno.Add(DB2EmpresaBase(reader));
                        }
                    }
                    conn.Close();
                }
            }
            return retorno;
        }
        public EmpresaBase DB2EmpresaBase(IDataReader reader)
        {
            return new EmpresaBase()
            {
                Codigo = int.Parse(reader["Codigo"].ToString()),
                Nome = reader["Nome"].ToString(),
                Cnpj = reader["Cnpj"].ToString(),
                Tipo = (TipoEmpresa)int.Parse(reader["Tipo"].ToString())
            };
        }
    }
}