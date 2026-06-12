using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace PlanMejoramiento2.Vista.Administrador
{
    public partial class AsignacionAprendizFicha : System.Web.UI.Page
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
                MtCargarAprendices();
                MtCargarFichas();
                MtListarAsignaciones();
            }
        }


        private void MtCargarAprendices()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(strConexion))
                {
                    string query = @"SELECT a.IdAprendiz, (u.Nombre + ' ' + u.Apellido + ' (' + u.Documento + ')') AS NombreCompleto 
                                     FROM Aprendices a
                                     INNER JOIN Usuarios u ON a.IdUsuario = u.IdUsuario
                                     WHERE u.IdRol = 3
                                     ORDER BY u.Nombre ASC";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        con.Open();
                        ddlAprendiz.DataSource = cmd.ExecuteReader();
                        ddlAprendiz.DataTextField = "NombreCompleto";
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
                                        m.IdMatricula AS Id, 
                                        (u.Nombre + ' ' + u.Apellido) AS Aprendiz, 
                                        f.CodigoFicha AS Ficha, 
                                        a.Estado AS Estado
                                     FROM Matriculas m
                                     INNER JOIN Aprendices a ON m.IdAprendiz = a.IdAprendiz
                                     INNER JOIN Usuarios u ON a.IdUsuario = u.IdUsuario
                                     INNER JOIN Fichas f ON m.IdFicha = f.IdFicha
                                     ORDER BY m.IdMatricula DESC";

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
            if (ddlAprendiz.SelectedValue == "0" || ddlFicha.SelectedValue == "0")
            {
                MtScriptAlerta("Por favor, seleccione tanto al aprendiz como la ficha.");
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(strConexion))
                {
                    con.Open();

                    string queryValidar = "SELECT COUNT(*) FROM Matriculas WHERE IdAprendiz = @IdAprendiz AND IdFicha = @IdFicha";
                    using (SqlCommand cmdV = new SqlCommand(queryValidar, con))
                    {
                        cmdV.Parameters.AddWithValue("@IdAprendiz", ddlAprendiz.SelectedValue);
                        cmdV.Parameters.AddWithValue("@IdFicha", ddlFicha.SelectedValue);

                        int existe = (int)cmdV.ExecuteScalar();
                        if (existe > 0)
                        {
                            MtScriptAlerta("Este aprendiz ya se encuentra asignado a la ficha seleccionada.");
                            return;
                        }
                    }

                    string queryInsertar = @"INSERT INTO Matriculas (IdAprendiz, IdFicha) VALUES (@IdAprendiz, @IdFicha);
                                             UPDATE Aprendices SET IdFicha = @IdFicha WHERE IdAprendiz = @IdAprendiz;";

                    using (SqlCommand cmdI = new SqlCommand(queryInsertar, con))
                    {
                        cmdI.Parameters.AddWithValue("@IdAprendiz", ddlAprendiz.SelectedValue);
                        cmdI.Parameters.AddWithValue("@IdFicha", ddlFicha.SelectedValue);
                        cmdI.ExecuteNonQuery();
                    }
                }

                MtScriptAlerta("Aprendiz asignado a la ficha correctamente.");

                ddlAprendiz.SelectedIndex = 0;
                ddlFicha.SelectedIndex = 0;
                MtListarAsignaciones();
            }
            catch (Exception ex)
            {
                MtScriptAlerta("Error al procesar la asignación: " + ex.Message);
            }
        }


        private void MtScriptAlerta(string mensaje)
        {
            string script = $"alert('{mensaje.Replace("'", "\\'")}');";
            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", script, true);
        }
    }
}