<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Departamentos.aspx.cs" Inherits="Empresa.WEB.Departamentos" MasterPageFile="Master.Master" %>
<%@ MasterType VirtualPath="Master.Master" %>

<asp:Content runat="server" ID="ContentHead" ContentPlaceHolderID="head">
    <title>Departamentos</title>
</asp:Content>
<asp:content runat="server" ID="ContentBody" ContentPlaceHolderID="body">
    <h1  class="col-6 mx-auto py-3" Id="h1Titulo">Dados de Departamentos</h1>
    <div class="mx-auto" style="border-radius: 10px;">
        <div class="row">
            <div class="col">
                <label for="txtCodigo">Código</label><br />
                <asp:TextBox ID="txtCodigo" CssClass="form-control" runat="server" ClientIDMode="Static"></asp:TextBox>
            </div>
            <div class="col">
                <label for="txtNome">Nome</label><br />
                <asp:TextBox ID="txtNome" CssClass="form-control" runat="server" ClientIDMode="Static"></asp:TextBox>
            </div>
            <div class="col">
                <label for="txtSigla">Sigla</label><br />
                <asp:TextBox ID="txtSigla" CssClass="form-control" runat="server" ClientIDMode="Static"></asp:TextBox>
            </div>
            <div class="col">
                <label for="ddlAtivo">Ativo</label><br />
                <asp:DropDownList ID="ddlAtivo" CssClass="form-select" runat="server" ClientIDMode="Static">
                    <asp:ListItem Text="" Value=""></asp:ListItem>
                    <asp:ListItem Text="Sim" Value="1"></asp:ListItem>
                    <asp:ListItem Text="Não" Value="0"></asp:ListItem>
                </asp:DropDownList>
            </div>
        </div>
        <div class="py-3">
            <button class="btn btn-primary">Pesquisar</button>
        </div>
        <table class="table table-striped" style="border-radius: 10px;">
            <caption>Departamentos</caption>
            <thead>
                <tr>
                    <th>Codigo</th>
                    <th>Nome</th>
                    <th>Sigla</th>
                    <th>Ativo</th>
                    <th>Ações</th>
                </tr>
            </thead>
            <tbody>
                <asp:Literal ID="ltrMensagem" runat="server"></asp:Literal>
            </tbody>
        </table>
    </div>
</asp:content>
<asp:content runat="server" ID="ContentScripts" ContentPlaceHolderID="scripts">
    <script>
        $(function ()
        {
            $(".btn-excluir").click(function ()
            {
                if (confirm("Deseja realmente excluir esse departamento"))
                {
                    let btn = $(this);
                    let codigodepartamento = parseInt(btn.data("codigo"));
                    $.ajax({
                        url: "Ajax.aspx/DeletarDepartamento",
                        type: "POST",
                        contentType: "application/json; charset=utf-8",
                        data: JSON.stringify({ codigo: codigodepartamento}),
                        success: function () {
                            $(`#trDepartamento${codigodepartamento}`).fadeOut(300, function () {
                                $(`#trDepartamento${codigodepartamento}`).remove();
                            });
                        }
                    })
                } 
            })
        })
    </script>
</asp:content>
