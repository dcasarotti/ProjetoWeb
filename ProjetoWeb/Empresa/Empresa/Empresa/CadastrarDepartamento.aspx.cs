using Departamento.DAO;
using Depatamento.Classes;
using Empresa.DAO;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;


namespace Empresa.WEB
{
    public partial class CadastrarDepartamento : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            int codigo = Request.QueryString["codigo"] != null ? int.Parse(Request.QueryString["codigo"].ToString()) : 0;
            if (!IsPostBack)
            {
                if(codigo != 0)
                {
                    PreencherCampos(codigo);
                }

            }
            else
            {
                DepartamentoBase departamento = new DepartamentoBase();
                if(codigo != 0)
                {
                    Update(codigo); 
                }
                else
                {
                    Insert();
                }
                Response.Redirect("Departamentos.aspx");
            }
        }
        public void PreencherCampos(int codigo)
        {
            DepartamentoBase departamento = new DepartamentoBaseDAO().GetDepartamentoBasesByCodigo(codigo);

            if (departamento == null)
                throw new Exception("Departamento não encontrado");

            txtNome.Text = departamento.Nome;
            txtSigla.Text = departamento.Sigla;
            chkAtivo.Value = departamento.IsAtivo.ToString();

        }
        private void Insert()
        {
            DepartamentoBase departamento = new DepartamentoBase();
            PreencherCampos(departamento);
            new DepartamentoBaseDAO().InsertDepartamento(departamento);
        }
        private void Update(int codigo)
        {
            DepartamentoBase departamento = new DepartamentoBaseDAO().GetDepartamentoBasesByCodigo(codigo);
            PreencherCampos(departamento);
            new DepartamentoBaseDAO().UpdateDepartamento(departamento);
        }
        public int DeleteDepartamento(int codigo)
        {
            string sql = @"Delete From tbDepartamentos Where Codigo = @Codigo;";

            using (SqlConnection conn = dbBase.Conexao)
            {
                using (SqlCommand command = new SqlCommand())
                {
                    command.Connection = conn;
                    command.CommandText = sql;
                    command.Parameters.AddWithValue("@Codigo", codigo);

                    conn.Open();
                    command.ExecuteNonQuery();
                    conn.Close();
                }
            }
            return codigo;
        }

        private void PreencherCampos(DepartamentoBase departamento)
        {
            departamento.Nome = txtNome.Text;
            departamento.Sigla = txtSigla.Text;
            departamento.IsAtivo = chkAtivo.Checked;
        }

    }
}