using System;
using System.Configuration;
using System.Data.SqlClient;

namespace PlanMejoramiento2.Vista.Aprendiz
{
    public partial class DashboardAprendiz : System.Web.UI.Page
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
                MtCargarDatosDashboard();
            }
        }

        private void MtCargarDatosDashboard()
        {
            int idUsuarioLogueado = Convert.ToInt32(Session["IdUsuario"]);

            try
            {
                using (SqlConnection con = new SqlConnection(strConexion))
                {
                    con.Open();

                    string queryIdAprendiz = "SELECT IdAprendiz, Estado FROM Aprendices WHERE IdUsuario = @IdUsuario";
                    int idAprendiz = 0;
                    string estadoAcademico = "En Formación";

                    using (SqlCommand cmdId = new SqlCommand(queryIdAprendiz, con))
                    {
                        cmdId.Parameters.AddWithValue("@IdUsuario", idUsuarioLogueado);
                        using (SqlDataReader dr = cmdId.ExecuteReader())
                        {
                            if (dr.Read())
                            {
                                idAprendiz = Convert.ToInt32(dr["IdAprendiz"]);
                                estadoAcademico = dr["Estado"].ToString();
                            }
                        }
                    }

                    lblEstado.Text = estadoAcademico;

                    if (idAprendiz > 0)
                    {
                        string queryPlanes = "SELECT COUNT(*) FROM PlanesMejoramiento WHERE IdAprendiz = @IdAprendiz";
                        using (SqlCommand cmdPlanes = new SqlCommand(queryPlanes, con))
                        {
                            cmdPlanes.Parameters.AddWithValue("@IdAprendiz", idAprendiz);
                            lblPlanes.Text = cmdPlanes.ExecuteScalar().ToString();
                        }

                        string queryActividades = @"SELECT COUNT(*) FROM ActividadesPlan ap
                                                    INNER JOIN PlanesMejoramiento pm ON ap.IdPlan = pm.IdPlan
                                                    WHERE pm.IdAprendiz = @IdAprendiz";
                        using (SqlCommand cmdAct = new SqlCommand(queryActividades, con))
                        {
                            cmdAct.Parameters.AddWithValue("@IdAprendiz", idAprendiz);
                            lblActividades.Text = cmdAct.ExecuteScalar().ToString();
                        }

                        string queryEvidencias = @"SELECT COUNT(*) FROM EvidenciasActividad ea
                                                   INNER JOIN ActividadesPlan ap ON ea.IdActividad = ap.IdActividad
                                                   INNER JOIN PlanesMejoramiento pm ON ap.IdPlan = pm.IdPlan
                                                   WHERE pm.IdAprendiz = @IdAprendiz";
                        using (SqlCommand cmdEvi = new SqlCommand(queryEvidencias, con))
                        {
                            cmdEvi.Parameters.AddWithValue("@IdAprendiz", idAprendiz);
                            lblEvidencias.Text = cmdEvi.ExecuteScalar().ToString();
                        }
                    }
                }
            }
            catch
            {
                lblPlanes.Text = "0";
                lblActividades.Text = "0";
                lblEvidencias.Text = "0";
                lblEstado.Text = "Error al cargar";
            }
        }
    }
}