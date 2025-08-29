using Departamento.DAO;
using Depatamento.Classes;
using Empregado.Classes;
using Empregado.DAO;
using Empresa.DAO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;


namespace Empresa.WEB
{
    public partial class Empregados : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            var empregados = GetEmpregados();
            ApresentarTela(empregados);

        }
        private void ApresentarTela(List<EmpregadoBase> empregados)
        {
            StringBuilder sb = new StringBuilder();

            foreach (var empregado in empregados)
            {
                sb.AppendLine($@"   <tr id='trEmpregado{empregado.Codigo}'>
                                        <td>{empregado.Codigo}</td>
                                        <td>{empregado.Nome}</td>
                                        <td><i class=""fa-solid fa-circle {(empregado.IsAtivo ? "text-success" : "text-danger")}""></i></td>                                        
                                        <td>{empregado.Sexo}</td>   
                                        <td>{empregado.Idade}</td>   
                                        <td>{empregado.Salario}</td>
                                        <td>{empregado.Departamento.Nome}</td>                                        
                                        <td>{empregado.Empresa.Nome}</td>
                                        <td>
                                            <a class='btn btn-primary' href='CadastrarEmpregado.aspx?codigo={empregado.Codigo}'>Visualizar</a>
                                            <button type='button' class='btn btn-danger btn-excluir' data-codigo='{empregado.Codigo}'>Excluir</a>
                                        </td>
                                    </tr>");
            }
            ltrMensagem.Text = sb.ToString();
        }

        public List<EmpregadoBase> GetEmpregados()
        {
            List<EmpregadoBase> empregados = new List<EmpregadoBase>();
            if (!Page.IsPostBack)
            {
                empregados = new EmpregadoBaseDAO().GetEmpregadoBases();
            }
            else
            {
                var criterios = GetCriterios();
                empregados = new EmpregadoBaseDAO().GetEmpregadoPesquisa(criterios);
            }
            return empregados;
        }
        public List<CriterioPesquisa> GetCriterios()
        {
            List<CriterioPesquisa> criterios = new List<CriterioPesquisa>();
            if (!String.IsNullOrWhiteSpace(txtCodigo.Text))
                criterios.Add(new CriterioPesquisa() { CampoDb = "Codigo", Operador = Operadores.Igual, Valor = txtCodigo.Text });

            if (!String.IsNullOrWhiteSpace(txtNome.Text))
                criterios.Add(new CriterioPesquisa() { CampoDb = "Nome", Operador = Operadores.Like, Valor = $"'%{txtNome.Text}%'" });

            if (!String.IsNullOrWhiteSpace(ddlAtivo.SelectedValue))
                criterios.Add(new CriterioPesquisa() { CampoDb = "IsAtivo", Operador = Operadores.Igual, Valor = ddlAtivo.SelectedValue });

            if (!String.IsNullOrWhiteSpace(ddlSexo.SelectedValue))
                criterios.Add(new CriterioPesquisa() { CampoDb = "Sexo", Operador = Operadores.Igual, Valor = $"'{ddlSexo.SelectedValue}'"  });

            if (!String.IsNullOrWhiteSpace(txtSalario.Text))
                criterios.Add(new CriterioPesquisa() { CampoDb = "Salario", Operador = Operadores.Igual, Valor = txtSalario.Text});

            if (!String.IsNullOrWhiteSpace(txtIdade.Text))
                criterios.Add(new CriterioPesquisa() { CampoDb = "Idade", Operador = Operadores.Igual, Valor = txtIdade.Text });

            return criterios;
        }

    }
}