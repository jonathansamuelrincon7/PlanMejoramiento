using System;
using System.Configuration;
using System.Data.SqlClient;

namespace PlanMejoramiento2.Vista.Instructor
{
    public partial class DashboardInstructor : System.Web.UI.Page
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

                    string queryPlanesInternos = @"SELECT COUNT(*) FROM PlanesMejoramiento pm
                                                   INNER JOIN AsignacionInstructores ai ON pm.IdFicha = ai.IdFicha
                                                   WHERE ai.IdInstructor = @IdInstructor AND pm.TipoPlan = 'Interno'";

                    using (SqlCommand cmdPI = new SqlCommand(queryPlanesInternos, con))
                    {
                        cmdPI.Parameters.AddWithValue("@IdInstructor", idUsuarioLogueado);
                        lblPlanesInternos.Text = cmdPI.ExecuteScalar().ToString();
                    }

                    string queryPlanesComite = @"SELECT COUNT(*) FROM PlanesMejoramiento pm
                                                 INNER JOIN AsignacionInstructores ai ON pm.IdFicha = ai.IdFicha
                                                 WHERE ai.IdInstructor = @IdInstructor AND pm.TipoPlan = 'Comité'";

                    using (SqlCommand cmdPC = new SqlCommand(queryPlanesComite, con))
                    {
                        cmdPC.Parameters.AddWithValue("@IdInstructor", idUsuarioLogueado);
                        lblPlanesComite.Text = cmdPC.ExecuteScalar().ToString();
                    }

                    string queryPendientes = @"SELECT COUNT(*) FROM PlanesMejoramiento pm
                                               INNER JOIN AsignacionInstructores ai ON pm.IdFicha = ai.IdFicha
                                               WHERE ai.IdInstructor = @IdInstructor AND pm.EstadoPlan = 'En Revisión'";

                    using (SqlCommand cmdP = new SqlCommand(queryPendientes, con))
                    {
                        cmdP.Parameters.AddWithValue("@IdInstructor", idUsuarioLogueado);
                        lblPendientes.Text = cmdP.ExecuteScalar().ToString();
                    }
                }
            }
            catch
            {
                lblPlanesInternos.Text = "0";
                lblPlanesComite.Text = "0";
                lblPendientes.Text = "0";
            }
        }
    }
}