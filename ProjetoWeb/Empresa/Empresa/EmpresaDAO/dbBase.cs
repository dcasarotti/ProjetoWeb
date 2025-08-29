using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Empresa.DAO
{
    public static class dbBase
    {
        public static SqlConnection Conexao
        {
            get
            {
                return new SqlConnection(@"server=MA379; uid = sa; pwd = Micro!9273; database = dbEmpresa; Connect Timeout = 10");
            }
        }

        public static string GetStringCriteriosPesquisa(List<CriterioPesquisa> criterios)
        {
            string sql = "";
            foreach(var criterio in criterios)
            {
                string operador = GetOperador(criterio.Operador);
                    sql +=  $" And { criterio.CampoDb} { operador} { criterio.Valor}";
                ;
            }
            return sql;
        }
        public static string GetOperador(Operadores operador)
        {
            switch (operador)
            {
                case Operadores.Igual:
                    return "=";
                    break;
                case Operadores.Diferente:
                    return "<>";
                    break;
                case Operadores.Maior:
                    return ">";
                    break;
                case Operadores.Menor:
                    return "<";
                    break;
                case Operadores.MaiorIgual:
                    return ">=";
                    break;
                case Operadores.MenorIgual:
                    return "<=";
                    break;
                case Operadores.Like:
                    return "like";
                    break;
                case Operadores.NotLike:
                    return "Not Like";
                    break;
                case Operadores.Exists:
                    return "Exists";
                    break;
                case Operadores.NotExists:
                    return "Not Exists";
                    break;
                case Operadores.In:
                    return "In";
                    break;
                case Operadores.NotIn:
                    return "Not In";
                    break;
                default:
                    throw new Exception("Operador Indefinido");
            }
        }

    }
}
