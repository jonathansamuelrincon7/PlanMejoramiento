using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace PlanMejoramiento2.Vista.Instructor
{
    public partial class PlanesComite : System.Web.UI.Page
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
                MtCargarPlanesComite();
                MtListarPlanesComite();
            }
        }

        private void MtCargarPlanesComite()
        {
            int idInstructorLogueado = Convert.ToInt32(Session["IdUsuario"]);

            try
            {
                using (SqlConnection con = new SqlConnection(strConexion))
                {
                    string query = @"SELECT pm.IdPlan, 
                                            ('Plan #' + CAST(pm.IdPlan AS VARCHAR) + ' - ' + u.Nombre + ' ' + u.Apellido) AS InfoPlan
                                     FROM PlanesMejoramiento pm
                                     INNER JOIN Aprendices a ON pm.IdAprendiz = a.IdAprendiz
                                     INNER JOIN Usuarios u ON a.IdUsuario = u.IdUsuario
                                     INNER JOIN AsignacionInstructores ai ON pm.IdFicha = ai.IdFicha
                                     WHERE ai.IdInstructor = @IdInstructor 
                                       AND pm.TipoPlan = 'Comité' 
                                       AND pm.EstadoPlan = 'En Revisión'
                                     ORDER BY pm.IdPlan DESC";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@IdInstructor", idInstructorLogueado);
                        con.Open();
                        ddlPlanComite.DataSource = cmd.ExecuteReader();
                        ddlPlanComite.DataTextField = "InfoPlan";
                        ddlPlanComite.DataValueField = "IdPlan";
                        ddlPlanComite.DataBind();
                    }
                }
                ddlPlanComite.Items.Insert(0, new ListItem("-- Seleccione un Plan de Comité --", "0"));
            }
            catch (Exception ex)
            {
                MtScriptAlerta("Error al cargar planes de comité: " + ex.Message);
            }
        }

        private void MtListarPlanesComite()
        {
            int idInstructorLogueado = Convert.ToInt32(Session["IdUsuario"]);

            try
            {
                using (SqlConnection con = new SqlConnection(strConexion))
                {
                    string query = @"SELECT 
                                        pm.IdPlan AS Id,
                                        (u.Nombre + ' ' + u.Apellido) AS Aprendiz,
                                        CONVERT(VARCHAR(10), pm.FechaAsignacion, 120) AS FechaAsignacion,
                                        CONVERT(VARCHAR(10), pm.FechaLimite, 120) AS FechaLimite,
                                        pm.EstadoPlan
                                     FROM PlanesMejoramiento pm
                                     INNER JOIN Aprendices a ON pm.IdAprendiz = a.IdAprendiz
                                     INNER JOIN Usuarios u ON a.IdUsuario = u.IdUsuario
                                     INNER JOIN AsignacionInstructores ai ON pm.IdFicha = ai.IdFicha
                                     WHERE ai.IdInstructor = @IdInstructor AND pm.TipoPlan = 'Comité'
                                     ORDER BY pm.IdPlan DESC";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@IdInstructor", idInstructorLogueado);
                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            da.Fill(dt);
                            gvPlanesComite.DataSource = dt;
                            gvPlanesComite.DataBind();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MtScriptAlerta("Error al listar los planes: " + ex.Message);
            }
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            if (ddlPlanComite.SelectedValue == "0")
            {
                MtScriptAlerta("Debe seleccionar un plan de comité válido.");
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
                        string queryEvaluacion = @"INSERT INTO EvaluacionesPlan 
                                                   (IdPlan, EvaluacionProducto, EvaluacionConocimiento, EvaluacionDesempeño, FechaEvaluacion) 
                                                   VALUES (@IdPlan, @Producto, @Conocimiento, @Desempeno, GETDATE())";

                        using (SqlCommand cmdE = new SqlCommand(queryEvaluacion, con, transaccion))
                        {
                            cmdE.Parameters.AddWithValue("@IdPlan", ddlPlanComite.SelectedValue);
                            cmdE.Parameters.AddWithValue("@Producto", ddlProducto.SelectedValue);
                            cmdE.Parameters.AddWithValue("@Conocimiento", ddlConocimiento.SelectedValue);
                            cmdE.Parameters.AddWithValue("@Desempeno", ddlDesempeno.SelectedValue);
                            cmdE.ExecuteNonQuery();
                        }

                        string nuevoEstadoPlan = "No Aprobado";
                        if (ddlProducto.SelectedValue == "Aprueba" && ddlConocimiento.SelectedValue == "Aprueba" && ddlDesempeno.SelectedValue == "Aprueba")
                        {
                            nuevoEstadoPlan = "Aprobado";
                        }

                        string queryPlan = @"UPDATE PlanesMejoramiento 
                                             SET EstadoPlan = @Estado, Observaciones = @Observaciones 
                                             WHERE IdPlan = @IdPlan";

                        using (SqlCommand cmdP = new SqlCommand(queryPlan, con, transaccion))
                        {
                            cmdP.Parameters.AddWithValue("@Estado", nuevoEstadoPlan);
                            cmdP.Parameters.AddWithValue("@Observaciones", txtObservaciones.Text.Trim());
                            cmdP.Parameters.AddWithValue("@IdPlan", ddlPlanComite.SelectedValue);
                            cmdP.ExecuteNonQuery();
                        }

                        transaccion.Commit();
                        MtScriptAlerta("Evaluación de comité guardada con éxito.");

                        txtObservaciones.Text = "";
                        ddlProducto.SelectedIndex = 0;
                        ddlConocimiento.SelectedIndex = 0;
                        ddlDesempeno.SelectedIndex = 0;

                        MtCargarPlanesComite();
                        MtListarPlanesComite();
                    }
                    catch (Exception ex)
                    {
                        transaccion.Rollback();
                        MtScriptAlerta("Error en el proceso de registro: " + ex.Message);
                    }
                }
            }
            catch (Exception ex)
            {
                MtScriptAlerta("Error general al guardar: " + ex.Message);
            }
        }

        private void MtScriptAlerta(string mensaje)
        {
            string script = $"alert('{mensaje.Replace("'", "\\'")}');";
            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", script, true);
        }
    }
}