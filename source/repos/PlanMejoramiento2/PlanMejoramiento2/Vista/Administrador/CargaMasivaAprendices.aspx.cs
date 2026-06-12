using System;
using System.Configuration;
using System.Data;
using System.Data.OleDb;
using System.Data.SqlClient;
using System.IO;
using System.Web.UI;

namespace PlanMejoramiento2.Vista.Administrador
{
    public partial class CargaMasivaAprendices : System.Web.UI.Page
    {
        private readonly string strConexion = ConfigurationManager.ConnectionStrings["ConexionBD"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["IdRol"] == null || Session["IdRol"].ToString() != "1")
            {
                Response.Redirect("~/Login.aspx");
                return;
            }
        }

        protected void btnCargar_Click(object sender, EventArgs e)
        {
            if (!fuExcel.HasFile)
            {
                MtMostrarMensaje("Por favor, seleccione un archivo.", "warning");
                return;
            }

            string extension = Path.GetExtension(fuExcel.FileName).ToLower();
            if (extension != ".xlsx" && extension != ".xls")
            {
                MtMostrarMensaje("El formato de archivo no es válido. Debe ser .xlsx o .xls.", "danger");
                return;
            }

            try
            {
                string nombreArchivo = Guid.NewGuid().ToString() + extension;
                string rutaCarpeta = Server.MapPath("~/ArchivosEvidencias/");

                if (!Directory.Exists(rutaCarpeta))
                {
                    Directory.CreateDirectory(rutaCarpeta);
                }

                string rutaCompleta = Path.Combine(rutaCarpeta, nombreArchivo);
                fuExcel.SaveAs(rutaCompleta);

                string conexionExcel = "";
                if (extension == ".xls")
                {
                    conexionExcel = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + rutaCompleta + ";Extended Properties='Excel 8.0;HDR=YES;IMEX=1';";
                }
                else if (extension == ".xlsx")
                {
                    conexionExcel = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + rutaCompleta + ";Extended Properties='Excel 12.0 Xml;HDR=YES;IMEX=1';";
                }

                DataTable dtExcel = new DataTable();
                using (OleDbConnection conExcel = new OleDbConnection(conexionExcel))
                {
                    conExcel.Open();
                    DataTable dtEsquema = conExcel.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null);
                    if (dtEsquema == null || dtEsquema.Rows.Count == 0)
                    {
                        MtMostrarMensaje("No se encontraron hojas en el archivo.", "danger");
                        return;
                    }

                    string nombreHoja = dtEsquema.Rows[0]["TABLE_NAME"].ToString();
                    string queryHoja = "SELECT * FROM [" + nombreHoja + "]";

                    using (OleDbDataAdapter da = new OleDbDataAdapter(queryHoja, conExcel))
                    {
                        da.Fill(dtExcel);
                    }
                }

                if (File.Exists(rutaCompleta))
                {
                    File.Delete(rutaCompleta);
                }

                gvExcel.DataSource = dtExcel;
                gvExcel.DataBind();

                DataTable dtErrores = new DataTable();
                dtErrores.Columns.Add("Fila");
                dtErrores.Columns.Add("Documento");
                dtErrores.Columns.Add("Error");

                int procesados = 0;
                int errores = 0;

                for (int i = 0; i < dtExcel.Rows.Count; i++)
                {
                    DataRow fila = dtExcel.Rows[i];
                    string tipoDoc = fila["TipoDocumento"] != DBNull.Value ? fila["TipoDocumento"].ToString().Trim() : "";
                    string documento = fila["Documento"] != DBNull.Value ? fila["Documento"].ToString().Trim() : "";
                    string nombre = fila["Nombre"] != DBNull.Value ? fila["Nombre"].ToString().Trim() : "";
                    string apellido = fila["Apellido"] != DBNull.Value ? fila["Apellido"].ToString().Trim() : "";
                    string correo = fila["Correo"] != DBNull.Value ? fila["Correo"].ToString().Trim() : "";
                    string telefono = fila["Telefono"] != DBNull.Value ? fila["Telefono"].ToString().Trim() : "";
                    string codigoFicha = fila["Ficha"] != DBNull.Value ? fila["Ficha"].ToString().Trim() : "";

                    if (string.IsNullOrEmpty(documento) || string.IsNullOrEmpty(nombre) || string.IsNullOrEmpty(codigoFicha))
                    {
                        dtErrores.Rows.Add(i + 2, documento, "Campos obligatorios vacíos (Documento, Nombre o Ficha).");
                        errores++;
                        continue;
                    }

                    using (SqlConnection con = new SqlConnection(strConexion))
                    {
                        con.Open();

                        string qFicha = "SELECT IdFicha FROM Fichas WHERE CodigoFicha = @CodFicha";
                        int idFicha = 0;
                        using (SqlCommand cmdF = new SqlCommand(qFicha, con))
                        {
                            cmdF.Parameters.AddWithValue("@CodFicha", codigoFicha);
                            object resFicha = cmdF.ExecuteScalar();
                            if (resFicha != null)
                            {
                                idFicha = Convert.ToInt32(resFicha);
                            }
                        }

                        if (idFicha == 0)
                        {
                            dtErrores.Rows.Add(i + 2, documento, "La ficha " + codigoFicha + " no existe en el sistema.");
                            errores++;
                            continue;
                        }

                        string qExiste = "SELECT COUNT(*) FROM Usuarios WHERE Documento = @Doc";
                        using (SqlCommand cmdE = new SqlCommand(qExiste, con))
                        {
                            cmdE.Parameters.AddWithValue("@Doc", documento);
                            int existeUser = (int)cmdE.ExecuteScalar();
                            if (existeUser > 0)
                            {
                                dtErrores.Rows.Add(i + 2, documento, "El documento ya se encuentra registrado.");
                                errores++;
                                continue;
                            }
                        }

                        SqlTransaction transaccion = con.BeginTransaction();
                        try
                        {
                            string qUsuario = @"INSERT INTO Usuarios (TipoDocumento, Documento, Nombre, Apellido, Correo, Contrasenia, IdRol) 
                                                OUTPUT INSERTED.IdUsuario 
                                                VALUES (@TipoDoc, @Doc, @Nom, @Ape, @Correo, @Doc, 3)";

                            int nuevoIdUsuario = 0;
                            using (SqlCommand cmdU = new SqlCommand(qUsuario, con, transaccion))
                            {
                                cmdU.Parameters.AddWithValue("@TipoDoc", string.IsNullOrEmpty(tipoDoc) ? "CC" : tipoDoc);
                                cmdU.Parameters.AddWithValue("@Doc", documento);
                                cmdU.Parameters.AddWithValue("@Nom", nombre);
                                cmdU.Parameters.AddWithValue("@Ape", apellido);
                                cmdU.Parameters.AddWithValue("@Correo", correo);
                                nuevoIdUsuario = (int)cmdU.ExecuteScalar();
                            }

                            string qAprendiz = @"INSERT INTO Aprendices (IdUsuario, Telefono, IdFicha, Estado) 
                                                 VALUES (@IdUsuario, @Tel, @IdFicha, 'En Formación')";
                            using (SqlCommand cmdA = new SqlCommand(qAprendiz, con, transaccion))
                            {
                                cmdA.Parameters.AddWithValue("@IdUsuario", nuevoIdUsuario);
                                cmdA.Parameters.AddWithValue("@Tel", telefono);
                                cmdA.Parameters.AddWithValue("@IdFicha", idFicha);
                                cmdA.ExecuteNonQuery();
                            }

                            string qMatricula = "INSERT INTO Matriculas (IdAprendiz, IdFicha) VALUES ((SELECT IdAprendiz FROM Aprendices WHERE IdUsuario = @IdUsuario), @IdFicha)";
                            using (SqlCommand cmdM = new SqlCommand(qMatricula, con, transaccion))
                            {
                                cmdM.Parameters.AddWithValue("@IdUsuario", nuevoIdUsuario);
                                cmdM.Parameters.AddWithValue("@IdFicha", idFicha);
                                cmdM.ExecuteNonQuery();
                            }

                            transaccion.Commit();
                            procesados++;
                        }
                        catch (Exception ex)
                        {
                            transaccion.Rollback();
                            dtErrores.Rows.Add(i + 2, documento, "Error interno: " + ex.Message);
                            errores++;
                        }
                    }
                }

                gvErrores.DataSource = dtErrores;
                gvErrores.DataBind();

                MtMostrarMensaje($"Proceso terminado. Registrados con éxito: {procesados}. Errores: {errores}.", errores > 0 ? "warning" : "success");
            }
            catch (Exception ex)
            {
                MtMostrarMensaje("Error al procesar el archivo: " + ex.Message, "danger");
            }
        }

        private void MtMostrarMensaje(string texto, string tipo)
        {
            lblMensaje.Text = texto;
            lblMensaje.CssClass = $"alert alert-{tipo} d-block";
            lblMensaje.Visible = true;
        }
    }
}