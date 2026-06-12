using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace PlanMejoramiento2.Vista.Administrador
{
    public partial class ResultadosAprendizaje : System.Web.UI.Page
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
                MtCargarCompetencias();
                MtListarResultados();
                MtAlternarBotones(true);
            }
        }

        private void MtCargarCompetencias()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(strConexion))
                {
                    string query = "SELECT IdCompetencia, (CodigoCompetencia + ' - ' + Descripcion) AS InfoCompetencia FROM Competencias ORDER BY CodigoCompetencia ASC";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        con.Open();
                        ddlCompetencia.DataSource = cmd.ExecuteReader();
                        ddlCompetencia.DataTextField = "InfoCompetencia";
                        ddlCompetencia.DataValueField = "IdCompetencia";
                        ddlCompetencia.DataBind();
                    }
                }
                ddlCompetencia.Items.Insert(0, new ListItem("-- Seleccione una Competencia --", "0"));
            }
            catch (Exception ex)
            {
                MtScriptAlerta("Error al cargar competencias: " + ex.Message);
            }
        }

        private void MtListarResultados()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(strConexion))
                {
                    string query = @"SELECT 
                                        r.IdResultadoAprendizaje AS Id, 
                                        r.CodigoResultado AS Codigo, 
                                        r.Descripcion, 
                                        c.CodigoCompetencia AS Competencia 
                                     FROM ResultadosAprendizaje r
                                     INNER JOIN Competencias c ON r.IdCompetencia = c.IdCompetencia
                                     ORDER BY r.IdResultadoAprendizaje DESC";

                    using (SqlDataAdapter da = new SqlDataAdapter(query, con))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        gvResultados.DataSource = dt;
                        gvResultados.DataBind();
                    }
                }
            }
            catch (Exception ex)
            {
                MtScriptAlerta("Error al cargar resultados: " + ex.Message);
            }
        }

        private void MtLimpiarCampos()
        {
            ViewState["IdSeleccionado"] = null;
            txtCodigo.Text = "";
            txtDescripcion.Text = "";
            ddlCompetencia.SelectedIndex = 0;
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
            if (string.IsNullOrEmpty(txtCodigo.Text) || string.IsNullOrEmpty(txtDescripcion.Text) || ddlCompetencia.SelectedValue == "0")
            {
                MtScriptAlerta("Todos los campos son obligatorios.");
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(strConexion))
                {
                    string query = "INSERT INTO ResultadosAprendizaje (CodigoResultado, Descripcion, IdCompetencia) VALUES (@Codigo, @Descripcion, @IdCompetencia)";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@Codigo", txtCodigo.Text.Trim());
                        cmd.Parameters.AddWithValue("@Descripcion", txtDescripcion.Text.Trim());
                        cmd.Parameters.AddWithValue("@IdCompetencia", ddlCompetencia.SelectedValue);

                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }

                MtScriptAlerta("Resultado de Aprendizaje guardado con éxito.");
                MtLimpiarCampos();
                MtListarResultados();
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
                MtScriptAlerta("Seleccione un registro de la lista para modificar.");
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(strConexion))
                {
                    string query = "UPDATE ResultadosAprendizaje SET CodigoResultado = @Codigo, Descripcion = @Descripcion, IdCompetencia = @IdCompetencia WHERE IdResultadoAprendizaje = @Id";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@Id", ViewState["IdSeleccionado"].ToString());
                        cmd.Parameters.AddWithValue("@Codigo", txtCodigo.Text.Trim());
                        cmd.Parameters.AddWithValue("@Descripcion", txtDescripcion.Text.Trim());
                        cmd.Parameters.AddWithValue("@IdCompetencia", ddlCompetencia.SelectedValue);

                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }

                MtScriptAlerta("Resultado de Aprendizaje modificado correctamente.");
                MtLimpiarCampos();
                MtListarResultados();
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
                MtScriptAlerta("Seleccione un registro de la lista para eliminar.");
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(strConexion))
                {
                    string query = "DELETE FROM ResultadosAprendizaje WHERE IdResultadoAprendizaje = @Id";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@Id", ViewState["IdSeleccionado"].ToString());
                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }

                MtScriptAlerta("Resultado de Aprendizaje eliminado correctamente.");
                MtLimpiarCampos();
                MtListarResultados();
            }
            catch (Exception)
            {
                MtScriptAlerta("No se puede eliminar el registro porque está vinculado a planes de mejoramiento o actividades curriculares.");
            }
        }

        protected void btnLimpiar_Click(object sender, EventArgs e)
        {
            MtLimpiarCampos();
        }

        protected void gvResultados_SelectedIndexChanged(object sender, EventArgs e)
        {
            GridViewRow fila = gvResultados.SelectedRow;

            ViewState["IdSeleccionado"] = fila.Cells[0].Text;
            txtCodigo.Text = fila.Cells[1].Text;
            txtDescripcion.Text = fila.Cells[2].Text.Replace("&nbsp;", "");

            string competenciaFila = fila.Cells[3].Text;
            foreach (ListItem item in ddlCompetencia.Items)
            {
                if (item.Text.StartsWith(competenciaFila))
                {
                    ddlCompetencia.SelectedValue = item.Value;
                    break;
                }
            }

            MtAlternarBotones(false);
        }
    }
}