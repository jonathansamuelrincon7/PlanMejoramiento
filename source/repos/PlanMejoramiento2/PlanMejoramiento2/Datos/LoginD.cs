using PlanMejoramiento2.Modelo;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace PlanMejoramiento2.Datos
{
    public class LoginD
    {
        public DataTable MtIniciarSesion(string correo, string contrasena)
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = ConexionDB.MtAbrirConexion())
                {
                    string query = @"SELECT Id, Nombres, Apellidos, Correo, IdRol 
                                     FROM Usuarios 
                                     WHERE Correo = @Correo AND Contrasena = @Contrasena";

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
                throw new Exception("Error en LoginD.MtIniciarSesion: " + ex.Message);
            }
            return dt;
        }
    }
}