using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Departamento.DAO;
using Depatamento.Classes;
using Empregado.Classes;
using Empregado.DAO;
using Empresa.Classes;
using Empresa.DAO;

namespace Empresa.WEB
{
    public partial class CadastrarEmpregado : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            int codigo = Request.QueryString["codigo"] != null ? int.Parse(Request.QueryString["codigo"]): 0;            
            if (!Page.IsPostBack)
            {
                PrepararCampos();
                if (codigo != 0)
                {
                    PreencherCampos(codigo);
                }
                else
                {
                    int codigoempresa = Request.QueryString["empresa"] != null ? int.Parse(Request.QueryString["empresa"]) : 0;

                    if (codigoempresa == 0)
                        throw new Exception("Não é possivel cadastrar empregado sem seleciaar uma empresa!");
                    
                    EmpresaBase empresa = new EmpresaBaseDAO().GetEmpresaBasesByCodigo(codigoempresa);
                    hfCodigoEmpresa.Value = empresa.Codigo.ToString();
                    txtEmpresa.Text = empresa.Nome.ToString();
                }
            }
            else
            {
                if (codigo != 0)
                {
                    Update(codigo);
                }
                else
                {
                    Insert();
                }
                string retorno = Request.QueryString["empresa"] != null ? "CadastrarEmpresa.aspx?codigo=" + int.Parse(Request.QueryString["empresa"]) : "Empregados.aspx";
                Response.Redirect(retorno);
            }
        }
        private void PreencherCampos(EmpregadoBase empregado)
        {
            empregado.CodigoDepartamento = int.Parse(ddlDepartamentos.SelectedValue);
            empregado.CodigoEmpresa = int.Parse(hfCodigoEmpresa.Value);
            empregado.IsAtivo = chkAtivo.Checked;
            empregado.Nome = txtNome.Text;
            empregado.Salario = double.Parse(txtSalario.Text);
            empregado.Idade = int.Parse(txtIdade.Text);
            empregado.Sexo = ddlSexo.SelectedValue;
        }
        private void Insert()
        {
            EmpregadoBase empregado = new EmpregadoBase();
            PreencherCampos(empregado);
            new EmpregadoBaseDAO().InsertEmpregado(empregado);
        }
        private void Update(int codigo)
        {
            EmpregadoBase empregado = new EmpregadoBaseDAO().GetEmpregadoBasesByCodigo(codigo);
            PreencherCampos(empregado);
            new EmpregadoBaseDAO().UpdateEmpregado(empregado);
        }
        private void PreencherCampos(int codigo)
        {
            EmpregadoBase empregado = new EmpregadoBaseDAO().GetEmpregadoBasesByCodigo(codigo);

            if(empregado == null)
            {
                throw new Exception("Empregado inexistente!");
            }
            txtEmpresa.Text = empregado.Empresa.Nome;
            txtNome.Text = empregado.Nome;
            txtSalario.Text = empregado.Salario.ToString("N2");
            ddlDepartamentos.SelectedValue = empregado.CodigoDepartamento.ToString();
            ddlSexo.SelectedValue = empregado.Sexo.ToString();
            chkAtivo.Checked = empregado.IsAtivo;
            hfCodigoEmpresa.Value = empregado.CodigoEmpresa.ToString();            
        }
        private void PrepararCampos()
        {
            List<DepartamentoBase> departamentos = new DepartamentoBaseDAO().GetDepartamentoBases();
            foreach (var departamento in departamentos)
            {
                ddlDepartamentos.Items.Add(new ListItem(departamento.Nome, departamento.Codigo.ToString()));
            }
            ddlDepartamentos.Items.Insert(0, new ListItem());
        }
    }
}