<%@ Page Title="Declaraciones"
    Language="C#"
    MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    CodeBehind="Declaraciones.aspx.cs"
    Inherits="GestionDeActividades.Declaraciones" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

<h2>Listado de Declaraciones</h2>
<hr />

<asp:GridView ID="gvDeclaraciones" runat="server"
    CssClass="table table-striped"
    AutoGenerateColumns="False"
    DataKeyNames="id_declaracion"
    OnRowEditing="gvDeclaraciones_RowEditing"
    OnRowUpdating="gvDeclaraciones_RowUpdating"
    OnRowCancelingEdit="gvDeclaraciones_RowCancelingEdit"
    OnRowDeleting="gvDeclaraciones_RowDeleting"
    OnRowDataBound="gvDeclaraciones_RowDataBound">


    <Columns>

        <asp:BoundField DataField="fecha_solicitud" HeaderText="Fecha Solicitud"
            DataFormatString="{0:yyyy-MM-dd}" />

        <asp:BoundField DataField="cliente" HeaderText="Cliente" />

        <asp:BoundField DataField="declaracion" HeaderText="Declaración" />

        <asp:BoundField DataField="documento_de_embarque" HeaderText="Doc. Embarque" />

        <asp:BoundField DataField="ot" HeaderText="OT" />

        <asp:BoundField DataField="observaciones" HeaderText="Observaciones" />

        <asp:BoundField DataField="estado" HeaderText="Estado" ReadOnly="true" />

        <asp:CommandField ShowEditButton="true" ShowDeleteButton="true" />

    </Columns>
</asp:GridView>

<asp:Label ID="lblMensaje" runat="server" CssClass="text-success"></asp:Label>

</asp:Content>

