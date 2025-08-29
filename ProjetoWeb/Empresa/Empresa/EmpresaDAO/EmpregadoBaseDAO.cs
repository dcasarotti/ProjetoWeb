using Depatamento.Classes;
using Empregado.Classes;
using Empresa.DAO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Empregado.DAO
{
    public class EmpregadoBaseDAO
    {
        public List<EmpregadoBase> GetEmpregadoBases()
        {
            List<EmpregadoBase> retorno = new List<EmpregadoBase>();
            string sql = "Select * from tbEmpregados";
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
                                retorno.Add(DB2EmpregadoBase(reader));
                            }
                        }
                    conn.Close();
                    }
                }
            return retorno;
        }
        public EmpregadoBase GetEmpregadoBasesByCodigo(int codigo)
        {
            EmpregadoBase retorno = new EmpregadoBase();
            string sql = "Select * from tbEmpregados Where codigo = @Codigo ";
            
            using (SqlConnection conn = dbBase.Conexao)
            {
                using (SqlCommand command = new SqlCommand())
                {
                    command.Connection = conn;
                    command.CommandText = sql;
                    command.Parameters.AddWithValue("@Codigo", codigo);
                    conn.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            retorno = DB2EmpregadoBase(reader);
                        }
                    }
                    conn.Close();
                }
            }
            return retorno;
        }
        public List<EmpregadoBase> GetEmpregadoBasesByEmpresa(int codigo)
        {
            List<EmpregadoBase> retorno = new List<EmpregadoBase>();
            string sql = "Select * from tbEmpregados where CodigoEmpresa = @CODIGOEMPRESA";
            using (SqlConnection conn = dbBase.Conexao)
            {
                using (SqlCommand command = new SqlCommand())
                {
                    command.Connection = conn;
                    command.CommandText = sql;
                    command.Parameters.AddWithValue("@CODIGOEMPRESA", codigo);
                    conn.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            retorno.Add(DB2EmpregadoBase(reader));
                        }
                    }
                    conn.Close();
                }
            }
            return retorno;
        }
        public List<EmpregadoBase> GetEmpregadoPesquisa(List<CriterioPesquisa> criterios)
        {
            List<EmpregadoBase> retorno = new List<EmpregadoBase>();
            string sql = "Select * from tbEmpregados Where 1=1 " + dbBase.GetStringCriteriosPesquisa(criterios);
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
                            retorno.Add(DB2EmpregadoBase(reader));
                        }
                    }
                    conn.Close();
                }
            }
            return retorno;
        }
        public int InsertEmpregado(EmpregadoBase empregado)
        {
            string sql = @"INSERT INTO tbEmpregados (nome, IsAtivo, Sexo, Idade, Salario, CodigoDepartamento, CodigoEmpresa) 
                               OUTPUT INSERTED.CODIGO 
                           VALUES (@NOME, @ISATIVO, @SEXO, @IDADE, @SALARIO, @CODIGODEPARTAMENTO, @CODIGOEMPRESA)";

            using (SqlConnection conn = dbBase.Conexao)
            {
                using (SqlCommand command = new SqlCommand())
                {
                    command.Connection = conn;
                    command.CommandText = sql;
                    command.Parameters.AddWithValue("@NOME", empregado.Nome);
                    command.Parameters.AddWithValue("@ISATIVO", empregado.IsAtivo);
                    command.Parameters.AddWithValue("@SEXO", empregado.Sexo);
                    command.Parameters.AddWithValue("@IDADE", empregado.Idade);
                    command.Parameters.AddWithValue("@SALARIO", empregado.Salario);
                    command.Parameters.AddWithValue("@CODIGODEPARTAMENTO", empregado.CodigoDepartamento);
                    command.Parameters.AddWithValue("@CODIGOEMPRESA", empregado.CodigoEmpresa);
                    conn.Open();
                    empregado.Codigo = (int)command.ExecuteScalar();
                    conn.Close();
                }
            }
            return empregado.Codigo;
        }
        public void UpdateEmpregado(EmpregadoBase empregado)
        {
            string sql = @"Update tbEmpregados
                           Set Nome = @NOME,
                            IsAtivo = @ISATIVO,
                               Sexo = @SEXO,
                              Idade = @IDADE,
                            Salario = @SALARIO,
                 CodigoDepartamento = @CODIGODEPARTAMENTO,
                      CodigoEmpresa = @CODIGOEMPRESA
                       Where Codigo = @CODIGO;";

            using (SqlConnection conn = dbBase.Conexao)
            {
                using (SqlCommand command = new SqlCommand())
                {
                    command.Connection = conn;
                    command.CommandText = sql;
                    command.Parameters.AddWithValue("@NOME", empregado.Nome);
                    command.Parameters.AddWithValue("@ISATIVO", empregado.IsAtivo);
                    command.Parameters.AddWithValue("@SEXO", empregado.Sexo);
                    command.Parameters.AddWithValue("@IDADE", empregado.Idade);
                    command.Parameters.AddWithValue("@SALARIO", empregado.Salario);
                    command.Parameters.AddWithValue("@CODIGODEPARTAMENTO", empregado.CodigoDepartamento);
                    command.Parameters.AddWithValue("@CODIGOEMPRESA", empregado.CodigoEmpresa);
                    command.Parameters.AddWithValue("@CODIGO", empregado.Codigo);
                    conn.Open();
                    command.ExecuteNonQuery();
                    conn.Close();
                }
            }
        }
        public int DeleteEmpregado(int codigo)
        {
            string sql = @"Delete From tbEmpregados Where Codigo = @CODIGO;";
            using (SqlConnection conn = dbBase.Conexao)
            {
                using (SqlCommand command = new SqlCommand())
                {
                    command.Connection = conn;
                    command.CommandText = sql;
                    command.Parameters.AddWithValue("@CODIGO", codigo);
                    conn.Open();
                    command.ExecuteNonQuery();
                    conn.Close();
                }
            }
            return codigo;
        }
        public EmpregadoBase DB2EmpregadoBase(IDataReader reader)
        {
            return new EmpregadoBase()
            {
                Codigo = int.Parse(reader["Codigo"].ToString()),
                Nome = reader["Nome"].ToString(),
                IsAtivo = bool.Parse(reader["IsAtivo"].ToString()),
                Sexo = reader["Sexo"].ToString(),
                Idade = int.Parse(reader["Idade"].ToString()),
                Salario = double.Parse(reader["Salario"].ToString()),
                CodigoDepartamento = int.Parse(reader["CodigoDepartamento"].ToString()),
                CodigoEmpresa = int.Parse(reader["CodigoEmpresa"].ToString()),

            };
        }

    }
}
