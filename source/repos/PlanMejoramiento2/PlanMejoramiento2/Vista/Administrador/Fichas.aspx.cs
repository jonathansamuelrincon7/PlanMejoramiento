using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace PlanMejoramiento2.Vista.Administrador
{
    public partial class Fichas : System.Web.UI.Page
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
                MtListarFichas();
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

        private void MtListarFichas()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(strConexion))
                {
                    string query = @"SELECT 
                                        f.IdFicha AS Id, 
                                        f.CodigoFicha AS NumeroFicha, 
                                        p.NombrePrograma AS Programa, 
                                        f.Jornada, 
                                        CONVERT(VARCHAR(10), f.FechaInicio, 120) AS FechaIngreso, 
                                        CONVERT(VARCHAR(10), f.FechaFin, 120) AS FechaFinal, 
                                        f.Estado,
                                        f.Descripcion
                                     FROM Fichas f
                                     INNER JOIN Programas p ON f.IdPrograma = p.IdPrograma
                                     ORDER BY f.IdFicha DESC";

                    using (SqlDataAdapter da = new SqlDataAdapter(query, con))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        gvFichas.DataSource = dt;
                        gvFichas.DataBind();
                    }
                }
            }
            catch (Exception ex)
            {
                MtScriptAlerta("Error al cargar fichas: " + ex.Message);
            }
        }

        private void MtLimpiarCampos()
        {
            ViewState["IdSeleccionado"] = null;
            txtCodigoFicha.Text = "";
            ddlPrograma.SelectedIndex = 0;
            ddlJornada.SelectedIndex = 0;
            ddlEstado.SelectedIndex = 0;
            txtFechaInicio.Text = "";
            txtFechaFinal.Text = "";
            txtDescripcion.Text = "";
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
            if (string.IsNullOrEmpty(txtCodigoFicha.Text) || ddlPrograma.SelectedValue == "0" || string.IsNullOrEmpty(txtFechaInicio.Text) || string.IsNullOrEmpty(txtFechaFinal.Text))
            {
                MtScriptAlerta("Código de ficha, Programa, Fecha de inicio y Fecha de finalización son obligatorios.");
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(strConexion))
                {
                    string query = @"INSERT INTO Fichas (CodigoFicha, IdPrograma, Jornada, Estado, FechaInicio, FechaFin, Descripcion) 
                                     VALUES (@CodigoFicha, @IdPrograma, @Jornada, @Estado, @FechaInicio, @FechaFin, @Descripcion)";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@CodigoFicha", txtCodigoFicha.Text.Trim());
                        cmd.Parameters.AddWithValue("@IdPrograma", ddlPrograma.SelectedValue);
                        cmd.Parameters.AddWithValue("@Jornada", ddlJornada.SelectedValue);
                        cmd.Parameters.AddWithValue("@Estado", ddlEstado.SelectedValue);
                        cmd.Parameters.AddWithValue("@FechaInicio", DateTime.Parse(txtFechaInicio.Text));
                        cmd.Parameters.AddWithValue("@FechaFin", DateTime.Parse(txtFechaFinal.Text));
                        cmd.Parameters.AddWithValue("@Descripcion", txtDescripcion.Text.Trim());

                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }

                MtScriptAlerta("Ficha guardada con éxito.");
                MtLimpiarCampos();
                MtListarFichas();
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
                MtScriptAlerta("Seleccione una ficha de la lista para modificar.");
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(strConexion))
                {
                    string query = @"UPDATE Fichas 
                                     SET CodigoFicha = @CodigoFicha, IdPrograma = @IdPrograma, Jornada = @Jornada, 
                                         Estado = @Estado, FechaInicio = @FechaInicio, FechaFin = @FechaFin, Descripcion = @Descripcion 
                                     WHERE IdFicha = @Id";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@Id", ViewState["IdSeleccionado"].ToString());
                        cmd.Parameters.AddWithValue("@CodigoFicha", txtCodigoFicha.Text.Trim());
                        cmd.Parameters.AddWithValue("@IdPrograma", ddlPrograma.SelectedValue);
                        cmd.Parameters.AddWithValue("@Jornada", ddlJornada.SelectedValue);
                        cmd.Parameters.AddWithValue("@Estado", ddlEstado.SelectedValue);
                        cmd.Parameters.AddWithValue("@FechaInicio", DateTime.Parse(txtFechaInicio.Text));
                        cmd.Parameters.AddWithValue("@FechaFin", DateTime.Parse(txtFechaFinal.Text));
                        cmd.Parameters.AddWithValue("@Descripcion", txtDescripcion.Text.Trim());

                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }

                MtScriptAlerta("Ficha modificada correctamente.");
                MtLimpiarCampos();
                MtListarFichas();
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
                MtScriptAlerta("Seleccione una ficha de la lista para eliminar.");
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(strConexion))
                {
                    string query = "DELETE FROM Fichas WHERE IdFicha = @Id";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@Id", ViewState["IdSeleccionado"].ToString());
                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }

                MtScriptAlerta("Ficha eliminada correctamente.");
                MtLimpiarCampos();
                MtListarFichas();
            }
            catch (Exception)
            {
                MtScriptAlerta("No se puede eliminar la ficha porque tiene aprendices matriculados o planes vinculados.");
            }
        }

        protected void btnLimpiar_Click(object sender, EventArgs e)
        {
            MtLimpiarCampos();
        }

        protected void gvFichas_SelectedIndexChanged(object sender, EventArgs e)
        {
            GridViewRow fila = gvFichas.SelectedRow;

            ViewState["IdSeleccionado"] = fila.Cells[0].Text;
            txtCodigoFicha.Text = fila.Cells[1].Text;

            string programaFila = fila.Cells[2].Text;
            ListItem itemProg = ddlPrograma.Items.FindByText(programaFila);
            if (itemProg != null)
            {
                ddlPrograma.SelectedValue = itemProg.Value;
            }

            string jornadaFila = fila.Cells[3].Text;
            if (ddlJornada.Items.FindByValue(jornadaFila) != null)
            {
                ddlJornada.SelectedValue = jornadaFila;
            }

            txtFechaInicio.Text = fila.Cells[4].Text;
            txtFechaFinal.Text = fila.Cells[5].Text;

            string estadoFila = fila.Cells[6].Text;
            if (ddlEstado.Items.FindByValue(estadoFila) != null)
            {
                ddlEstado.SelectedValue = estadoFila;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(strConexion))
                {
                    string query = "SELECT Descripcion FROM Fichas WHERE IdFicha = @Id";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@Id", ViewState["IdSeleccionado"].ToString());
                        con.Open();
                        object desc = cmd.ExecuteScalar();
                        txtDescripcion.Text = desc != null ? desc.ToString() : "";
                    }
                }
            }
            catch
            {
                txtDescripcion.Text = "";
            }

            MtAlternarBotones(false);
        }
    }
}