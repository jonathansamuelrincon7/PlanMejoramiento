using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace PlanMejoramiento2.Vista.Aprendiz
{
    public partial class SubirEvidencia : System.Web.UI.Page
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
                MtCargarPlanesActivos();
            }
        }

        private void MtCargarPlanesActivos()
        {
            int idUsuarioLogueado = Convert.ToInt32(Session["IdUsuario"]);

            try
            {
                using (SqlConnection con = new SqlConnection(strConexion))
                {
                    string query = @"SELECT pm.IdPlan, ('Plan #' + CAST(pm.IdPlan AS VARCHAR) + ' - ' + pm.TipoPlan) AS DescripcionPlan
                                     FROM PlanesMejoramiento pm
                                     INNER JOIN Aprendices a ON pm.IdAprendiz = a.IdAprendiz
                                     WHERE a.IdUsuario = @IdUsuario AND pm.EstadoPlan <> 'Aprobado'
                                     ORDER BY pm.IdPlan DESC";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@IdUsuario", idUsuarioLogueado);
                        con.Open();

                        ddlPlanes.DataSource = cmd.ExecuteReader();
                        ddlPlanes.DataTextField = "DescripcionPlan";
                        ddlPlanes.DataValueField = "IdPlan";
                        ddlPlanes.DataBind();
                    }
                }
                ddlPlanes.Items.Insert(0, new ListItem("-- Seleccione un plan activo --", "0"));
            }
            catch (Exception ex)
            {
                MtMostrarMensaje("Error al cargar los planes: " + ex.Message, "danger");
            }
        }

        protected void btnEnviar_Click(object sender, EventArgs e)
        {
            if (ddlPlanes.SelectedValue == "0")
            {
                MtMostrarMensaje("Debe seleccionar un Plan de Mejoramiento de la lista.", "warning");
                return;
            }

            if (!fileEvidencia.HasFile)
            {
                MtMostrarMensaje("Por favor, adjunte un archivo como evidencia de su entrega.", "warning");
                return;
            }

            try
            {
                string extension = Path.GetExtension(fileEvidencia.FileName).ToLower();
                string[] extensionesPermitidas = { ".pdf", ".zip", ".rar", ".docx", ".xlsx" };
                bool extensionValida = false;

                foreach (string ext in extensionesPermitidas)
                {
                    if (extension == ext)
                    {
                        extensionValida = true;
                        break;
                    }
                }

                if (!extensionValida)
                {
                    MtMostrarMensaje("Formato de archivo no permitido. Utilice PDF, ZIP, RAR o DOCX.", "danger");
                    return;
                }

                if (fileEvidencia.PostedFile.ContentLength > 10 * 1024 * 1024)
                {
                    MtMostrarMensaje("El archivo excede el tamaño máximo recomendado de 10MB.", "danger");
                    return;
                }

                string nombreUnicoArchivo = Guid.NewGuid().ToString() + extension;
                string rutaCarpeta = Server.MapPath("~/ArchivosEvidencias/");

                if (!Directory.Exists(rutaCarpeta))
                {
                    Directory.CreateDirectory(rutaCarpeta);
                }

                string rutaCompleta = Path.Combine(rutaCarpeta, nombreUnicoArchivo);
                fileEvidencia.SaveAs(rutaCompleta);

                using (SqlConnection con = new SqlConnection(strConexion))
                {
                    string query = @"INSERT INTO EvidenciasActividad (IdPlan, ArchivoRuta, ObservacionesAprendiz, FechaEntrega, EstadoEvidencia) 
                                     VALUES (@IdPlan, @Ruta, @Observaciones, GETDATE(), 'Entregado');
                                     
                                     UPDATE PlanesMejoramiento 
                                     SET EstadoPlan = 'En Revisión' 
                                     WHERE IdPlan = @IdPlan AND EstadoPlan = 'Asignado';";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@IdPlan", ddlPlanes.SelectedValue);
                        cmd.Parameters.AddWithValue("@Ruta", "~/ArchivosEvidencias/" + nombreUnicoArchivo);
                        cmd.Parameters.AddWithValue("@Observaciones", txtObservaciones.Text.Trim());

                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }

                txtObservaciones.Text = "";
                ddlPlanes.SelectedIndex = 0;
                MtMostrarMensaje("Evidencia enviada de manera exitosa. El estado del plan ha cambiado a 'En Revisión'.", "success");
            }
            catch (Exception ex)
            {
                MtMostrarMensaje("Error al procesar el envío de la evidencia: " + ex.Message, "danger");
            }
        }

        private void MtMostrarMensaje(string texto, string tipo)
        {
            lblMensaje.Text = texto;
            lblMensaje.CssClass = $"alert alert-{tipo} d-block mb-3";
            lblMensaje.Visible = true;
        }
    }
}