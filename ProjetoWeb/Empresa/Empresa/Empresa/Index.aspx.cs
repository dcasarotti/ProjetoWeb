using Empresa.Classes;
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
    public partial class Index : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            var empresas = new EmpresaBaseDAO().GetEmpresaBases();
            StringBuilder sb = new StringBuilder();

            foreach(var empresa in empresas)
            {
                sb.AppendLine($@"   <tr id='trEmpresa{empresa.Codigo}'>
                                        <td>{empresa.Codigo}</td>
                                        <td>{empresa.Nome}</td>
                                        <td>{empresa.Cnpj}</td>
                                        <td>{empresa.Tipo}</td>
                                        <td>
                                            <a class='btn btn-primary' href='CadastrarEmpresa.aspx?codigo={empresa.Codigo}'>Visualizar</a>
                                            <button type='button' class='btn btn-danger btn-excluir' data-codigo='{empresa.Codigo}'>Excluir</a>
                                        </td>
                                    </tr>");
            }
            ltrMensagem.Text = sb.ToString();
        }
        //public List<EmpresaBase> GetEmpresas()
        //{
        //    List<EmpresaBase> empresas = new List<EmpresaBase>();
        //    if (!Page.IsPostBack)
        //    {
        //        var tipos = Enum.GetValues(typeof(TipoEmpresa));
        //        foreach (var tipo in tipos)
        //        {
        //            ddlTipo.Items.Add(new ListItem(tipo.ToString(), ((int)tipo).ToString()));
        //        }
        //        ddlTipo.Items.Insert(0, new ListItem());
        //        empresas = new EmpresaBaseDAO().GetEmpresaBases();
        //    }
        //    else
        //    {
        //        var criterios = GetCriterios();
        //        empresas = new EmpresaBaseDAO().GetEmpresaPesquisa(criterios);
        //    }
        //    return empresas;
        //}
        //public List<CriterioPesquisa> GetCriterios()
        //{
        //    List<CriterioPesquisa> criterios = new List<CriterioPesquisa>();
        //    if (!String.IsNullOrWhiteSpace(txtNome.Text))
        //        criterios.Add(new CriterioPesquisa() { CampoDb = "Nome", Operador = Operadores.Like, Valor = $"'%{txtNome.Text}%'" });

        //    if (!String.IsNullOrWhiteSpace(txtCnpj.Text))
        //        criterios.Add(new CriterioPesquisa() { CampoDb = "Cnpj", Operador = Operadores.Igual, Valor = txtCnpj.Text });

        //    if (!String.IsNullOrWhiteSpace(ddlTipo.SelectedValue))
        //        criterios.Add(new CriterioPesquisa() { CampoDb = "Tipo", Operador = Operadores.Igual, Valor = ddlTipo.SelectedValue });

        //    return criterios;
        //}

    }
}