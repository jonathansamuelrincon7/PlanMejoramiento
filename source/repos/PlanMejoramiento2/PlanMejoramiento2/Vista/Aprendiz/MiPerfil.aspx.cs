using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Web.UI;

namespace PlanMejoramiento2.Vista.Aprendiz
{
    public partial class MiPerfil : System.Web.UI.Page
    {
        private readonly string strConexion = ConfigurationManager.ConnectionStrings["ConexionBD"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["IdRol"] == null || Session["IdRol"].ToString() != "3")
            {
                Response.Redirect("~/Login.aspx");
                return;
            }

            if (!IsPostBack)
            {
                MtCargarDatosPerfil(Convert.ToInt32(Session["IdUsuario"]));
            }
        }

        private void MtCargarDatosPerfil(int idUsuario)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(strConexion))
                {
                    string query = @"SELECT u.Documento, u.NombreCompleto, u.Correo, f.CodigoFicha 
                                    FROM Usuarios u
                                    LEFT JOIN Aprendices f ON u.IdUsuario = f.IdUsuario
                                    WHERE u.IdUsuario = @IdUsuario";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@IdUsuario", idUsuario);
                        con.Open();

                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            if (dr.Read())
                            {
                                txtDocumento.Text = dr["Documento"].ToString();
                                txtNombre.Text = dr["NombreCompleto"].ToString();
                                txtCorreo.Text = dr["Correo"].ToString();
                                txtFicha.Text = dr["CodigoFicha"] != DBNull.Value ? dr["CodigoFicha"].ToString() : "Sin Ficha Asignada";
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MtMostrarMensaje("Error al cargar los datos del perfil: " + ex.Message, "danger");
            }
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            string nuevaClave = txtNuevaClave.Text.Trim();
            string confirmarClave = txtConfirmarClave.Text.Trim();

            if (string.IsNullOrEmpty(nuevaClave) || string.IsNullOrEmpty(confirmarClave))
            {
                MtMostrarMensaje("Por favor, llene ambos campos de contraseña.", "warning");
                return;
            }

            if (nuevaClave.Length < 4)
            {
                MtMostrarMensaje("La contraseña debe tener al menos 4 caracteres.", "warning");
                return;
            }

            if (nuevaClave != confirmarClave)
            {
                MtMostrarMensaje("Las contraseñas ingresadas no coinciden.", "danger");
                return;
            }

            try
            {
                int idUsuarioLogueado = Convert.ToInt32(Session["IdUsuario"]);

                using (SqlConnection con = new SqlConnection(strConexion))
                {
                    string query = "UPDATE Usuarios SET Contrasenia = @Contrasenia WHERE IdUsuario = @IdUsuario";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@Contrasenia", nuevaClave);
                        cmd.Parameters.AddWithValue("@IdUsuario", idUsuarioLogueado);

                        con.Open();
                        int filasAfectadas = cmd.ExecuteNonQuery();

                        if (filasAfectadas > 0)
                        {
                            MtMostrarMensaje("¡Contraseña actualizada con éxito!", "success");
                            txtNuevaClave.Text = "";
                            txtConfirmarClave.Text = "";
                        }
                        else
                        {
                            MtMostrarMensaje("No se pudo actualizar la contraseña. Intente de nuevo.", "danger");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MtMostrarMensaje("Error en el sistema al actualizar: " + ex.Message, "danger");
            }
        }

        private void MtMostrarMensaje(string texto, string tipo)
        {
            lblMensaje.Text = texto;
            lblMensaje.CssClass = $"alert alert-{tipo} p-2 small d-block mb-3";
            lblMensaje.Visible = true;
        }
    }
}