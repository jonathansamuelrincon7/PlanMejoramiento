using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace PlanMejoramiento2.Vista.Administrador
{
    public partial class Programas : System.Web.UI.Page
    {
        private readonly string strConexion = ConfigurationManager.ConnectionStrings["ConexionDB"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["IdRol"] == null || Session["IdRol"].ToString() != "1")
            {
                Response.Redirect("~/Login.aspx");
                return;
            }

            if (!IsPostBack)
            {
                MtListarProgramas();
                MtAlternarBotones(true);
            }
        }


        private void MtListarProgramas()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(strConexion))
                {
                    string query = @"SELECT IdPrograma AS Id, CodigoPrograma, NombrePrograma, 
                                            Version, NivelFormacion, Duracion, Estado 
                                     FROM Programas 
                                     ORDER BY IdPrograma DESC";

                    using (SqlDataAdapter da = new SqlDataAdapter(query, con))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        gvProgramas.DataSource = dt;
                        gvProgramas.DataBind();
                    }
                }
            }
            catch (Exception ex)
            {
                MtScriptAlerta("Error al cargar los programas: " + ex.Message);
            }
        }

        private void MtLimpiarCampos()
        {
            ViewState["IdSeleccionado"] = null;

            txtCodigo.Text = "";
            txtNombre.Text = "";
            txtVersion.Text = "";
            txtNivel.Text = "";
            txtDuracion.Text = "";
            ddlEstado.SelectedIndex = 0;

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
            if (string.IsNullOrEmpty(txtCodigo.Text) || string.IsNullOrEmpty(txtNombre.Text))
            {
                MtScriptAlerta("Código y Nombre son campos obligatorios.");
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(strConexion))
                {
                    string query = @"INSERT INTO Programas (CodigoPrograma, NombrePrograma, Version, NivelFormacion, Duracion, Estado) 
                                     VALUES (@Codigo, @Nombre, @Version, @Nivel, @Duracion, @Estado)";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@Codigo", txtCodigo.Text.Trim());
                        cmd.Parameters.AddWithValue("@Nombre", txtNombre.Text.Trim());
                        cmd.Parameters.AddWithValue("@Version", txtVersion.Text.Trim());
                        cmd.Parameters.AddWithValue("@Nivel", txtNivel.Text.Trim());
                        cmd.Parameters.AddWithValue("@Duracion", txtDuracion.Text.Trim());
                        cmd.Parameters.AddWithValue("@Estado", ddlEstado.SelectedValue);

                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }

                MtScriptAlerta("Programa registrado con éxito.");
                MtLimpiarCampos();
                MtListarProgramas();
            }
            catch (Exception ex)
            {
                MtScriptAlerta("Error al guardar: " + ex.Message);
            }
        }

        protected void btnModificar_Click(object sender, EventArgs e)
        {
            if (ViewState["IdSeleccionado"] == null)
            {
                MtScriptAlerta("Por favor, seleccione primero un programa de la lista para modificar.");
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(strConexion))
                {
                    string query = @"UPDATE Programas 
                                     SET CodigoPrograma = @Codigo, NombrePrograma = @Nombre, 
                                         Version = @Version, NivelFormacion = @Nivel, 
                                         Duracion = @Duracion, Estado = @Estado 
                                     WHERE IdPrograma = @Id";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@Id", ViewState["IdSeleccionado"].ToString());
                        cmd.Parameters.AddWithValue("@Codigo", txtCodigo.Text.Trim());
                        cmd.Parameters.AddWithValue("@Nombre", txtNombre.Text.Trim());
                        cmd.Parameters.AddWithValue("@Version", txtVersion.Text.Trim());
                        cmd.Parameters.AddWithValue("@Nivel", txtNivel.Text.Trim());
                        cmd.Parameters.AddWithValue("@Duracion", txtDuracion.Text.Trim());
                        cmd.Parameters.AddWithValue("@Estado", ddlEstado.SelectedValue);

                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }

                MtScriptAlerta("Programa actualizado correctamente.");
                MtLimpiarCampos();
                MtListarProgramas();
            }
            catch (Exception ex)
            {
                MtScriptAlerta("Error al modificar: " + ex.Message);
            }
        }

        protected void btnEliminar_Click(object sender, EventArgs e)
        {
            if (ViewState["IdSeleccionado"] == null)
            {
                MtScriptAlerta("Por favor, seleccione un programa de la lista para eliminar.");
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(strConexion))
                {
                    string query = "DELETE FROM Programas WHERE IdPrograma = @Id";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@Id", ViewState["IdSeleccionado"].ToString());
                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }

                MtScriptAlerta("Programa eliminado correctamente.");
                MtLimpiarCampos();
                MtListarProgramas();
            }
            catch (Exception ex)
            {
                MtScriptAlerta("No se pudo eliminar el programa. Asegúrese de que no tenga fichas o competencias activas vinculadas.");
            }
        }

        protected void btnLimpiar_Click(object sender, EventArgs e)
        {
            MtLimpiarCampos();
        }


       
        protected void gvProgramas_SelectedIndexChanged(object sender, EventArgs e)
        {
            GridViewRow fila = gvProgramas.SelectedRow;

            ViewState["IdSeleccionado"] = fila.Cells[0].Text;
            txtCodigo.Text = fila.Cells[1].Text;
            txtNombre.Text = fila.Cells[2].Text;
            txtVersion.Text = fila.Cells[3].Text.Replace("&nbsp;", "");
            txtNivel.Text = fila.Cells[4].Text.Replace("&nbsp;", "");
            txtDuracion.Text = fila.Cells[5].Text.Replace("&nbsp;", "");

            string estadoFila = fila.Cells[6].Text;
            if (ddlEstado.Items.FindByValue(estadoFila) != null)
            {
                ddlEstado.SelectedValue = estadoFila;
            }

            MtAlternarBotones(false); 
        }
    }
}