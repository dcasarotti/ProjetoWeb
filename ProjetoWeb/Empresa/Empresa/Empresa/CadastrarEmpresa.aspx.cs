using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Empregado.Classes;
using Empregado.DAO;
using Empresa.Classes;
using Empresa.DAO;


namespace Empresa.WEB
{
    public partial class CadastrarEmpresa : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            int codigo = Request.QueryString["codigo"] != null ? int.Parse(Request.QueryString["codigo"].ToString()) : 0;
            if (!IsPostBack)
            {
                PrepararCampos();
                if (codigo != 0)
                {
                    PreencherCampos(codigo);
                    GerarTabelaEmpregados(codigo);
                }
            }
            else
            {
                EmpresaBase empresa = new EmpresaBase();
                if(codigo != 0)
                {
                    Update(codigo); 
                }
                else
                {
                    Insert();
                }
                Response.Redirect("Index.aspx");
            }
        }
        public void PrepararCampos()
        {
            var tipos = Enum.GetValues(typeof(TipoEmpresa));
            foreach (var tipo in tipos)
            {
                ddlTipo.Items.Add(new ListItem(tipo.ToString(), ((int)tipo).ToString()));
            }
            ddlTipo.Items.Insert(0, new ListItem());
        }
        private void Insert()
        {
            EmpresaBase empresa = new EmpresaBase();
            PreencherDados(empresa);
            new EmpresaBaseDAO().InsertEmpresa(empresa);
        }
        private void Update(int codigo)
        {
            EmpresaBase empresa = new EmpresaBaseDAO().GetEmpresaBasesByCodigo(codigo);
            PreencherDados(empresa);
            new EmpresaBaseDAO().UpdateEmpresa(empresa);
        }
        public void PreencherCampos(int codigo)
        {
            EmpresaBase empresa = new EmpresaBaseDAO().GetEmpresaBasesByCodigo(codigo);

            if (empresa == null)
                throw new Exception("Empresa não encontrada");

            txtCnpj.Text = empresa.Cnpj;
            txtNome.Text = empresa.Nome;
            ddlTipo.SelectedValue = ((int)empresa.Tipo).ToString();

        }
        public void PreencherDados(EmpresaBase empresa)
        {
            empresa.Cnpj = txtCnpj.Text;
            empresa.Nome = txtNome.Text;
            empresa.Tipo = ddlTipo.SelectedValue == "" ? 0 : (TipoEmpresa)int.Parse(ddlTipo.SelectedValue);

        }
        private void GerarTabelaEmpregados(int codigo)
        {
            var empregados = new EmpregadoBaseDAO().GetEmpregadoBasesByEmpresa(codigo);
            StringBuilder sbTabela = new StringBuilder();
            sbTabela.AppendLine($@" <div class="" mx-auto"" style=""border-radius: 10px;"">
                                        <table class=""table table-striped"" style=""border-radius: 10px;"">
                                            <caption>Empregados</caption>
                                            <thead>
                                                <tr>
                                                    <th>Codigo</th>
                                                    <th>Nome</th>
                                                    <th>Ativo</th>
                                                    <th>Sexo</th>
                                                    <th>Idade</th>
                                                    <th>Salario</th>
                                                    <th>Departamento</th>
                                                    <th>Empresa</th>
                                                    <th>Ações</th>
                                                </tr>
                                            </thead>
                                            <tbody>");
            
            foreach(var empregado in empregados)
            {
                sbTabela.AppendLine($@" <tr id='trEmpregado{empregado.Codigo}'>
                                            <td>{empregado.Codigo}</td>
                                            <td>{empregado.Nome}</td>
                                            <td>{empregado.IsAtivo}</td>                                        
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
            sbTabela.AppendLine($@" </tbody>
                                    <tfoot>
                                        <tr>
                                            <td colspan='8'><a class='btn btn-primary' href='CadastrarEmpregado.aspx?empresa={codigo}'>Novo</a></td>
                                        </tr>                               
                                    </tfoot>
                                </table>
                            </div>
                        </div>");
            ltrEmpregados.Text = sbTabela.ToString();
        }
    }
}