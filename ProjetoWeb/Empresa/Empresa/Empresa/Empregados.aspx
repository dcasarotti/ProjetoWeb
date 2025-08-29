<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Empregados.aspx.cs" Inherits="Empresa.WEB.Empregados" MasterPageFile="Master.Master"%>
<%@ MasterType VirtualPath="Master.Master" %>

<asp:Content runat="server" ID="ContentHead" ContentPlaceHolderID="head">
    <title>Empregado Empresa</title>
</asp:Content>
<asp:content runat="server" ID="ContentBody" ContentPlaceHolderID="body">
    <h1  class="col-6 mx-auto py-3" Id="h1Titulo">Dados de Empregados</h1>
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
                <div class="col">
                    <label for="ddlAtivo">Ativo</label><br />
                    <asp:DropDownList ID="ddlAtivo" CssClass="form-select" runat="server" ClientIDMode="Static">
                        <asp:ListItem Text="" Value=""></asp:ListItem>
                        <asp:ListItem Text="Sim" Value="1"></asp:ListItem>
                        <asp:ListItem Text="Não" Value="0"></asp:ListItem>
                    </asp:DropDownList>
                </div>
            </div>
            <br />
            <div class="col">
                <label for="ddlSexo">Sexo</label><br />
                <asp:DropDownList ID="ddlSexo" CssClass="form-select" runat="server" ClientIDMode="Static">
                    <asp:ListItem Text="" Value=""></asp:ListItem>
                    <asp:ListItem Text="M" Value="M"></asp:ListItem>
                    <asp:ListItem Text="F" Value="F"></asp:ListItem>
                </asp:DropDownList>
            </div>
            <div class="col">
                <label for="txtIdade">Idade</label><br />
                <asp:TextBox ID="txtIdade" TextMode="Number" CssClass="form-control" runat="server" ClientIDMode="Static"></asp:TextBox>
            </div>
            <div class="col">
                <label for="txtSalario">Salario</label><br />
                <asp:TextBox ID="txtSalario" TextMode="Number" CssClass="form-control" runat="server" ClientIDMode="Static"></asp:TextBox>
            </div>
            <div class="col">
                <label for="txtEmpresa">Empresa</label><br />
                <asp:TextBox ID="txtEmpresa" CssClass="form-control" runat="server" ClientIDMode="Static"></asp:TextBox>
            </div>
            <div class="col">
                <label for="txtDepartamento">Departamento</label><br />
                <asp:TextBox ID="txtDepartamento" CssClass="form-control" runat="server" ClientIDMode="Static"></asp:TextBox>
            </div>            
        </div>
        <div class="py-3">
            <button class="btn btn-primary">Pesquisar</button>
        </div>
        <table class="table table-striped" style="border-radius: 10px;">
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