using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Web.UI;

namespace PlanMejoramiento2.Vista
{
    public partial class Login : System.Web.UI.Page
    {
        private readonly string strConexion = ConfigurationManager.ConnectionStrings["ConexionBD"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Session.Clear();
                Session.Abandon();
            }
        }

        protected void btnIngresar_Click(object sender, EventArgs e)
        {
            string correo = txtCorreo.Text.Trim();
            string contrasena = txtContrasena.Text.Trim();

            if (string.IsNullOrEmpty(correo) || string.IsNullOrEmpty(contrasena))
            {
                lblError.Text = "Por favor, ingrese el correo y la contraseña.";
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(strConexion))
                {
                    string query = @"SELECT Id AS IdUsuario, IdRol, Nombres AS Nombre, Apellidos AS Apellido 
                                     FROM Usuarios 
                                     WHERE Correo = @Correo AND Contrasena = @Contrasenia";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@Correo", correo);
                        cmd.Parameters.AddWithValue("@Contrasenia", contrasena);

                        con.Open();

                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            if (dr.Read())
                            {
                                Session["IdUsuario"] = dr["IdUsuario"].ToString();
                                Session["IdRol"] = dr["IdRol"].ToString();
                                Session["NombreUsuario"] = dr["Nombre"].ToString() + " " + dr["Apellido"].ToString();

                                string idRol = dr["IdRol"].ToString();

                                switch (idRol)
                                {
                                    case "1": // Administrador
                                        Response.Redirect("~/Vista/Admin/DashboardAdmin.aspx");
                                        break;

                                    case "2": // Instructor
                                        Response.Redirect("~/Vista/Instructor/DashboardInstructor.aspx");
                                        break;

                                    case "3": // Aprendiz
                                        Response.Redirect("~/Vista/Aprendiz/DashboardAprendiz.aspx");
                                        break;

                                    default:
                                        lblError.Text = "El rol asignado no cuenta con un panel autorizado.";
                                        Session.Clear();
                                        break;
                                }
                            }
                            else
                            {
                                lblError.Text = "Correo o contraseña incorrectos. Intente de nuevo.";
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                lblError.Text = "Error en el sistema de autenticación: " + ex.Message;
            }
        }
    }
}