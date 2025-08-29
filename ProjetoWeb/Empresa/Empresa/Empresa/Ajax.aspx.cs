using Empresa.DAO;
using Departamento.DAO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;
using Empregado.DAO;

namespace Empresa.WEB
{
    public partial class Ajax : System.Web.UI.Page
    {
        [WebMethod] 
        public static int DeletarEmpresa(int codigo)
        {
            new EmpresaBaseDAO().DeleteEmpresa(codigo);
            return codigo;
        }

        [WebMethod]
        public static int DeletarDepartamento(int codigo)
        {
            new DepartamentoBaseDAO().DeleteDepartamento(codigo);
            return codigo;
        }
        [WebMethod]
        public static int DeletarEmpregado(int codigo)
        {
            new EmpregadoBaseDAO().DeleteEmpregado(codigo);
            return codigo;
        }
    }
}