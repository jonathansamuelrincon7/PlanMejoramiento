using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;

namespace PlanMejoramiento2.Vista.Aprendiz
{
    public partial class MisPlanes : System.Web.UI.Page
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
                MtListarMisPlanes();
            }
        }

        private void MtListarMisPlanes()
        {
            int idUsuarioLogueado = Convert.ToInt32(Session["IdUsuario"]);

            try
            {
                using (SqlConnection con = new SqlConnection(strConexion))
                {
                    string query = @"SELECT 
                                        pm.IdPlan AS Id, 
                                        pm.TipoPlan, 
                                        CONVERT(VARCHAR(10), pm.FechaAsignacion, 120) AS FechaAsignacion, 
                                        CONVERT(VARCHAR(10), pm.FechaLimite, 120) AS FechaLimite, 
                                        pm.Observaciones, 
                                        pm.EstadoPlan
                                     FROM PlanesMejoramiento pm
                                     INNER JOIN Aprendices a ON pm.IdAprendiz = a.IdAprendiz
                                     WHERE a.IdUsuario = @IdUsuario
                                     ORDER BY pm.IdPlan DESC";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@IdUsuario", idUsuarioLogueado);

                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            da.Fill(dt);
                            gvMisPlanes.DataSource = dt;
                            gvMisPlanes.DataBind();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                string script = $"alert('Error al cargar sus planes de mejoramiento: {ex.Message.Replace("'", "\\'")}');";
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", script, true);
            }
        }
    }
}