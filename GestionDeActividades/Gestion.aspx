<%@ Page Title="Gestión"
    Language="C#"
    MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    CodeBehind="Gestion.aspx.cs"
    Inherits="GestionDeActividades.Gestion" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

<h3>Nueva Declaración</h3>
<hr />

<div class="row">
  <div class="col-md-4">

    <asp:Label Text="Fecha solicitud:" runat="server" />
    <asp:TextBox ID="txtFechaSolicitud" runat="server" TextMode="Date" CssClass="form-control" />

    <asp:Label Text="ETA:" runat="server" />
    <asp:TextBox ID="txtEta" runat="server" TextMode="Date" CssClass="form-control" />

    <asp:Label Text="Disponibilidad:" runat="server" />
    <asp:TextBox ID="txtDisponibilidad" runat="server" TextMode="Date" CssClass="form-control" />

    <asp:Label Text="Cliente:" runat="server" />
    <asp:TextBox ID="txtClienteDecl" runat="server" CssClass="form-control" />

    <asp:Label Text="Documento de embarque:" runat="server" />
    <asp:TextBox ID="txtDocEmbarqueDecl" runat="server" CssClass="form-control" />

    <asp:Label Text="Declaración:" runat="server" />
    <asp:TextBox ID="txtDeclaracionDecl" runat="server" CssClass="form-control" />

  </div>

  <div class="col-md-4">

    <asp:Label Text="OT:" runat="server" />
    <asp:TextBox ID="txtOT" runat="server" CssClass="form-control" TextMode="Number" />

    <asp:Label Text="Trámite especial 1:" runat="server" />
    <asp:TextBox ID="txtTramite1" runat="server" CssClass="form-control" />

    <asp:Label Text="Trámite especial 2:" runat="server" />
    <asp:TextBox ID="txtTramite2" runat="server" CssClass="form-control" />

    <asp:Label Text="Fecha finalización:" runat="server" />
    <asp:TextBox ID="txtFechaFinDecl" runat="server" TextMode="Date" CssClass="form-control" />

    <asp:Label Text="Observaciones:" runat="server" />
    <asp:TextBox ID="txtObsDecl" runat="server"
        TextMode="MultiLine" Rows="3" CssClass="form-control" />

    <br />
    <asp:Button ID="btnGuardarDeclaracion" runat="server"
        Text="Guardar Declaración"
        CssClass="btn btn-success"
        OnClick="btnGuardarDeclaracion_Click" />

    <asp:Label ID="lblMsgDecl" runat="server" />

  </div>
</div>

    <h3>Seleccionar Declaración</h3>
    <hr />

    <asp:Label Text="Declaración:" runat="server" />
    <asp:DropDownList ID="ddlDeclaracion" runat="server"
        CssClass="form-control"
        AutoPostBack="true"
        OnSelectedIndexChanged="ddlDeclaracion_SelectedIndexChanged">
    </asp:DropDownList>

    <h3>Nueva Gestión</h3>
<hr />

<!-- FORMULARIO -->
<div class="row">
    <div class="col-md-6">

        <asp:Label Text="Fecha inicio:" runat="server" />
        <asp:TextBox ID="txtFechaInicio" runat="server" TextMode="Date" CssClass="form-control" />

        <asp:Label Text="Categoría:" runat="server" />
        <asp:TextBox ID="txtCategoria" runat="server" CssClass="form-control" />

        <asp:Label Text="Cantidad de líneas:" runat="server" />
        <asp:TextBox ID="txtCantidadLineas" runat="server" CssClass="form-control" TextMode="Number" />

        <asp:Label Text="Observaciones:" runat="server" />
        <asp:TextBox ID="txtObservaciones" runat="server"
            TextMode="MultiLine" Rows="3" CssClass="form-control" />

        <br />
        <asp:Button ID="btnGuardar" runat="server"
            Text="Guardar Gestión"
            CssClass="btn btn-primary"
            OnClick="btnGuardar_Click" />

        <br /><br />
        <asp:Label ID="lblMensaje" runat="server" />
    </div>
</div>

<hr />

<!-- GRID DE GESTIONES -->
<div class="row">
    <div class="col-md-12">
        <h4>Gestiones registradas</h4>

        <asp:GridView ID="gvGestiones" runat="server"
            CssClass="table table-striped table-bordered"
            AutoGenerateColumns="true">
        </asp:GridView>
    </div>
</div>





</asp:Content>

