using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Depatamento.Classes
{
    public class DepartamentoBase
    {
        public int Codigo { get; set; }
        public String Nome { get; set; }
        public bool IsAtivo { get; set; }
        public String Sigla { get; set; }
    }
}
