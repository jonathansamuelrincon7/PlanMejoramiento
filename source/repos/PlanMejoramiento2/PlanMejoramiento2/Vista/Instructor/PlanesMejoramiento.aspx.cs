using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace PlanMejoramiento2.Vista.Instructor
{
    public partial class PlanesMejoramiento : System.Web.UI.Page
    {
        private readonly string strConexion = ConfigurationManager.ConnectionStrings["ConexionBD"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["IdRol"] == null || Session["IdRol"].ToString() != "2")
            {
                Response.Redirect("~/Login.aspx");
                return;
            }

            if (!IsPostBack)
            {
                MtCargarAprendices();
                MtCargarResultados();
                MtListarPlanes();
                txtFechaAsignacion.Text = DateTime.Now.ToString("yyyy-MM-dd");
                MtAlternarBotones(true);
            }
        }

        private void MtCargarAprendices()
        {
            int idInstructorLogueado = Convert.ToInt32(Session["IdUsuario"]);

            try
            {
                using (SqlConnection con = new SqlConnection(strConexion))
                {
                    // Carga los aprendices que pertenecen a las fichas asignadas al instructor logueado
                    string query = @"SELECT a.IdAprendiz, (u.Nombre + ' ' + u.Apellido + ' - Ficha: ' + f.CodigoFicha) AS InfoAprendiz 
                                     FROM Aprendices a
                                     INNER JOIN Usuarios u ON a.IdUsuario = u.IdUsuario
                                     INNER JOIN Fichas f ON a.IdFicha = f.IdFicha
                                     INNER JOIN AsignacionInstructores ai ON f.IdFicha = ai.IdFicha
                                     WHERE ai.IdInstructor = @IdInstructor AND a.Estado = 'En Formación'
                                     ORDER BY u.Nombre ASC";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@IdInstructor", idInstructorLogueado);
                        con.Open();
                        ddlAprendiz.DataSource = cmd.ExecuteReader();
                        ddlAprendiz.DataTextField = "InfoAprendiz";
                        ddlAprendiz.DataValueField = "IdAprendiz";
                        ddlAprendiz.DataBind();
                    }
                }
                ddlAprendiz.Items.Insert(0, new ListItem("-- Seleccione un Aprendiz --", "0"));
            }
            catch (Exception ex)
            {
                MtScriptAlerta("Error al cargar aprendices: " + ex.Message);
            }
        }

        private void MtCargarResultados()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(strConexion))
                {
                    string query = "SELECT IdResultadoAprendizaje, (CodigoResultado + ' - ' + SUBSTRING(Descripcion, 1, 50) + '...') AS InfoResultado FROM ResultadosAprendizaje ORDER BY CodigoResultado ASC";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        con.Open();
                        ddlResultado.DataSource = cmd.ExecuteReader();
                        ddlResultado.DataTextField = "InfoResultado";
                        ddlResultado.DataValueField = "IdResultadoAprendizaje";
                        ddlResultado.DataBind();
                    }
                }
                ddlResultado.Items.Insert(0, new ListItem("-- Seleccione un Resultado --", "0"));
            }
            catch (Exception ex)
            {
                MtScriptAlerta("Error al cargar resultados de aprendizaje: " + ex.Message);
            }
        }

        private void MtListarPlanes()
        {
            int idInstructorLogueado = Convert.ToInt32(Session["IdUsuario"]);

            try
            {
                using (SqlConnection con = new SqlConnection(strConexion))
                {
                    string query = @"SELECT 
                                        pm.IdPlan AS Id,
                                        (u.Nombre + ' ' + u.Apellido) AS Aprendiz,
                                        pm.TipoPlan,
                                        CONVERT(VARCHAR(10), pm.FechaAsignacion, 120) AS FechaAsignacion,
                                        CONVERT(VARCHAR(10), pm.FechaLimite, 120) AS FechaLimite,
                                        pm.EstadoPlan
                                     FROM PlanesMejoramiento pm
                                     INNER JOIN Aprendices a ON pm.IdAprendiz = a.IdAprendiz
                                     INNER JOIN Usuarios u ON a.IdUsuario = u.IdUsuario
                                     INNER JOIN AsignacionInstructores ai ON pm.IdFicha = ai.IdFicha
                                     WHERE ai.IdInstructor = @IdInstructor
                                     ORDER BY pm.IdPlan DESC";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@IdInstructor", idInstructorLogueado);
                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            da.Fill(dt);
                            gvPlanes.DataSource = dt;
                            gvPlanes.DataBind();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MtScriptAlerta("Error al listar los planes de mejoramiento: " + ex.Message);
            }
        }

        private void MtLimpiarCampos()
        {
            ViewState["IdSeleccionado"] = null;
            ddlAprendiz.SelectedIndex = 0;
            ddlResultado.SelectedIndex = 0;
            ddlTipoPlan.SelectedIndex = 0;
            txtFechaAsignacion.Text = DateTime.Now.ToString("yyyy-MM-dd");
            txtFechaLimite.Text = "";
            txtObservaciones.Text = "";
            ddlEstado.SelectedIndex = 0;
            MtAlternarBotones(true);
        }

        private void MtAlternarBotones(bool modoCrear)
        {
            btnGuardar.Enabled = modoCrear;
            btnModificar.Enabled = !modoCrear;
            btnEliminar.Enabled = !modoCrear;
            ddlAprendiz.Enabled = modoCrear;
        }

        private void MtScriptAlerta(string mensaje)
        {
            string script = $"alert('{mensaje.Replace("'", "\\'")}');";
            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", script, true);
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            if (ddlAprendiz.SelectedValue == "0" || ddlResultado.SelectedValue == "0" || string.IsNullOrEmpty(txtFechaLimite.Text))
            {
                MtScriptAlerta("El Aprendiz, el Resultado de Aprendizaje y la Fecha Límite son obligatorios.");
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(strConexion))
                {
                    con.Open();

                    string queryFicha = "SELECT IdFicha FROM Aprendices WHERE IdAprendiz = @IdAprendiz";
                    int idFicha = 0;
                    using (SqlCommand cmdF = new SqlCommand(queryFicha, con))
                    {
                        cmdF.Parameters.AddWithValue("@IdAprendiz", ddlAprendiz.SelectedValue);
                        idFicha = Convert.ToInt32(cmdF.ExecuteScalar());
                    }

                    string queryInsertar = @"INSERT INTO PlanesMejoramiento 
                                             (IdAprendiz, IdFicha, IdResultadoAprendizaje, TipoPlan, FechaAsignacion, FechaLimite, EstadoPlan, Observaciones) 
                                             VALUES (@IdAprendiz, @IdFicha, @IdResultado, @TipoPlan, @FechaAsignacion, @FechaLimite, @EstadoPlan, @Observaciones)";

                    using (SqlCommand cmd = new SqlCommand(queryInsertar, con))
                    {
                        cmd.Parameters.AddWithValue("@IdAprendiz", ddlAprendiz.SelectedValue);
                        cmd.Parameters.AddWithValue("@IdFicha", idFicha);
                        cmd.Parameters.AddWithValue("@IdResultado", ddlResultado.SelectedValue);
                        cmd.Parameters.AddWithValue("@TipoPlan", ddlTipoPlan.SelectedValue);
                        cmd.Parameters.AddWithValue("@FechaAsignacion", DateTime.Parse(txtFechaAsignacion.Text));
                        cmd.Parameters.AddWithValue("@FechaLimite", DateTime.Parse(txtFechaLimite.Text));
                        cmd.Parameters.AddWithValue("@EstadoPlan", ddlEstado.SelectedValue);
                        cmd.Parameters.AddWithValue("@Observaciones", txtObservaciones.Text.Trim());

                        cmd.ExecuteNonQuery();
                    }
                }

                MtScriptAlerta("Plan de Mejoramiento asignado correctamente.");
                MtLimpiarCampos();
                MtListarPlanes();
            }
            catch (Exception ex)
            {
                MtScriptAlerta("Error al guardar el plan: " + ex.Message);
            }
        }

        protected void btnModificar_Click(object sender, EventArgs e)
        {
            if (ViewState["IdSeleccionado"] == null)
            {
                MtScriptAlerta("Seleccione un plan de mejoramiento de la lista para modificar.");
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(strConexion))
                {
                    string queryModificar = @"UPDATE PlanesMejoramiento 
                                              SET IdResultadoAprendizaje = @IdResultado, TipoPlan = @TipoPlan, 
                                                  FechaAsignacion = @FechaAsignacion, FechaLimite = @FechaLimite, 
                                                  EstadoPlan = @EstadoPlan, Observaciones = @Observaciones 
                                              WHERE IdPlan = @Id";

                    using (SqlCommand cmd = new SqlCommand(queryModificar, con))
                    {
                        cmd.Parameters.AddWithValue("@Id", ViewState["IdSeleccionado"].ToString());
                        cmd.Parameters.AddWithValue("@IdResultado", ddlResultado.SelectedValue);
                        cmd.Parameters.AddWithValue("@TipoPlan", ddlTipoPlan.SelectedValue);
                        cmd.Parameters.AddWithValue("@FechaAsignacion", DateTime.Parse(txtFechaAsignacion.Text));
                        cmd.Parameters.AddWithValue("@FechaLimite", DateTime.Parse(txtFechaLimite.Text));
                        cmd.Parameters.AddWithValue("@EstadoPlan", ddlEstado.SelectedValue);
                        cmd.Parameters.AddWithValue("@Observaciones", txtObservaciones.Text.Trim());

                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }

                MtScriptAlerta("Plan de Mejoramiento modificado con éxito.");
                MtLimpiarCampos();
                MtListarPlanes();
            }
            catch (Exception ex)
            {
                MtScriptAlerta("Error al modificar el plan: " + ex.Message);
            }
        }

        protected void btnEliminar_Click(object sender, EventArgs e)
        {
            if (ViewState["IdSeleccionado"] == null)
            {
                MtScriptAlerta("Seleccione un plan de mejoramiento para eliminar.");
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(strConexion))
                {
                    string queryEliminar = "DELETE FROM PlanesMejoramiento WHERE IdPlan = @Id";
                    using (SqlCommand cmd = new SqlCommand(queryEliminar, con))
                    {
                        cmd.Parameters.AddWithValue("@Id", ViewState["IdSeleccionado"].ToString());
                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }

                MtScriptAlerta("Plan de Mejoramiento eliminado correctamente.");
                MtLimpiarCampos();
                MtListarPlanes();
            }
            catch (Exception)
            {
                MtScriptAlerta("No se puede eliminar el plan porque ya cuenta con evidencias entregadas o evaluaciones vinculadas.");
            }
        }

        protected void gvPlanes_SelectedIndexChanged(object sender, EventArgs e)
        {
            GridViewRow fila = gvPlanes.SelectedRow;
            string idPlan = fila.Cells[0].Text;
            ViewState["IdSeleccionado"] = idPlan;

            try
            {
                using (SqlConnection con = new SqlConnection(strConexion))
                {
                    string query = "SELECT IdAprendiz, IdResultadoAprendizaje, TipoPlan, CONVERT(VARCHAR(10), FechaAsignacion, 120) AS FAsig, CONVERT(VARCHAR(10), FechaLimite, 120) AS FLim, EstadoPlan, Observaciones FROM PlanesMejoramiento WHERE IdPlan = @Id";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@Id", idPlan);
                        con.Open();
                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            if (dr.Read())
                            {
                                ddlAprendiz.SelectedValue = dr["IdAprendiz"].ToString();
                                ddlResultado.SelectedValue = dr["IdResultadoAprendizaje"].ToString();
                                ddlTipoPlan.SelectedValue = dr["TipoPlan"].ToString();
                                txtFechaAsignacion.Text = dr["FAsig"].ToString();
                                txtFechaLimite.Text = dr["FLim"].ToString();
                                ddlEstado.SelectedValue = dr["EstadoPlan"].ToString();
                                txtObservaciones.Text = dr["Observaciones"].ToString();
                            }
                        }
                    }
                }
                MtAlternarBotones(false);
            }
            catch (Exception ex)
            {
                MtScriptAlerta("Error al recuperar los detalles del plan: " + ex.Message);
            }
        }

      
    }
}