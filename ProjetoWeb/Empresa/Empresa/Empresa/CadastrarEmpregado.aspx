<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="CadastrarEmpregado.aspx.cs" Inherits="Empresa.WEB.CadastrarEmpregado" MasterPageFile="Master.Master" %>
<%@ MasterType VirtualPath="Master.Master" %>

<asp:Content runat="server" ID="ContentHead" ContentPlaceHolderID="head">
    <title>Cadastrar Departametos</title>
</asp:Content>
<asp:Content runat="server" ID="Contentbody" ContentPlaceHolderID="body">
    <h1 class="col-6 mx-auto py-3" style="font-weight: normal">Cadastrar Novo Empregado</h1>
    <div class="mx-auto py-3">
        <div class="card">
             <div class="card-body">
                 <div>
                     <label for="txtEmpresa">Empresa</label><br/>
                     <asp:TextBox ID="txtEmpresa" CssClass="form-control" ClientIDMode="Static" runat="server" ReadOnly="true"></asp:TextBox>
                     <asp:HiddenField ID="hfCodigoEmpresa" runat="server" />
                 </div>
                 <div>
                     <label for="txtNome">Nome</label><br/>
                     <asp:TextBox ID="txtNome" CssClass="form-control" ClientIDMode="Static" runat="server"></asp:TextBox>
                 </div>
                 <div>
                     <label for="ddlDepartamentos">Departamentos</label><br/>
                     <asp:DropDownList ID="ddlDepartamentos" CssClass="form-select" runat="server"></asp:DropDownList>
                 </div>
                 <div>
                     <label for="ddlSexo">Sexo</label><br/>
                     <asp:DropDownList ID="ddlSexo" CssClass="form-select" runat="server">
                         <asp:ListItem Text="" Value=""></asp:ListItem>
                         <asp:ListItem Text="M" Value="M"></asp:ListItem>
                         <asp:ListItem Text="F" Value="F"></asp:ListItem>
                     </asp:DropDownList>
                 </div>
                 <div>
                     <label for="txtIdade">Idade</label><br/>
                     <asp:TextBox ID="txtIdade" Text="" CssClass="form-control" ClientIDMode="Static" runat="server"></asp:TextBox>
                 </div>
                 <div>
                     <label for="txtSalario">Salario</label><br/>
                     <asp:TextBox ID="txtSalario" Text="" Step="0.01" CssClass="form-control" ClientIDMode="Static" runat="server"></asp:TextBox>
                 </div><br />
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

