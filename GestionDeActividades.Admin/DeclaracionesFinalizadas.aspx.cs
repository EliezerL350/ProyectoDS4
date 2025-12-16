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
    public partial class DeclaracionesFinalizadas : System.Web.UI.Page
    {
        string connStr = ConfigurationManager
            .ConnectionStrings["GestionDeActividades"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
                CargarFinalizadas();
        }

        void CargarFinalizadas()
        {
            using (SqlConnection con = new SqlConnection(connStr))
            {
                SqlCommand cmd = new SqlCommand(
                    "SELECT id_declaracion, declaracion, cliente, fecha_finalizacion " +
                    "FROM Declaracion WHERE estado='Finalizado'", con);

                con.Open();
                gvFinalizadas.DataSource = cmd.ExecuteReader();
                gvFinalizadas.DataBind();
            }
        }

        protected void gvFinalizadas_SelectedIndexChanged(object sender, EventArgs e)
        {
            int id = (int)gvFinalizadas.SelectedDataKey.Value;

            using (SqlConnection con = new SqlConnection(connStr))
            {
                SqlCommand cmd = new SqlCommand(
                    "SELECT * FROM Gestion WHERE id_declaracion=@id", con);

                cmd.Parameters.AddWithValue("@id", id);
                con.Open();
                gvGestiones.DataSource = cmd.ExecuteReader();
                gvGestiones.DataBind();
            }
        }
    }
}