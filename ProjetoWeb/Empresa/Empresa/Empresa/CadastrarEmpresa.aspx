<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="CadastrarEmpresa.aspx.cs" Inherits="Empresa.WEB.CadastrarEmpresa" MasterPageFile="Master.Master" %>
<%@ MasterType VirtualPath="Master.Master" %>

<asp:Content runat="server" ID="ContentHead" ContentPlaceHolderID="head">
    <title>Cadastrar Empresa</title>
</asp:Content>
<asp:Content runat="server" ID="ContentBody" ContentPlaceHolderID="body">
        <h1 class="col-6 mx-auto py-3" Id="h1Titulo">Cadastrar Nova Empresa</h1>
        <div class="mx-auto py-3">
            <div class="card">
                <div class="card-body" >
                    <div>
                        <label for="txtNome">Nome</label><br/>
                        <asp:TextBox ID="txtNome" CssClass="form-control" ClientIDMode="Static" runat="server"></asp:TextBox>
                    </div>
                    <div>
                        <label for="txtCnpj">Cnpj</label>
                        <asp:TextBox ID="txtCnpj" CssClass="form-control" ClientIDMode="Static" runat="server"></asp:TextBox>
                    </div>
                    <div>
                        <label for="ddlTipo">Tipo de Empresa</label>
                        <asp:DropDownList ID="ddlTipo" CssClass="form-control" runat="server"></asp:DropDownList>
                    </div>
                    <br />
                    <button class="btn btn-primary">Salvar</button>
                </div>
            </div>
            <asp:Literal ID="ltrEmpregados" runat="server"></asp:Literal>
        </div>
</asp:Content>
<asp:content runat="server" ID="ContentScripts" ContentPlaceHolderID="scripts">
    <script>
        $(function ()
        {
            $(".btn-excluir").click(function ()
            {
                if (confirm("Deseja realmente excluir esse Empregado"))
                {
                    let btn = $(this);
                    let codigodeempregado = parseInt(btn.data("codigo"));
                    $.ajax({
                        url: "Ajax.aspx/DeletarEmpregado",
                        type: "POST",
                        contentType: "application/json; charset=utf-8",
                        data: JSON.stringify({ codigo: codigodeempregado }),
                        success: function () {
                            $(`#trEmpregado${codigodeempregado}`).fadeOut(300, function () {
                                $(`#trEmpregado${codigodeempregado}`).remove();
                            });
                        }
                    })
                } 
            })
        })
    </script>
</asp:content>


