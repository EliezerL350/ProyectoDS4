<%@ Page Title="" Language="C#" MasterPageFile="~/AdminMaster.Master" AutoEventWireup="true" CodeBehind="DeclaracionesPendientes.aspx.cs" Inherits="GestionDeActividades.Admin.DeclaracionesPendientes" %>
<asp:Content ContentPlaceHolderID="MainContent" runat="server">

<h2>Declaraciones Pendientes</h2>

<asp:GridView ID="gvPendientes" runat="server"
    AutoGenerateColumns="false"
    DataKeyNames="id_declaracion"
    OnRowCommand="gvPendientes_RowCommand">

    <Columns>
        <asp:BoundField DataField="declaracion" HeaderText="Declaración" />
        <asp:BoundField DataField="cliente" HeaderText="Cliente" />
        <asp:BoundField DataField="fecha_solicitud" HeaderText="Fecha Solicitud" />

        <asp:ButtonField Text="Finalizar"
            CommandName="Finalizar"
            ButtonType="Button" />
    </Columns>
</asp:GridView>

<asp:Label ID="lblMensaje" runat="server" />

</asp:Content>

