using GestionDeTareas.DAL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace GestionDeTareas
{
    public partial class _Default : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // 1. Si NO hay sesión, mandar al Login
            if (Session["UserRole"] == null)
            {
                Response.Redirect("~/Login.aspx");
            }
            else
            {
                // 2. Si SI hay sesión, mandar a su carpeta correspondiente
                string rol = Session["UserRole"].ToString();

                if (rol == "Administrador")
                {
                    Response.Redirect("~/Admin/DashboardAprobacion.aspx");
                }
                else if (rol == "Trafico")
                {
                    Response.Redirect("~/Trafico/IngresoDeclaracion.aspx");
                }
            }

        }


    }


}