<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Index.aspx.cs" Inherits="Empresa.WEB.Index" MasterPageFile="Master.Master" %>
<%@ MasterType VirtualPath="Master.Master" %>

<asp:Content runat="server" ID="ContentHead" ContentPlaceHolderID="head">
    <title>Empresa Treinamento</title>
</asp:Content>
<asp:Content runat="server" ID="ContentBody" ContentPlaceHolderID="body">
        <h1  class="col-6 mx-auto py-3" id="h1Titulo">Dados de Empresas</h1>
        <div class="col-auto mx-auto" style="border-radius: 10px;">
            <table class="table table-striped-columns table-hover caption-top">
                <caption>Empresas</caption>
                <thead>
                    <tr>
                        <th>Codigo</th>
                        <th>Nome</th>
                        <th>Cnpj</th>
                        <th>Tipo Empresa</th>
                        <th >Ações</th>
                    </tr>
                </thead>
                <tbody>
                    <asp:Literal ID="ltrMensagem" runat="server"></asp:Literal>
                </tbody>
            </table>
        </div>
</asp:Content>
<asp:Content runat="server" ID="ContentScripts" ContentPlaceHolderID="scripts">
    <script>
        $(function ()
        {
            $(".btn-excluir").click(function ()
            {
                if (confirm("Deseja realmente excluir essa empresa")) {
                    let btn = $(this);
                    let codigoempresa = parseInt(btn.data("codigo"));
                    $.ajax({
                        url: "Ajax.aspx/DeletarEmpresa", 
                        type: "POST",
                        contentType: "application/json; charset=utf-8",
                        data: JSON.stringify({ codigo: codigoempresa }),
                        success: function () {
                            $(`#trEmpresa${codigoempresa}`).fadeOut(function () {
                                $(`#trEmpresa${codigoempresa}`).remove();
                            });                            
                        }

                    })
                }
            })
        })
    </script>
</asp:Content>



