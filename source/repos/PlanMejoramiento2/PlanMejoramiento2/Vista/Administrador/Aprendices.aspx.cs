using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace PlanMejoramiento2.Vista.Administrador
{
    public partial class Aprendices : System.Web.UI.Page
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
                MtCargarFichas();      
                MtListarAprendices();  
                MtAlternarBotones(true); 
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
                ddlFicha.Items.Insert(0, new ListItem("-- Seleccione Ficha --", "0"));
            }
            catch (Exception ex)
            {
                MtScriptAlerta("Error al cargar fichas: " + ex.Message);
            }
        }

        private void MtListarAprendices()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(strConexion))
                {
                    string query = @"SELECT 
                                        a.IdAprendiz AS Id, 
                                        u.Documento AS NumeroDocumento, 
                                        u.Nombre AS Nombres, 
                                        u.Apellido AS Apellidos, 
                                        u.Correo, 
                                        a.Telefono, 
                                        f.CodigoFicha AS Ficha, 
                                        a.Estado
                                     FROM Aprendices a
                                     INNER JOIN Usuarios u ON a.IdUsuario = u.IdUsuario
                                     LEFT JOIN Fichas f ON a.IdFicha = f.IdFicha
                                     WHERE u.IdRol = 3";
                                     

                    using (SqlDataAdapter da = new SqlDataAdapter(query, con))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        gvAprendices.DataSource = dt;
                        gvAprendices.DataBind();
                    }
                }
            }
            catch (Exception ex)
            {
                MtScriptAlerta("Error al listar aprendices: " + ex.Message);
            }
        }

        private void MtLimpiarCampos()
        {
            ViewState["IdSeleccionado"] = null;

            ddlTipoDocumento.SelectedIndex = 0;
            txtDocumento.Text = "";
            txtNombres.Text = "";
            txtApellidos.Text = "";
            txtCorreo.Text = "";
            txtTelefono.Text = "";
            ddlFicha.SelectedIndex = 0;
            ddlEstado.SelectedIndex = 0;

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
            if (string.IsNullOrEmpty(txtDocumento.Text) || string.IsNullOrEmpty(txtNombres.Text) || ddlFicha.SelectedValue == "0")
            {
                MtScriptAlerta("Documento, Nombres y Ficha son requeridos obligatoriamente.");
                return;
            }

            using (SqlConnection con = new SqlConnection(strConexion))
            {
                con.Open();
                SqlTransaction transaccion = con.BeginTransaction();

                try
                {
                    string queryUsuario = @"INSERT INTO Usuarios (TipoDocumento, Documento, Nombre, Apellido, Correo, Contrasenia, IdRol) 
                                            OUTPUT INSERTED.IdUsuario 
                                            VALUES (@TipoDoc, @Doc, @Nom, @Ape, @Correo, @Doc, 3)";

                    int nuevoIdUsuario = 0;

                    using (SqlCommand cmdU = new SqlCommand(queryUsuario, con, transaccion))
                    {
                        cmdU.Parameters.AddWithValue("@TipoDoc", ddlTipoDocumento.SelectedValue);
                        cmdU.Parameters.AddWithValue("@Doc", txtDocumento.Text.Trim());
                        cmdU.Parameters.AddWithValue("@Nom", txtNombres.Text.Trim());
                        cmdU.Parameters.AddWithValue("@Ape", txtApellidos.Text.Trim());
                        cmdU.Parameters.AddWithValue("@Correo", txtCorreo.Text.Trim());

                        nuevoIdUsuario = (int)cmdU.ExecuteScalar();
                    }

                    string queryAprendiz = @"INSERT INTO Aprendices (IdUsuario, Telefono, IdFicha, Estado) 
                                             VALUES (@IdUsuario, @Tel, @IdFicha, @Estado)";

                    using (SqlCommand cmdA = new SqlCommand(queryAprendiz, con, transaccion))
                    {
                        cmdA.Parameters.AddWithValue("@IdUsuario", nuevoIdUsuario);
                        cmdA.Parameters.AddWithValue("@Tel", txtTelefono.Text.Trim());
                        cmdA.Parameters.AddWithValue("@IdFicha", ddlFicha.SelectedValue);
                        cmdA.Parameters.AddWithValue("@Estado", ddlEstado.SelectedValue);

                        cmdA.ExecuteNonQuery();
                    }

                    transaccion.Commit();
                    MtScriptAlerta("Aprendiz registrado de manera exitosa.");
                    MtLimpiarCampos();
                    MtListarAprendices();
                }
                catch (Exception ex)
                {
                    transaccion.Rollback();
                    MtScriptAlerta("Error al registrar aprendiz: " + ex.Message);
                }
            }
        }

        protected void btnModificar_Click(object sender, EventArgs e)
        {
            if (ViewState["IdSeleccionado"] == null)
            {
                MtScriptAlerta("Seleccione primero un aprendiz del listado inferior.");
                return;
            }

            using (SqlConnection con = new SqlConnection(strConexion))
            {
                con.Open();
                SqlTransaction transaccion = con.BeginTransaction();

                try
                {
                    string queryAprendiz = @"UPDATE Aprendices 
                                             SET Telefono = @Tel, IdFicha = @IdFicha, Estado = @Estado 
                                             WHERE IdAprendiz = @Id";

                    using (SqlCommand cmdA = new SqlCommand(queryAprendiz, con, transaccion))
                    {
                        cmdA.Parameters.AddWithValue("@Id", ViewState["IdSeleccionado"].ToString());
                        cmdA.Parameters.AddWithValue("@Tel", txtTelefono.Text.Trim());
                        cmdA.Parameters.AddWithValue("@IdFicha", ddlFicha.SelectedValue);
                        cmdA.Parameters.AddWithValue("@Estado", ddlEstado.SelectedValue);
                        cmdA.ExecuteNonQuery();
                    }

                    string queryUsuario = @"UPDATE Usuarios 
                                            SET TipoDocumento = @TipoDoc, Documento = @Doc, 
                                                Nombre = @Nom, Apellido = @Ape, Correo = @Correo 
                                            WHERE IdUsuario = (SELECT IdUsuario FROM Aprendices WHERE IdAprendiz = @Id)";

                    using (SqlCommand cmdU = new SqlCommand(queryUsuario, con, transaccion))
                    {
                        cmdU.Parameters.AddWithValue("@Id", ViewState["IdSeleccionado"].ToString());
                        cmdU.Parameters.AddWithValue("@TipoDoc", ddlTipoDocumento.SelectedValue);
                        cmdU.Parameters.AddWithValue("@Doc", txtDocumento.Text.Trim());
                        cmdU.Parameters.AddWithValue("@Nom", txtNombres.Text.Trim());
                        cmdU.Parameters.AddWithValue("@Ape", txtApellidos.Text.Trim());
                        cmdU.Parameters.AddWithValue("@Correo", txtCorreo.Text.Trim());
                        cmdU.ExecuteNonQuery();
                    }

                    transaccion.Commit();
                    MtScriptAlerta("Información del aprendiz actualizada.");
                    MtLimpiarCampos();
                    MtListarAprendices();
                }
                catch (Exception ex)
                {
                    transaccion.Rollback();
                    MtScriptAlerta("Error al modificar: " + ex.Message);
                }
            }
        }

        protected void btnEliminar_Click(object sender, EventArgs e)
        {
            if (ViewState["IdSeleccionado"] == null)
            {
                MtScriptAlerta("Seleccione el aprendiz a eliminar.");
                return;
            }

            using (SqlConnection con = new SqlConnection(strConexion))
            {
                con.Open();
                SqlTransaction transaccion = con.BeginTransaction();

                try
                {
                    string qGetId = "SELECT IdUsuario FROM Aprendices WHERE IdAprendiz = @Id";
                    int idUsuario = 0;
                    using (SqlCommand cmdGet = new SqlCommand(qGetId, con, transaccion))
                    {
                        cmdGet.Parameters.AddWithValue("@Id", ViewState["IdSeleccionado"].ToString());
                        idUsuario = Convert.ToInt32(cmdGet.ExecuteScalar());
                    }

                    string qDelAprendiz = "DELETE FROM Aprendices WHERE IdAprendiz = @Id";
                    using (SqlCommand cmdA = new SqlCommand(qDelAprendiz, con, transaccion))
                    {
                        cmdA.Parameters.AddWithValue("@Id", ViewState["IdSeleccionado"].ToString());
                        cmdA.ExecuteNonQuery();
                    }

                    string qDelUsuario = "DELETE FROM Usuarios WHERE IdUsuario = @IdUsr";
                    using (SqlCommand cmdU = new SqlCommand(qDelUsuario, con, transaccion))
                    {
                        cmdU.Parameters.AddWithValue("@IdUsr", idUsuario);
                        cmdU.ExecuteNonQuery();
                    }

                    transaccion.Commit();
                    MtScriptAlerta("Aprendiz eliminado correctamente del sistema.");
                    MtLimpiarCampos();
                    MtListarAprendices();
                }
                catch (Exception)
                {
                    transaccion.Rollback();
                    MtScriptAlerta("No se puede eliminar el aprendiz ya que cuenta con planes de mejoramiento históricos registrados.");
                }
            }
        }

        protected void btnLimpiar_Click(object sender, EventArgs e)
        {
            MtLimpiarCampos();
        }


        protected void gvAprendices_SelectedIndexChanged(object sender, EventArgs e)
        {
            GridViewRow fila = gvAprendices.SelectedRow;

            ViewState["IdSeleccionado"] = fila.Cells[0].Text; 
            txtDocumento.Text = fila.Cells[1].Text;
            txtNombres.Text = fila.Cells[2].Text;
            txtApellidos.Text = fila.Cells[3].Text;
            txtCorreo.Text = fila.Cells[4].Text.Replace("&nbsp;", "");
            txtTelefono.Text = fila.Cells[5].Text.Replace("&nbsp;", "");

            string fichaFila = fila.Cells[6].Text;
            ListItem itemFicha = ddlFicha.Items.FindByText(fichaFila);
            if (itemFicha != null) ddlFicha.SelectedValue = itemFicha.Value;

            string estadoFila = fila.Cells[7].Text;
            if (ddlEstado.Items.FindByValue(estadoFila) != null) ddlEstado.SelectedValue = estadoFila;

            MtAlternarBotones(false);
        }
    }
}