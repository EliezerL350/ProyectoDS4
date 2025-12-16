using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace GestionDeActividades
{
    public partial class Gestion : System.Web.UI.Page
    {
        string connStr = ConfigurationManager.ConnectionStrings["GestionDeActividades"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                CargarDeclaraciones();
            }
        }

        void CargarDeclaraciones()
        {
            using (SqlConnection con = new SqlConnection(connStr))
            {
                SqlCommand cmd = new SqlCommand(
                    "SELECT id_declaracion, declaracion FROM Declaracion", con);

                con.Open();
                ddlDeclaracion.DataSource = cmd.ExecuteReader();
                ddlDeclaracion.DataTextField = "declaracion";
                ddlDeclaracion.DataValueField = "id_declaracion";
                ddlDeclaracion.DataBind();
            }

            ddlDeclaracion.Items.Insert(0, new ListItem("-- Seleccione --", ""));
        }

        protected void ddlDeclaracion_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(ddlDeclaracion.SelectedValue))
            {
                CargarGestiones();
            }
        }

        void CargarGestiones()
        {
            using (SqlConnection con = new SqlConnection(connStr))
            {
                SqlCommand cmd = new SqlCommand(@"
            SELECT 
                fecha_inicio,
                categoria,
                cantidad_de_lineas,
                observaciones
            FROM Gestion
            WHERE id_declaracion = @id", con);

                cmd.Parameters.AddWithValue("@id", ddlDeclaracion.SelectedValue);

                con.Open();
                gvGestiones.DataSource = cmd.ExecuteReader();
                gvGestiones.DataBind();
            }
        }


        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(ddlDeclaracion.SelectedValue))
            {
                lblMensaje.Text = "Debe seleccionar una declaración";
                lblMensaje.CssClass = "text-danger";
                return;
            }

            using (SqlConnection con = new SqlConnection(connStr))
            {
                SqlCommand cmd = new SqlCommand(@"INSERT INTO Gestion (id_declaracion, fecha_inicio, categoria, cantidad_de_lineas, observaciones)
            VALUES (@id, @fecha, @cat, @cant, @obs)", con);

                cmd.Parameters.AddWithValue("@id", ddlDeclaracion.SelectedValue);
                cmd.Parameters.AddWithValue("@fecha", txtFechaInicio.Text);
                cmd.Parameters.AddWithValue("@cat", txtCategoria.Text);
                cmd.Parameters.AddWithValue("@cant", txtCantidadLineas.Text);
                cmd.Parameters.AddWithValue("@obs", txtObservaciones.Text);

                con.Open();
                cmd.ExecuteNonQuery();
            }

            lblMensaje.Text = "Gestión registrada correctamente";
            lblMensaje.CssClass = "text-success";

            CargarGestiones();
        }


        protected void btnGuardarDeclaracion_Click(object sender, EventArgs e)
        {
            int idNuevaDeclaracion;

            using (SqlConnection con = new SqlConnection(connStr))
            {
                SqlCommand cmd = new SqlCommand(@"
        INSERT INTO Declaracion
        (fecha_solicitud, eta, disponibilidad, cliente,
         documento_de_embarque, declaracion, ot,
         tramite_especial_1, tramite_especial_2,
         fecha_finalizacion, observaciones)
        OUTPUT INSERTED.id_declaracion
        VALUES
        (@fs, @eta, @disp, @cliente,
         @doc, @decl, @ot,
         @t1, @t2,
         @ff, @obs)", con);

                cmd.Parameters.AddWithValue("@fs", txtFechaSolicitud.Text);
                cmd.Parameters.AddWithValue("@eta", txtEta.Text);
                cmd.Parameters.AddWithValue("@disp", txtDisponibilidad.Text);
                cmd.Parameters.AddWithValue("@cliente", txtClienteDecl.Text);
                cmd.Parameters.AddWithValue("@doc", txtDocEmbarqueDecl.Text);
                cmd.Parameters.AddWithValue("@decl", txtDeclaracionDecl.Text);
                cmd.Parameters.AddWithValue("@ot", txtOT.Text);
                cmd.Parameters.AddWithValue("@t1", txtTramite1.Text);
                cmd.Parameters.AddWithValue("@t2", txtTramite2.Text);
                cmd.Parameters.AddWithValue("@ff", txtFechaFinDecl.Text);
                cmd.Parameters.AddWithValue("@obs", txtObsDecl.Text);

                con.Open();
                idNuevaDeclaracion = (int)cmd.ExecuteScalar();
            }

            lblMsgDecl.Text = "Declaración creada correctamente";

            // Recargar dropdown y seleccionar la nueva
            CargarDeclaraciones();
            ddlDeclaracion.SelectedValue = idNuevaDeclaracion.ToString();
            CargarGestiones();
        }


    }
}