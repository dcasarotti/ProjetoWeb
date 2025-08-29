using Departamento.DAO;
using Depatamento.Classes;
using Empresa.Classes;
using Empresa.DAO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Empregado.Classes
{
    public class EmpregadoBase
    {
        private DepartamentoBase _departamento;
        private EmpresaBase _empresa;
        public int Codigo { get; set; }
        public string Nome { get; set; }
        public bool IsAtivo { get; set; }
        public string Sexo  { get; set; }
        public int Idade { get; set; }
        public double Salario { get; set; }
        public int CodigoDepartamento { get; set; }
        public int CodigoEmpresa { get; set; }
        public DepartamentoBase Departamento
        {
            get
            {
                if(_departamento == null || _departamento.Codigo != CodigoDepartamento)
                    _departamento = new DepartamentoBaseDAO().GetDepartamentoBasesByCodigo(CodigoDepartamento);
                return _departamento;
            }
            
        }
        public EmpresaBase Empresa
        {
            get
            {
                if (_empresa == null || _empresa.Codigo != CodigoEmpresa)
                    _empresa = new EmpresaBaseDAO().GetEmpresaBasesByCodigo(CodigoEmpresa);
                return _empresa;
            }

        }

    }
}
