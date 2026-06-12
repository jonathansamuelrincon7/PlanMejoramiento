using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace PlanMejoramiento2.Vista.Administrador
{
    public partial class Competencias : System.Web.UI.Page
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
                MtCargarProgramas();
                MtListarCompetencias();
                MtAlternarBotones(true);
            }
        }

        private void MtCargarProgramas()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(strConexion))
                {
                    string query = "SELECT IdPrograma, NombrePrograma FROM Programas WHERE Estado = 'Activo' ORDER BY NombrePrograma ASC";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        con.Open();
                        ddlPrograma.DataSource = cmd.ExecuteReader();
                        ddlPrograma.DataTextField = "NombrePrograma";
                        ddlPrograma.DataValueField = "IdPrograma";
                        ddlPrograma.DataBind();
                    }
                }
                ddlPrograma.Items.Insert(0, new ListItem("-- Seleccione un Programa --", "0"));
            }
            catch (Exception ex)
            {
                MtScriptAlerta("Error al cargar programas: " + ex.Message);
            }
        }

        private void MtListarCompetencias()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(strConexion))
                {
                    string query = @"SELECT 
                                        c.IdCompetencia AS Id, 
                                        c.CodigoCompetencia, 
                                        c.Descripcion, 
                                        p.NombrePrograma AS Programa 
                                     FROM Competencias c
                                     INNER JOIN Programas p ON c.IdPrograma = p.IdPrograma
                                     ORDER BY c.IdCompetencia DESC";

                    using (SqlDataAdapter da = new SqlDataAdapter(query, con))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        gvCompetencias.DataSource = dt;
                        gvCompetencias.DataBind();
                    }
                }
            }
            catch (Exception ex)
            {
                MtScriptAlerta("Error al cargar competencias: " + ex.Message);
            }
        }

        private void MtLimpiarCampos()
        {
            ViewState["IdSeleccionado"] = null;
            txtCodigoCompetencia.Text = "";
            txtDescripcion.Text = "";
            ddlPrograma.SelectedIndex = 0;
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
            if (string.IsNullOrEmpty(txtCodigoCompetencia.Text) || string.IsNullOrEmpty(txtDescripcion.Text) || ddlPrograma.SelectedValue == "0")
            {
                MtScriptAlerta("Todos los campos son obligatorios.");
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(strConexion))
                {
                    string query = "INSERT INTO Competencias (CodigoCompetencia, Descripcion, IdPrograma) VALUES (@Codigo, @Descripcion, @IdPrograma)";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@Codigo", txtCodigoCompetencia.Text.Trim());
                        cmd.Parameters.AddWithValue("@Descripcion", txtDescripcion.Text.Trim());
                        cmd.Parameters.AddWithValue("@IdPrograma", ddlPrograma.SelectedValue);

                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }

                MtScriptAlerta("Competencia guardada con éxito.");
                MtLimpiarCampos();
                MtListarCompetencias();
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
                MtScriptAlerta("Seleccione una competencia de la lista para modificar.");
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(strConexion))
                {
                    string query = "UPDATE Competencias SET CodigoCompetencia = @Codigo, Descripcion = @Descripcion, IdPrograma = @IdPrograma WHERE IdCompetencia = @Id";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@Id", ViewState["IdSeleccionado"].ToString());
                        cmd.Parameters.AddWithValue("@Codigo", txtCodigoCompetencia.Text.Trim());
                        cmd.Parameters.AddWithValue("@Descripcion", txtDescripcion.Text.Trim());
                        cmd.Parameters.AddWithValue("@IdPrograma", ddlPrograma.SelectedValue);

                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }

                MtScriptAlerta("Competencia modificada correctamente.");
                MtLimpiarCampos();
                MtListarCompetencias();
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
                MtScriptAlerta("Seleccione una competencia de la lista para eliminar.");
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(strConexion))
                {
                    string query = "DELETE FROM Competencias WHERE IdCompetencia = @Id";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@Id", ViewState["IdSeleccionado"].ToString());
                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }

                MtScriptAlerta("Competencia eliminada correctamente.");
                MtLimpiarCampos();
                MtListarCompetencias();
            }
            catch (Exception)
            {
                MtScriptAlerta("No se puede eliminar la competencia porque tiene resultados de aprendizaje o planes vinculados.");
            }
        }

        protected void btnLimpiar_Click(object sender, EventArgs e)
        {
            MtLimpiarCampos();
        }

        protected void gvCompetencias_SelectedIndexChanged(object sender, EventArgs e)
        {
            GridViewRow fila = gvCompetencias.SelectedRow;

            ViewState["IdSeleccionado"] = fila.Cells[0].Text;
            txtCodigoCompetencia.Text = fila.Cells[1].Text;
            txtDescripcion.Text = fila.Cells[2].Text;

            string programaFila = fila.Cells[3].Text;
            ListItem itemProg = ddlPrograma.Items.FindByText(programaFila);
            if (itemProg != null)
            {
                ddlPrograma.SelectedValue = itemProg.Value;
            }

            MtAlternarBotones(false);
        }
    }
}