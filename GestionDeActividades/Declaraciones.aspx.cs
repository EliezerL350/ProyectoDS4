using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Web.UI.WebControls;

namespace GestionDeActividades
{
    public partial class Declaraciones : System.Web.UI.Page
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
                    @"SELECT id_declaracion, fecha_solicitud, cliente,
                             declaracion, documento_de_embarque, ot, observaciones
                      FROM Declaracion
                      ORDER BY fecha_solicitud DESC", con);

                con.Open();
                gvDeclaraciones.DataSource = cmd.ExecuteReader();
                gvDeclaraciones.DataBind();
            }
        }

        protected void gvDeclaraciones_RowEditing(object sender, GridViewEditEventArgs e)
        {
            gvDeclaraciones.EditIndex = e.NewEditIndex;
            CargarDeclaraciones();
        }

        protected void gvDeclaraciones_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            gvDeclaraciones.EditIndex = -1;
            CargarDeclaraciones();
        }

        protected void gvDeclaraciones_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            int id = (int)gvDeclaraciones.DataKeys[e.RowIndex].Value;

            GridViewRow row = gvDeclaraciones.Rows[e.RowIndex];

            string cliente = ((TextBox)row.Cells[1].Controls[0]).Text;
            string declaracion = ((TextBox)row.Cells[2].Controls[0]).Text;
            string documento = ((TextBox)row.Cells[3].Controls[0]).Text;
            string ot = ((TextBox)row.Cells[4].Controls[0]).Text;
            string observaciones = ((TextBox)row.Cells[5].Controls[0]).Text;

            using (SqlConnection con = new SqlConnection(connStr))
            {
                SqlCommand cmd = new SqlCommand(@"
                    UPDATE Declaracion SET
                        cliente=@cliente,
                        declaracion=@decl,
                        documento_de_embarque=@doc,
                        ot=@ot,
                        observaciones=@obs
                    WHERE id_declaracion=@id", con);

                cmd.Parameters.AddWithValue("@cliente", cliente);
                cmd.Parameters.AddWithValue("@decl", declaracion);
                cmd.Parameters.AddWithValue("@doc", documento);
                cmd.Parameters.AddWithValue("@ot", ot);
                cmd.Parameters.AddWithValue("@obs", observaciones);
                cmd.Parameters.AddWithValue("@id", id);

                con.Open();
                cmd.ExecuteNonQuery();
            }

            gvDeclaraciones.EditIndex = -1;
            lblMensaje.Text = "Declaración actualizada correctamente";
            CargarDeclaraciones();
        }

        protected void gvDeclaraciones_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            int id = (int)gvDeclaraciones.DataKeys[e.RowIndex].Value;

            using (SqlConnection con = new SqlConnection(connStr))
            {
                SqlCommand cmd = new SqlCommand(
                    "DELETE FROM Declaracion WHERE id_declaracion=@id", con);

                cmd.Parameters.AddWithValue("@id", id);

                con.Open();
                cmd.ExecuteNonQuery();
            }

            lblMensaje.Text = "Declaración eliminada correctamente";
            CargarDeclaraciones();
        }
    }
}
