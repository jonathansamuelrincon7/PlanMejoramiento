using PlanMejoramiento2.Modelo;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace PlanMejoramiento2.Datos
{
    public class AprendizD
    {
        public bool MtInsertarAprendiz(Aprendiz aprendiz, Usuario usuario)
        {
            SqlConnection con = null;
            SqlTransaction transaccion = null;

            try
            {
                con = ConexionDB.MtAbrirConexion();
                con.Open();

                transaccion = con.BeginTransaction();

                string queryUsuario = @"INSERT INTO Usuarios (TipoDocumento, NumeroDocumento, Nombres, Apellidos, Correo, Telefono, Contrasena, IdRol) 
                                        VALUES (@TipoDoc, @NumDoc, @Nombres, @Apellidos, @Correo, @Telefono, @Contrasena, @IdRol);
                                        SELECT SCOPE_IDENTITY();";

                int idUsuarioGenerado = 0;

                using (SqlCommand cmdUser = new SqlCommand(queryUsuario, con, transaccion))
                {
                    cmdUser.Parameters.AddWithValue("@TipoDoc", usuario.TipoDocumento);
                    cmdUser.Parameters.AddWithValue("@NumDoc", usuario.NumeroDocumento);
                    cmdUser.Parameters.AddWithValue("@Nombres", usuario.Nombres);
                    cmdUser.Parameters.AddWithValue("@Apellidos", usuario.Apellidos);
                    cmdUser.Parameters.AddWithValue("@Correo", usuario.Correo);
                    cmdUser.Parameters.AddWithValue("@Telefono", usuario.Telefono);
                    cmdUser.Parameters.AddWithValue("@Contrasena", usuario.Contrasena);
                    cmdUser.Parameters.AddWithValue("@IdRol", usuario.IdRol);

                    idUsuarioGenerado = Convert.ToInt32(cmdUser.ExecuteScalar());
                }

                string queryAprendiz = @"INSERT INTO Aprendiz (IdFicha, IdUsuario) 
                                         VALUES (@IdFicha, @IdUsuario)";

                using (SqlCommand cmdApren = new SqlCommand(queryAprendiz, con, transaccion))
                {
                    cmdApren.Parameters.AddWithValue("@IdFicha", aprendiz.IdFicha);
                    cmdApren.Parameters.AddWithValue("@IdUsuario", idUsuarioGenerado);

                    cmdApren.ExecuteNonQuery();
                }

                transaccion.Commit();
                return true;
            }
            catch (Exception ex)
            {
                if (transaccion != null) transaccion.Rollback();
                throw new Exception("Error en AprendizD.MtInsertarAprendiz: " + ex.Message);
            }
            finally
            {
                if (con != null && con.State == ConnectionState.Open) con.Close();
            }
        }

 
        public DataTable MtObtenerAprendices()
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = ConexionDB.MtAbrirConexion())
                {
                    string query = @"SELECT a.Id AS IdAprendiz, a.IdFicha, a.IdUsuario,
                                            f.CodigoFicha,
                                            u.TipoDocumento, u.NumeroDocumento, u.Nombres, u.Apellidos, u.Correo, u.Telefono
                                     FROM Aprendiz a
                                     INNER JOIN Usuarios u ON a.IdUsuario = u.Id
                                     INNER JOIN Ficha f ON a.IdFicha = f.Id";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        con.Open();
                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            da.Fill(dt);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error en AprendizD.MtObtenerAprendices: " + ex.Message);
            }
            return dt;
        }

        public bool MtModificarAprendiz(Aprendiz aprendiz, Usuario usuario)
        {
            SqlConnection con = null;
            SqlTransaction transaccion = null;

            try
            {
                con = ConexionDB.MtAbrirConexion();
                con.Open();
                transaccion = con.BeginTransaction();

                string queryAprendiz = "UPDATE Aprendiz SET IdFicha = @IdFicha WHERE Id = @IdAprendiz";
                using (SqlCommand cmdApren = new SqlCommand(queryAprendiz, con, transaccion))
                {
                    cmdApren.Parameters.AddWithValue("@IdFicha", aprendiz.IdFicha);
                    cmdApren.Parameters.AddWithValue("@IdAprendiz", aprendiz.Id);
                    cmdApren.ExecuteNonQuery();
                }

                string queryUsuario = @"UPDATE Usuarios 
                                        SET TipoDocumento = @TipoDoc, NumeroDocumento = @NumDoc, Nombres = @Nombres, 
                                            Apellidos = @Apellidos, Correo = @Correo, Telefono = @Telefono 
                                        WHERE Id = @IdUsuario";

                using (SqlCommand cmdUser = new SqlCommand(queryUsuario, con, transaccion))
                {
                    cmdUser.Parameters.AddWithValue("@TipoDoc", usuario.TipoDocumento);
                    cmdUser.Parameters.AddWithValue("@NumDoc", usuario.NumeroDocumento);
                    cmdUser.Parameters.AddWithValue("@Nombres", usuario.Nombres);
                    cmdUser.Parameters.AddWithValue("@Apellidos", usuario.Apellidos);
                    cmdUser.Parameters.AddWithValue("@Correo", usuario.Correo);
                    cmdUser.Parameters.AddWithValue("@Telefono", usuario.Telefono);
                    cmdUser.Parameters.AddWithValue("@IdUsuario", usuario.Id);

                    cmdUser.ExecuteNonQuery();
                }

                transaccion.Commit();
                return true;
            }
            catch (Exception ex)
            {
                if (transaccion != null) transaccion.Rollback();
                throw new Exception("Error en AprendizD.MtModificarAprendiz: " + ex.Message);
            }
            finally
            {
                if (con != null && con.State == ConnectionState.Open) con.Close();
            }
        }

        public bool MtEliminarAprendiz(int idUsuario)
        {
            try
            {
                using (SqlConnection con = ConexionDB.MtAbrirConexion())
                {
                    string query = "DELETE FROM Usuarios WHERE Id = @IdUsuario";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@IdUsuario", idUsuario);
                        con.Open();
                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error en AprendizD.MtEliminarAprendiz: " + ex.Message);
            }
        }
    }
}