using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Web.UI;

namespace PlanMejoramiento2.Vista.Administrador
{
    public partial class DashboardAdmin : System.Web.UI.Page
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
                MtCargarContadores();
            }
        }

        private void MtCargarContadores()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(strConexion))
                {
                    string query = @"
                        SELECT 
                            (SELECT COUNT(*) FROM Aprendices) AS TotalAprendices,
                            (SELECT COUNT(*) FROM Fichas) AS TotalFichas,
                            (SELECT COUNT(*) FROM Usuarios WHERE IdRol = 2) AS TotalInstructores";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        con.Open();
                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            if (dr.Read())
                            {
                                lblTotalAprendices.Text = dr["TotalAprendices"].ToString();
                                lblTotalFichas.Text = dr["TotalFichas"].ToString();
                                lblTotalInstructores.Text = dr["TotalInstructores"].ToString();
                            }
                        }
                    }
                }
            }
            catch (Exception)
            {
                lblTotalAprendices.Text = "0";
                lblTotalFichas.Text = "0";
                lblTotalInstructores.Text = "0";
            }
        }
    }
}