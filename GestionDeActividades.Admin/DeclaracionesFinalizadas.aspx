<%@ Page Title="" Language="C#" MasterPageFile="~/AdminMaster.Master" AutoEventWireup="true" CodeBehind="DeclaracionesFinalizadas.aspx.cs" Inherits="GestionDeActividades.Admin.DeclaracionesFinalizadas" %>
<asp:Content ContentPlaceHolderID="MainContent" runat="server">

<h2>Declaraciones Finalizadas</h2>

<asp:GridView ID="gvFinalizadas" runat="server"
    AutoGenerateColumns="false"
    DataKeyNames="id_declaracion"
    OnSelectedIndexChanged="gvFinalizadas_SelectedIndexChanged">

    <Columns>
        <asp:BoundField DataField="declaracion" HeaderText="Declaración" />
        <asp:BoundField DataField="cliente" HeaderText="Cliente" />
        <asp:BoundField DataField="fecha_finalizacion" HeaderText="Finalizada" />
        <asp:CommandField ShowSelectButton="true" SelectText="Ver Gestiones" />
    </Columns>
</asp:GridView>

<asp:GridView ID="gvGestiones" runat="server" AutoGenerateColumns="true" />

</asp:Content>

