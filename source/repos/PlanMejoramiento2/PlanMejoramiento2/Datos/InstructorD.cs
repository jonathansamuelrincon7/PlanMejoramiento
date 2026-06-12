using PlanMejoramiento2.Modelo;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace PlanMejoramiento2.Datos
{
    public class InstructorD
    {
        public bool MtInsertarInstructor(Instructor instructor, Usuario usuario)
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

                string queryInstructor = @"INSERT INTO Instructor (Especialidad, IdUsuario) 
                                           VALUES (@Especialidad, @IdUsuario)";

                using (SqlCommand cmdInst = new SqlCommand(queryInstructor, con, transaccion))
                {
                    cmdInst.Parameters.AddWithValue("@Especialidad", instructor.Especialidad);
                    cmdInst.Parameters.AddWithValue("@IdUsuario", idUsuarioGenerado);

                    cmdInst.ExecuteNonQuery();
                }

                transaccion.Commit();
                return true;
            }
            catch (Exception ex)
            {
                if (transaccion != null) transaccion.Rollback();
                throw new Exception("Error en InstructorD.MtInsertarInstructor: " + ex.Message);
            }
            finally
            {
                if (con != null && con.State == ConnectionState.Open) con.Close();
            }
        }

        public DataTable MtObtenerInstructores()
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = ConexionDB.MtAbrirConexion())
                {
                    string query = @"SELECT i.Id AS IdInstructor, i.Especialidad, i.IdUsuario,
                                            u.TipoDocumento, u.NumeroDocumento, u.Nombres, u.Apellidos, u.Correo, u.Telefono
                                     FROM Instructor i
                                     INNER JOIN Usuarios u ON i.IdUsuario = u.Id";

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
                throw new Exception("Error en InstructorD.MtObtenerInstructores: " + ex.Message);
            }
            return dt;
        }

        public bool MtModificarInstructor(Instructor instructor, Usuario usuario)
        {
            SqlConnection con = null;
            SqlTransaction transaccion = null;

            try
            {
                con = ConexionDB.MtAbrirConexion();
                con.Open();
                transaccion = con.BeginTransaction();

                string queryInstructor = "UPDATE Instructor SET Especialidad = @Especialidad WHERE Id = @IdInstructor";
                using (SqlCommand cmdInst = new SqlCommand(queryInstructor, con, transaccion))
                {
                    cmdInst.Parameters.AddWithValue("@Especialidad", instructor.Especialidad);
                    cmdInst.Parameters.AddWithValue("@IdInstructor", instructor.Id); 
                    cmdInst.ExecuteNonQuery();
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
                throw new Exception("Error en InstructorD.MtModificarInstructor: " + ex.Message);
            }
            finally
            {
                if (con != null && con.State == ConnectionState.Open) con.Close();
            }
        }

        public bool MtEliminarInstructor(int idUsuario)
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
                throw new Exception("Error en InstructorD.MtEliminarInstructor: " + ex.Message);
            }
        }

        public bool MtAsignarInstructorAFicha(int idInstructor, int idFicha)
        {
            try
            {
                using (SqlConnection con = ConexionDB.MtAbrirConexion())
                {
                    string query = "INSERT INTO AsignacionInstructorFicha (IdInstructor, IdFicha) VALUES (@IdInstructor, @IdFicha)";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@IdInstructor", idInstructor);
                        cmd.Parameters.AddWithValue("@IdFicha", idFicha);
                        con.Open();
                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error en InstructorD.MtAsignarInstructorAFicha: " + ex.Message);
            }
        }
    }
}