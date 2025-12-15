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
    public partial class Login : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Si el usuario ya está logueado, lo mandamos afuera del login
            if (Session["UserRole"] != null)
            {
                Response.Redirect("Default.aspx");
            }
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            string user = txtUser.Text;
            string pass = txtPassword.Text;

            // Consulta a la Base de Datos
            string sql = "SELECT UsuarioID, Rol FROM Usuarios WHERE NombreUsuario = @User AND ContrasenaHash = @Pass AND Activo = 1";

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@User", user),
                new SqlParameter("@Pass", pass)
            };

            DataTable result = DBHelper.ExecuteQuery(sql, parameters);

            if (result.Rows.Count > 0)
            {
                // CREDENCIALES CORRECTAS
                int userID = (int)result.Rows[0]["UsuarioID"];
                string userRole = result.Rows[0]["Rol"].ToString();

                // Guardar en Sesión
                Session["UserID"] = userID;
                Session["UserRole"] = userRole;

                // Autenticación de Forms
                FormsAuthentication.RedirectFromLoginPage(user, false);

                // Redirigir según el rol
                if (userRole == "Administrador")
                {
                    Response.Redirect("~/Admin/DashboardAprobacion.aspx");
                }
                else if (userRole == "Trafico")
                {
                    Response.Redirect("~/Trafico/IngresoDeclaracion.aspx");
                }
            }
            else
            {
                lblError.Text = "Usuario o contraseña incorrectos.";
            }
        }
    }
}