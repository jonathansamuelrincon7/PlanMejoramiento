using PlanMejoramiento2.Modelo;
using System;
using System.Data;
using System.Data.SqlClient;

namespace PlanMejoramiento2.Datos
{
    public class UsuarioD
    {
        public DataTable MtObtenerUsuarios()
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = ConexionDB.MtAbrirConexion())
                {
                    string query = @"SELECT u.Id, u.TipoDocumento, u.NumeroDocumento, u.Nombres, u.Apellidos, 
                                            u.Correo, u.Telefono, u.IdRol, r.NombreRol
                                     FROM Usuarios u
                                     INNER JOIN Rol r ON u.IdRol = r.Id";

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
                throw new Exception("Error en UsuarioD.MtObtenerUsuarios: " + ex.Message);
            }
            return dt;
        }

        public bool MtModificarUsuario(Usuario usuario)
        {
            try
            {
                using (SqlConnection con = ConexionDB.MtAbrirConexion())
                {
                    string query = @"UPDATE Usuarios 
                                    SET TipoDocumento = @Tipo, NumeroDocumento = @Doc, Nombres = @Nom, 
                                        Apellidos = @Ape, Correo = @Cor, Telefono = @Tel, IdRol = @Rol
                                    WHERE Id = @Id";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@Tipo", usuario.TipoDocumento);
                        cmd.Parameters.AddWithValue("@Doc", usuario.NumeroDocumento);
                        cmd.Parameters.AddWithValue("@Nom", usuario.Nombres);
                        cmd.Parameters.AddWithValue("@Ape", usuario.Apellidos);
                        cmd.Parameters.AddWithValue("@Cor", usuario.Correo);
                        cmd.Parameters.AddWithValue("@Tel", usuario.Telefono);
                        cmd.Parameters.AddWithValue("@Rol", usuario.IdRol);
                        cmd.Parameters.AddWithValue("@Id", usuario.Id);

                        con.Open();
                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error en UsuarioD.MtModificarUsuario: " + ex.Message);
            }
        }

        public bool MtCambiarContrasena(int idUsuario, string nuevaContrasena)
        {
            try
            {
                using (SqlConnection con = ConexionDB.MtAbrirConexion())
                {
                    string query = "UPDATE Usuarios SET Contrasena = @Pass WHERE Id = @Id";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@Pass", nuevaContrasena);
                        cmd.Parameters.AddWithValue("@Id", idUsuario);

                        con.Open();
                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error en UsuarioD.MtCambiarContrasena: " + ex.Message);
            }
        }
        public DataTable MtIniciarSesion(string correo, string contrasena)
        {
            DataTable dt = new DataTable();

            try
            {
                using (SqlConnection con = ConexionDB.MtAbrirConexion())
                {
                    string query = @"SELECT Id, Nombres, Apellidos, IdRol
                             FROM Usuarios
                             WHERE Correo = @Correo
                             AND Contrasena = @Contrasena";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@Correo", correo);
                        cmd.Parameters.AddWithValue("@Contrasena", contrasena);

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
                throw new Exception("Error en UsuarioD.MtIniciarSesion: " + ex.Message);
            }

            return dt;
        }
    }
}