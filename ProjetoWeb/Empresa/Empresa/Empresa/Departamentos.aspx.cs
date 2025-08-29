using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Departamento.DAO;
using Depatamento.Classes;
using Empresa.DAO;

namespace Empresa.WEB
{
    public partial class Departamentos : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            var departamentos = GetDepartamentos();
            ApresentarTabela(departamentos);
        }

        private void ApresentarTabela(List<DepartamentoBase> departamentos)
        {
            StringBuilder sb = new StringBuilder();

            foreach (var departamento in departamentos)
            {
                sb.AppendLine($@"   <tr id='trDepartamento{departamento.Codigo}'>
                                        <td>{departamento.Codigo}</td>
                                        <td>{departamento.Nome}</td>
                                        <td>{departamento.Sigla}</td>
                                        <td>{departamento.IsAtivo}</td>
                                        <td>
                                            <a class='btn btn-primary' href='CadastrarDepartamento.aspx?codigo={departamento.Codigo}'>Visualizar</a>
                                            <button type='button' class='btn btn-danger btn-excluir' data-codigo='{departamento.Codigo}'>Excluir</a>
                                        </td>
                                    </tr>");
            }
            ltrMensagem.Text = sb.ToString();
        }

        public List<DepartamentoBase> GetDepartamentos()
        {
            List<DepartamentoBase> departamentos = new List<DepartamentoBase>();
            if (!Page.IsPostBack)
            {
                departamentos = new DepartamentoBaseDAO().GetDepartamentoBases();
            }
            else
            {
                var criterios = GetCriterios();
                departamentos = new DepartamentoBaseDAO().GetDepartamentoPesquisa(criterios);
            }
            return departamentos;
        }
        public List<CriterioPesquisa> GetCriterios() 
        {
            List<CriterioPesquisa> criterios = new List<CriterioPesquisa>();
            if (!String.IsNullOrWhiteSpace(txtCodigo.Text))
                criterios.Add(new CriterioPesquisa() { CampoDb = "Codigo", Operador = Operadores.Igual, Valor = txtCodigo.Text });

            if (!String.IsNullOrWhiteSpace(txtNome.Text))
                criterios.Add(new CriterioPesquisa() { CampoDb = "Nome", Operador = Operadores.Like, Valor = $"'%{txtNome.Text}%'"});

            if (!String.IsNullOrWhiteSpace(txtSigla.Text))
                criterios.Add(new CriterioPesquisa() { CampoDb = "Sigla", Operador = Operadores.Like, Valor = $"'%{txtSigla.Text}%'" });

            if (!String.IsNullOrWhiteSpace(ddlAtivo.SelectedValue))
                criterios.Add(new CriterioPesquisa() { CampoDb = "IsAtivo", Operador = Operadores.Igual, Valor = ddlAtivo.SelectedValue});

            return criterios;
        }
    }
}