using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace PlanMejoramiento2.Vista.Instructor
{
    public partial class EvaluacionPlan : System.Web.UI.Page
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
                MtCargarPlanes();
                MtListarEvaluaciones();
                MtAlternarBotones(true);
                txtFechaEvaluacion.Text = DateTime.Now.ToString("yyyy-MM-dd");
            }
        }

        private void MtCargarPlanes()
        {
            int idInstructorLogueado = Convert.ToInt32(Session["IdUsuario"]);

            try
            {
                using (SqlConnection con = new SqlConnection(strConexion))
                {
                    string query = @"SELECT pm.IdPlan, 
                                            ('Plan #' + CAST(pm.IdPlan AS VARCHAR) + ' - ' + u.Nombre + ' ' + u.Apellido + ' (' + pm.TipoPlan + ')') AS InfoPlan
                                     FROM PlanesMejoramiento pm
                                     INNER JOIN Aprendices a ON pm.IdAprendiz = a.IdAprendiz
                                     INNER JOIN Usuarios u ON a.IdUsuario = u.IdUsuario
                                     INNER JOIN AsignacionInstructores ai ON pm.IdFicha = ai.IdFicha
                                     WHERE ai.IdInstructor = @IdInstructor AND pm.EstadoPlan <> 'Aprobado'
                                     ORDER BY pm.IdPlan DESC";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@IdInstructor", idInstructorLogueado);
                        con.Open();
                        ddlPlan.DataSource = cmd.ExecuteReader();
                        ddlPlan.DataTextField = "InfoPlan";
                        ddlPlan.DataValueField = "IdPlan";
                        ddlPlan.DataBind();
                    }
                }
                ddlPlan.Items.Insert(0, new ListItem("-- Seleccione un Plan --", "0"));
            }
            catch (Exception ex)
            {
                MtScriptAlerta("Error al cargar planes: " + ex.Message);
            }
        }

        private void MtListarEvaluaciones()
        {
            int idInstructorLogueado = Convert.ToInt32(Session["IdUsuario"]);

            try
            {
                using (SqlConnection con = new SqlConnection(strConexion))
                {
                    string query = @"SELECT 
                                        ep.IdEvaluacion AS Id,
                                        ('Plan #' + CAST(pm.IdPlan AS VARCHAR) + ' - ' + u.Nombre + ' ' + u.Apellido) AS Plan,
                                        ep.EvaluacionProducto,
                                        ep.EvaluacionConocimiento,
                                        ep.EvaluacionDesempeño,
                                        CONVERT(VARCHAR(10), ep.FechaEvaluacion, 120) AS FechaEvaluacion
                                     FROM EvaluacionesPlan ep
                                     INNER JOIN PlanesMejoramiento pm ON ep.IdPlan = pm.IdPlan
                                     INNER JOIN Aprendices a ON pm.IdAprendiz = a.IdAprendiz
                                     INNER JOIN Usuarios u ON a.IdUsuario = u.IdUsuario
                                     INNER JOIN AsignacionInstructores ai ON pm.IdFicha = ai.IdFicha
                                     WHERE ai.IdInstructor = @IdInstructor
                                     ORDER BY ep.IdEvaluacion DESC";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@IdInstructor", idInstructorLogueado);
                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            da.Fill(dt);
                            gvEvaluaciones.DataSource = dt;
                            gvEvaluaciones.DataBind();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MtScriptAlerta("Error al cargar evaluaciones: " + ex.Message);
            }
        }

        private void MtLimpiarCampos()
        {
            ViewState["IdSeleccionado"] = null;
            ddlPlan.SelectedIndex = 0;
            ddlPlan.Enabled = true;
            txtFechaEvaluacion.Text = DateTime.Now.ToString("yyyy-MM-dd");
            ddlProducto.SelectedIndex = 0;
            ddlConocimiento.SelectedIndex = 0;
            ddlDesempeno.SelectedIndex = 0;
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
            if (ddlPlan.SelectedValue == "0" || string.IsNullOrEmpty(txtFechaEvaluacion.Text))
            {
                MtScriptAlerta("Debe seleccionar un plan y especificar una fecha válida.");
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(strConexion))
                {
                    con.Open();

                    string queryValidar = "SELECT COUNT(*) FROM EvaluacionesPlan WHERE IdPlan = @IdPlan";
                    using (SqlCommand cmdV = new SqlCommand(queryValidar, con))
                    {
                        cmdV.Parameters.AddWithValue("@IdPlan", ddlPlan.SelectedValue);
                        if ((int)cmdV.ExecuteScalar() > 0)
                        {
                            MtScriptAlerta("Este plan ya cuenta con una evaluación registrada.");
                            return;
                        }
                    }

                    SqlTransaction transaccion = con.BeginTransaction();
                    try
                    {
                        string queryInsertar = @"INSERT INTO EvaluacionesPlan 
                                                 (IdPlan, EvaluacionProducto, EvaluacionConocimiento, EvaluacionDesempeño, FechaEvaluacion) 
                                                 VALUES (@IdPlan, @Producto, @Conocimiento, @Desempeno, @Fecha)";

                        using (SqlCommand cmdI = new SqlCommand(queryInsertar, con, transaccion))
                        {
                            cmdI.Parameters.AddWithValue("@IdPlan", ddlPlan.SelectedValue);
                            cmdI.Parameters.AddWithValue("@Producto", ddlProducto.SelectedValue);
                            cmdI.Parameters.AddWithValue("@Conocimiento", ddlConocimiento.SelectedValue);
                            cmdI.Parameters.AddWithValue("@Desempeno", ddlDesempeno.SelectedValue);
                            cmdI.Parameters.AddWithValue("@Fecha", DateTime.Parse(txtFechaEvaluacion.Text));
                            cmdI.ExecuteNonQuery();
                        }

                        string nuevoEstadoPlan = "No Aprobado";
                        if (ddlProducto.SelectedValue == "Aprueba" && ddlConocimiento.SelectedValue == "Aprueba" && ddlDesempeno.SelectedValue == "Aprueba")
                        {
                            nuevoEstadoPlan = "Aprobado";
                        }

                        string queryUpdatePlan = "UPDATE PlanesMejoramiento SET EstadoPlan = @Estado WHERE IdPlan = @IdPlan";
                        using (SqlCommand cmdU = new SqlCommand(queryUpdatePlan, con, transaccion))
                        {
                            cmdU.Parameters.AddWithValue("@Estado", nuevoEstadoPlan);
                            cmdU.Parameters.AddWithValue("@IdPlan", ddlPlan.SelectedValue);
                            cmdU.ExecuteNonQuery();
                        }

                        transaccion.Commit();
                        MtScriptAlerta("Evaluación guardada y estado del plan actualizado.");
                        MtLimpiarCampos();
                        MtCargarPlanes();
                        MtListarEvaluaciones();
                    }
                    catch (Exception ex)
                    {
                        transaccion.Rollback();
                        MtScriptAlerta("Error en la transacción: " + ex.Message);
                    }
                }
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
                MtScriptAlerta("Seleccione una evaluación de la lista para modificar.");
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(strConexion))
                {
                    con.Open();
                    SqlTransaction transaccion = con.BeginTransaction();

                    try
                    {
                        string queryUpdate = @"UPDATE EvaluacionesPlan 
                                               SET EvaluacionProducto = @Producto, EvaluacionConocimiento = @Conocimiento, 
                                                   EvaluacionDesempeño = @Desempeno, FechaEvaluacion = @Fecha 
                                               WHERE IdEvaluacion = @Id";

                        using (SqlCommand cmdE = new SqlCommand(queryUpdate, con, transaccion))
                        {
                            cmdE.Parameters.AddWithValue("@Id", ViewState["IdSeleccionado"].ToString());
                            cmdE.Parameters.AddWithValue("@Producto", ddlProducto.SelectedValue);
                            cmdE.Parameters.AddWithValue("@Conocimiento", ddlConocimiento.SelectedValue);
                            cmdE.Parameters.AddWithValue("@Desempeno", ddlDesempeno.SelectedValue);
                            cmdE.Parameters.AddWithValue("@Fecha", DateTime.Parse(txtFechaEvaluacion.Text));
                            cmdE.ExecuteNonQuery();
                        }

                        string queryGetPlan = "SELECT IdPlan FROM EvaluacionesPlan WHERE IdEvaluacion = @Id";
                        int idPlan = 0;
                        using (SqlCommand cmdG = new SqlCommand(queryGetPlan, con, transaccion))
                        {
                            cmdG.Parameters.AddWithValue("@Id", ViewState["IdSeleccionado"].ToString());
                            idPlan = Convert.ToInt32(cmdG.ExecuteScalar());
                        }

                        string nuevoEstadoPlan = "No Aprobado";
                        if (ddlProducto.SelectedValue == "Aprueba" && ddlConocimiento.SelectedValue == "Aprueba" && ddlDesempeno.SelectedValue == "Aprueba")
                        {
                            nuevoEstadoPlan = "Aprobado";
                        }

                        string queryUpdatePlan = "UPDATE PlanesMejoramiento SET EstadoPlan = @Estado WHERE IdPlan = @IdPlan";
                        using (SqlCommand cmdU = new SqlCommand(queryUpdatePlan, con, transaccion))
                        {
                            cmdU.Parameters.AddWithValue("@Estado", nuevoEstadoPlan);
                            cmdU.Parameters.AddWithValue("@IdPlan", idPlan);
                            cmdU.ExecuteNonQuery();
                        }

                        transaccion.Commit();
                        MtScriptAlerta("Evaluación modificada correctamente.");
                        MtLimpiarCampos();
                        MtCargarPlanes();
                        MtListarEvaluaciones();
                    }
                    catch (Exception ex)
                    {
                        transaccion.Rollback();
                        MtScriptAlerta("Error en la actualización: " + ex.Message);
                    }
                }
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
                MtScriptAlerta("Seleccione una evaluación de la lista para eliminar.");
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(strConexion))
                {
                    con.Open();
                    SqlTransaction transaccion = con.BeginTransaction();

                    try
                    {
                        string queryGetPlan = "SELECT IdPlan FROM EvaluacionesPlan WHERE IdEvaluacion = @Id";
                        int idPlan = 0;
                        using (SqlCommand cmdG = new SqlCommand(queryGetPlan, con, transaccion))
                        {
                            cmdG.Parameters.AddWithValue("@Id", ViewState["IdSeleccionado"].ToString());
                            idPlan = Convert.ToInt32(cmdG.ExecuteScalar());
                        }

                        string queryDelete = "DELETE FROM EvaluacionesPlan WHERE IdEvaluacion = @Id";
                        using (SqlCommand cmdD = new SqlCommand(queryDelete, con, transaccion))
                        {
                            cmdD.Parameters.AddWithValue("@Id", ViewState["IdSeleccionado"].ToString());
                            cmdD.ExecuteNonQuery();
                        }

                        string queryResetPlan = "UPDATE PlanesMejoramiento SET EstadoPlan = 'En Revisión' WHERE IdPlan = @IdPlan";
                        using (SqlCommand cmdR = new SqlCommand(queryResetPlan, con, transaccion))
                        {
                            cmdR.Parameters.AddWithValue("@IdPlan", idPlan);
                            cmdR.ExecuteNonQuery();
                        }

                        transaccion.Commit();
                        MtScriptAlerta("Evaluación eliminada. El plan ha retornado a estado 'En Revisión'.");
                        MtLimpiarCampos();
                        MtCargarPlanes();
                        MtListarEvaluaciones();
                    }
                    catch (Exception ex)
                    {
                        transaccion.Rollback();
                        MtScriptAlerta("Error al eliminar: " + ex.Message);
                    }
                }
            }
            catch (Exception ex)
            {
                MtScriptAlerta("Error general al eliminar: " + ex.Message);
            }
        }

        protected void btnLimpiar_Click(object sender, EventArgs e)
        {
            MtLimpiarCampos();
        }

        protected void gvEvaluaciones_SelectedIndexChanged(object sender, EventArgs e)
        {
            GridViewRow fila = gvEvaluaciones.SelectedRow;

            ViewState["IdSeleccionado"] = fila.Cells[0].Text;
            txtFechaEvaluacion.Text = fila.Cells[5].Text;

            string producto = fila.Cells[2].Text;
            if (ddlProducto.Items.FindByValue(producto) != null) ddlProducto.SelectedValue = producto;

            string conocimiento = fila.Cells[3].Text;
            if (ddlConocimiento.Items.FindByValue(conocimiento) != null) ddlConocimiento.SelectedValue = conocimiento;

            string desempeno = fila.Cells[4].Text;
            if (ddlDesempeno.Items.FindByValue(desempeno) != null) ddlDesempeno.SelectedValue = desempeno;

            string textoPlan = fila.Cells[1].Text;
            ddlPlan.SelectedIndex = 0;
            ddlPlan.Enabled = false;

            MtAlternarBotones(false);
        }
    }
}