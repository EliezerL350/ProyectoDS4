using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace GestionDeActividades.Admin
{
    public partial class DeclaracionesPendientes : System.Web.UI.Page
    {
        string connStr = ConfigurationManager
            .ConnectionStrings["GestionDeActividades"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
                CargarPendientes();
        }

        void CargarPendientes()
        {
            using (SqlConnection con = new SqlConnection(connStr))
            {
                SqlCommand cmd = new SqlCommand(
                    "SELECT id_declaracion, declaracion, cliente, fecha_solicitud " +
                    "FROM Declaracion WHERE estado='Pendiente'", con);

                con.Open();
                gvPendientes.DataSource = cmd.ExecuteReader();
                gvPendientes.DataBind();
            }
        }

        protected void gvPendientes_RowCommand(object sender, System.Web.UI.WebControls.GridViewCommandEventArgs e)
        {
            if (e.CommandName == "Finalizar")
            {
                int index = Convert.ToInt32(e.CommandArgument);
                int id = (int)gvPendientes.DataKeys[index].Value;

                using (SqlConnection con = new SqlConnection(connStr))
                {
                    SqlCommand cmd = new SqlCommand(
                        @"UPDATE Declaracion
                          SET estado='Finalizado',
                              fecha_finalizacion=GETDATE()
                          WHERE id_declaracion=@id", con);

                    cmd.Parameters.AddWithValue("@id", id);
                    con.Open();
                    cmd.ExecuteNonQuery();
                }

                lblMensaje.Text = "Declaración finalizada correctamente";
                CargarPendientes();
            }
        }
    }
}