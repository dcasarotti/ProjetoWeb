<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="CadastrarDepartamento.aspx.cs" Inherits="Empresa.WEB.CadastrarDepartamento" MasterPageFile="Master.Master" %>
<%@ MasterType VirtualPath="Master.Master" %>

<asp:Content runat="server" ID="ContentHead" ContentPlaceHolderID="head">
    <title>Cadastrar Departametos</title>
</asp:Content>
<asp:Content runat="server" ID="Contentbody" ContentPlaceHolderID="body">
    <h1 class="col-6 mx-auto py-3" Id="h1Titulo">Cadastrar Novo Departamento</h1>
    <div class="mx-auto py-3">
        <div class="card">
             <div class="card-body">
                 <div>
                     <label for="txtNome">Nome</label><br/>
                     <asp:TextBox ID="txtNome" CssClass="form-control" ClientIDMode="Static" runat="server"></asp:TextBox>
                 </div>
                 <div>
                     <label for="txtSigla">Sigla</label><br/>
                     <asp:TextBox ID="txtSigla" CssClass="form-control" ClientIDMode="Static" runat="server"></asp:TextBox>
                 </div>
                 <br />
                 <div>
                     <input type="checkbox" class="btn-check" id="chkAtivo" autocomplete="off" runat="server" ClientIDMode="Static">
                     <label class="btn btn-outline-primary" for="chkAtivo">Ativo</label><br>
                 </div>
                 <br />
                 <button class="btn btn-primary">Salvar</button>
             </div>
        </div>
    </div>
</asp:Content>
