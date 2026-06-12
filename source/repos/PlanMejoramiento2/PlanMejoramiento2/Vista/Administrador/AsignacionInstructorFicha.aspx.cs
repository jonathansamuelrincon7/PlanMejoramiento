using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace PlanMejoramiento2.Vista.Administrador
{
    public partial class AsignacionInstructorFicha : System.Web.UI.Page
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
                MtCargarInstructores();
                MtCargarFichas();
                MtListarAsignaciones();
            }
        }


        private void MtCargarInstructores()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(strConexion))
                {
                    string query = @"SELECT IdUsuario, (Nombre + ' ' + Apellido) AS NombreCompleto 
                                     FROM Usuarios 
                                     WHERE IdRol = 2
                                     ORDER BY Nombre ASC";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        con.Open();
                        ddlInstructor.DataSource = cmd.ExecuteReader();
                        ddlInstructor.DataTextField = "NombreCompleto";
                        ddlInstructor.DataValueField = "IdUsuario";
                        ddlInstructor.DataBind();
                    }
                }
                ddlInstructor.Items.Insert(0, new ListItem("-- Seleccione un Instructor --", "0"));
            }
            catch (Exception ex)
            {
                MtScriptAlerta("Error al cargar instructores: " + ex.Message);
            }
        }

        private void MtCargarFichas()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(strConexion))
                {
                    string query = "SELECT IdFicha, CodigoFicha FROM Fichas ORDER BY CodigoFicha ASC";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        con.Open();
                        ddlFicha.DataSource = cmd.ExecuteReader();
                        ddlFicha.DataTextField = "CodigoFicha";
                        ddlFicha.DataValueField = "IdFicha";
                        ddlFicha.DataBind();
                    }
                }
                ddlFicha.Items.Insert(0, new ListItem("-- Seleccione una Ficha --", "0"));
            }
            catch (Exception ex)
            {
                MtScriptAlerta("Error al cargar fichas: " + ex.Message);
            }
        }


        private void MtListarAsignaciones()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(strConexion))
                {
                    string query = @"SELECT 
                                        ai.IdAsignacion AS Id, 
                                        (u.Nombre + ' ' + u.Apellido) AS Instructor, 
                                        f.CodigoFicha AS Ficha
                                     FROM AsignacionInstructores ai
                                     INNER JOIN Usuarios u ON ai.IdInstructor = u.IdUsuario
                                     INNER JOIN Fichas f ON ai.IdFicha = f.IdFicha
                                     WHERE u.IdRol = 2
                                     ORDER BY ai.IdAsignacion DESC";

                    using (SqlDataAdapter da = new SqlDataAdapter(query, con))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        gvAsignaciones.DataSource = dt;
                        gvAsignaciones.DataBind();
                    }
                }
            }
            catch (Exception ex)
            {
                MtScriptAlerta("Error al listar asignaciones: " + ex.Message);
            }
        }


        protected void btnAsignar_Click(object sender, EventArgs e)
        {
            if (ddlInstructor.SelectedValue == "0" || ddlFicha.SelectedValue == "0")
            {
                MtScriptAlerta("Por favor, seleccione tanto al instructor como la ficha.");
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(strConexion))
                {
                    con.Open();

                    string queryValidar = "SELECT COUNT(*) FROM AsignacionInstructores WHERE IdInstructor = @IdInstructor AND IdFicha = @IdFicha";
                    using (SqlCommand cmdV = new SqlCommand(queryValidar, con))
                    {
                        cmdV.Parameters.AddWithValue("@IdInstructor", ddlInstructor.SelectedValue);
                        cmdV.Parameters.AddWithValue("@IdFicha", ddlFicha.SelectedValue);

                        int existe = (int)cmdV.ExecuteScalar();
                        if (existe > 0)
                        {
                            MtScriptAlerta("Este instructor ya está asignado a la ficha seleccionada.");
                            return;
                        }
                    }

                    string queryInsertar = "INSERT INTO AsignacionInstructores (IdInstructor, IdFicha) VALUES (@IdInstructor, @IdFicha)";
                    using (SqlCommand cmdI = new SqlCommand(queryInsertar, con))
                    {
                        cmdI.Parameters.AddWithValue("@IdInstructor", ddlInstructor.SelectedValue);
                        cmdI.Parameters.AddWithValue("@IdFicha", ddlFicha.SelectedValue);
                        cmdI.ExecuteNonQuery();
                    }
                }

                MtScriptAlerta("Instructor asignado a la ficha exitosamente.");

                ddlInstructor.SelectedIndex = 0;
                ddlFicha.SelectedIndex = 0;
                MtListarAsignaciones();
            }
            catch (Exception ex)
            {
                MtScriptAlerta("Error al procesar la asignación del instructor: " + ex.Message);
            }
        }


        private void MtScriptAlerta(string mensaje)
        {
            string script = $"alert('{mensaje.Replace("'", "\\'")}');";
            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", script, true);
        }
    }
}