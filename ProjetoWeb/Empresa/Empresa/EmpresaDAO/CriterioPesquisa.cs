using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Empresa.DAO
{
    public class CriterioPesquisa
    {
        public string CampoDb {  get; set; }
        public Operadores Operador { get; set; }

        public string Valor { get; set; }
    }
    public enum Operadores
    {
        Igual,
        Diferente,
        Maior,
        Menor,
        MaiorIgual,
        MenorIgual,
        Like,
        NotLike,
        Exists,
        NotExists,
        In,
        NotIn
    }
}
