using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace PlanMejoramiento2.Vista.Administrador
{
    public partial class Instructores : System.Web.UI.Page
    {
        private readonly string strConexion = ConfigurationManager.ConnectionStrings["ConexionBD"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["IdRol"] == null || Session["IdRol"].ToString() != "1")
            {
                Response.Redirect("~/Login.aspx");
                return;
            }

            if (!IsPostBack)
            {
                MtListarInstructores();
                MtAlternarBotones(true);
            }
        }

        private void MtListarInstructores()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(strConexion))
                {
                    string query = @"SELECT 
                                        i.IdInstructor AS Id, 
                                        u.Documento AS NumeroDocumento, 
                                        u.Nombre AS Nombres, 
                                        u.Apellido AS Apellidos, 
                                        u.Correo, 
                                        i.Telefono, 
                                        i.Especialidad
                                     FROM Instructores i
                                     INNER JOIN Usuarios u ON i.IdUsuario = u.IdUsuario
                                     WHERE u.IdRol = 2
                                     ORDER BY i.IdInstructor DESC";

                    using (SqlDataAdapter da = new SqlDataAdapter(query, con))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        gvInstructores.DataSource = dt;
                        gvInstructores.DataBind();
                    }
                }
            }
            catch (Exception ex)
            {
                MtScriptAlerta("Error al listar instructores: " + ex.Message);
            }
        }

        private void MtLimpiarCampos()
        {
            ViewState["IdSeleccionado"] = null;
            ddlTipoDocumento.SelectedIndex = 0;
            txtDocumento.Text = "";
            txtNombres.Text = "";
            txtApellidos.Text = "";
            txtCorreo.Text = "";
            txtTelefono.Text = "";
            txtEspecialidad.Text = "";
            MtAlternarBotones(true);
        }

        private void MtAlternarBotones(bool modoCrear)
        {
            btnGuardar.Enabled = modoCrear;
            btnModificar.Enabled = !modoCrear;
            btnEliminar.Enabled = !modoCrear;
        }

        private void MtScriptAlerta(string mensaje)
        {
            string script = $"alert('{mensaje.Replace("'", "\\'")}');";
            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", script, true);
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtDocumento.Text) || string.IsNullOrEmpty(txtNombres.Text) || string.IsNullOrEmpty(txtApellidos.Text))
            {
                MtScriptAlerta("Documento, Nombres y Apellidos son campos obligatorios.");
                return;
            }

            using (SqlConnection con = new SqlConnection(strConexion))
            {
                con.Open();
                SqlTransaction transaccion = con.BeginTransaction();

                try
                {
                    string queryUsuario = @"INSERT INTO Usuarios (TipoDocumento, Documento, Nombre, Apellido, Correo, Contrasenia, IdRol) 
                                            OUTPUT INSERTED.IdUsuario 
                                            VALUES (@TipoDoc, @Doc, @Nom, @Ape, @Correo, @Doc, 2)";

                    int nuevoIdUsuario = 0;
                    using (SqlCommand cmdU = new SqlCommand(queryUsuario, con, transaccion))
                    {
                        cmdU.Parameters.AddWithValue("@TipoDoc", ddlTipoDocumento.SelectedValue);
                        cmdU.Parameters.AddWithValue("@Doc", txtDocumento.Text.Trim());
                        cmdU.Parameters.AddWithValue("@Nom", txtNombres.Text.Trim());
                        cmdU.Parameters.AddWithValue("@Ape", txtApellidos.Text.Trim());
                        cmdU.Parameters.AddWithValue("@Correo", txtCorreo.Text.Trim());
                        nuevoIdUsuario = (int)cmdU.ExecuteScalar();
                    }

                    string queryInstructor = @"INSERT INTO Instructores (IdUsuario, Telefono, Especialidad) 
                                               VALUES (@IdUsuario, @Tel, @Especialidad)";

                    using (SqlCommand cmdI = new SqlCommand(queryInstructor, con, transaccion))
                    {
                        cmdI.Parameters.AddWithValue("@IdUsuario", nuevoIdUsuario);
                        cmdI.Parameters.AddWithValue("@Tel", txtTelefono.Text.Trim());
                        cmdI.Parameters.AddWithValue("@Especialidad", txtEspecialidad.Text.Trim());
                        cmdI.ExecuteNonQuery();
                    }

                    transaccion.Commit();
                    MtScriptAlerta("Instructor registrado con éxito.");
                    MtLimpiarCampos();
                    MtListarInstructores();
                }
                catch (Exception ex)
                {
                    transaccion.Rollback();
                    MtScriptAlerta("Error al guardar: " + ex.Message);
                }
            }
        }

        protected void btnModificar_Click(object sender, EventArgs e)
        {
            if (ViewState["IdSeleccionado"] == null)
            {
                MtScriptAlerta("Seleccione un instructor del listado para modificar.");
                return;
            }

            using (SqlConnection con = new SqlConnection(strConexion))
            {
                con.Open();
                SqlTransaction transaccion = con.BeginTransaction();

                try
                {
                    string queryInstructor = @"UPDATE Instructores 
                                               SET Telefono = @Tel, Especialidad = @Especialidad 
                                               WHERE IdInstructor = @Id";

                    using (SqlCommand cmdI = new SqlCommand(queryInstructor, con, transaccion))
                    {
                        cmdI.Parameters.AddWithValue("@Id", ViewState["IdSeleccionado"].ToString());
                        cmdI.Parameters.AddWithValue("@Tel", txtTelefono.Text.Trim());
                        cmdI.Parameters.AddWithValue("@Especialidad", txtEspecialidad.Text.Trim());
                        cmdI.ExecuteNonQuery();
                    }

                    string queryUsuario = @"UPDATE Usuarios 
                                            SET TipoDocumento = @TipoDoc, Documento = @Doc, 
                                                Nombre = @Nom, Apellido = @Ape, Correo = @Correo 
                                            WHERE IdUsuario = (SELECT IdUsuario FROM Instructores WHERE IdInstructor = @Id)";

                    using (SqlCommand cmdU = new SqlCommand(queryUsuario, con, transaccion))
                    {
                        cmdU.Parameters.AddWithValue("@Id", ViewState["IdSeleccionado"].ToString());
                        cmdU.Parameters.AddWithValue("@TipoDoc", ddlTipoDocumento.SelectedValue);
                        cmdU.Parameters.AddWithValue("@Doc", txtDocumento.Text.Trim());
                        cmdU.Parameters.AddWithValue("@Nom", txtNombres.Text.Trim());
                        cmdU.Parameters.AddWithValue("@Ape", txtApellidos.Text.Trim());
                        cmdU.Parameters.AddWithValue("@Correo", txtCorreo.Text.Trim());
                        cmdU.ExecuteNonQuery();
                    }

                    transaccion.Commit();
                    MtScriptAlerta("Información del instructor actualizada.");
                    MtLimpiarCampos();
                    MtListarInstructores();
                }
                catch (Exception ex)
                {
                    transaccion.Rollback();
                    MtScriptAlerta("Error al modificar: " + ex.Message);
                }
            }
        }

        protected void btnEliminar_Click(object sender, EventArgs e)
        {
            if (ViewState["IdSeleccionado"] == null)
            {
                MtScriptAlerta("Seleccione el instructor a eliminar.");
                return;
            }

            using (SqlConnection con = new SqlConnection(strConexion))
            {
                con.Open();
                SqlTransaction transaccion = con.BeginTransaction();

                try
                {
                    string qGetId = "SELECT IdUsuario FROM Instructores WHERE IdInstructor = @Id";
                    int idUsuario = 0;
                    using (SqlCommand cmdGet = new SqlCommand(qGetId, con, transaccion))
                    {
                        cmdGet.Parameters.AddWithValue("@Id", ViewState["IdSeleccionado"].ToString());
                        idUsuario = Convert.ToInt32(cmdGet.ExecuteScalar());
                    }

                    string qDelInstructor = "DELETE FROM Instructores WHERE IdInstructor = @Id";
                    using (SqlCommand cmdI = new SqlCommand(qDelInstructor, con, transaccion))
                    {
                        cmdI.Parameters.AddWithValue("@Id", ViewState["IdSeleccionado"].ToString());
                        cmdI.ExecuteNonQuery();
                    }

                    string qDelUsuario = "DELETE FROM Usuarios WHERE IdUsuario = @IdUsr";
                    using (SqlCommand cmdU = new SqlCommand(qDelUsuario, con, transaccion))
                    {
                        cmdU.Parameters.AddWithValue("@IdUsr", idUsuario);
                        cmdU.ExecuteNonQuery();
                    }

                    transaccion.Commit();
                    MtScriptAlerta("Instructor eliminado correctamente.");
                    MtLimpiarCampos();
                    MtListarInstructores();
                }
                catch (Exception)
                {
                    transaccion.Rollback();
                    MtScriptAlerta("No se puede eliminar el instructor porque está asignado a fichas o tiene reportes registrados.");
                }
            }
        }

        protected void btnLimpiar_Click(object sender, EventArgs e)
        {
            MtLimpiarCampos();
        }

        protected void gvInstructores_SelectedIndexChanged(object sender, EventArgs e)
        {
            GridViewRow fila = gvInstructores.SelectedRow;

            ViewState["IdSeleccionado"] = fila.Cells[0].Text;
            txtDocumento.Text = fila.Cells[1].Text;
            txtNombres.Text = fila.Cells[2].Text;
            txtApellidos.Text = fila.Cells[3].Text;
            txtCorreo.Text = fila.Cells[4].Text.Replace("&nbsp;", "");
            txtTelefono.Text = fila.Cells[5].Text.Replace("&nbsp;", "");
            txtEspecialidad.Text = fila.Cells[6].Text.Replace("&nbsp;", "");

            try
            {
                using (SqlConnection con = new SqlConnection(strConexion))
                {
                    string query = "SELECT TipoDocumento FROM Usuarios WHERE Documento = @Doc";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@Doc", txtDocumento.Text);
                        con.Open();
                        object tDoc = cmd.ExecuteScalar();
                        if (tDoc != null && ddlTipoDocumento.Items.FindByValue(tDoc.ToString()) != null)
                        {
                            ddlTipoDocumento.SelectedValue = tDoc.ToString();
                        }
                    }
                }
            }
            catch
            {
                ddlTipoDocumento.SelectedIndex = 0;
            }

            MtAlternarBotones(false);
        }
    }
}