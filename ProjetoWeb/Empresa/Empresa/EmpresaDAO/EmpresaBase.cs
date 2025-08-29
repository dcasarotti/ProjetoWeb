using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Empresa.Classes
{
    public class EmpresaBase
    {
        public int Codigo { get; set; }
        public string Nome { get; set; }
        public string Cnpj { get; set; }
        public TipoEmpresa Tipo { get; set; }
    }
    public enum TipoEmpresa
    {
        MEI,
        EI,
        SLU,
        LTDA,
        SA,
        SS
    }
}
