using PlanMejoramiento2.Modelo;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace PlanMejoramiento2.Datos
{
    public class ProgramaD
    {
        public bool MtInsertarPrograma(Programa programa)
        {
            try
            {
                using (SqlConnection con = ConexionDB.MtAbrirConexion())
                {
                    string query = @"INSERT INTO Programa (CodigoPrograma, NombrePrograma, NivelFormacion, Estado) 
                                    VALUES (@Codigo, @Nombre, @Nivel, @Estado)";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@Codigo", programa.CodigoPrograma);
                        cmd.Parameters.AddWithValue("@Nombre", programa.NombrePrograma);
                        cmd.Parameters.AddWithValue("@Nivel", programa.NivelFormacion);
                        cmd.Parameters.AddWithValue("@Estado", programa.Estado);

                        con.Open();
                        int filasAfectadas = cmd.ExecuteNonQuery();
                        return filasAfectadas > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error en ProgramaD.MtInsertarPrograma: " + ex.Message);
            }
        }

        public DataTable MtObtenerProgramas()
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = ConexionDB.MtAbrirConexion())
                {
                    string query = "SELECT Id, CodigoPrograma, NombrePrograma, NivelFormacion, Estado FROM Programa";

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
                throw new Exception("Error en ProgramaD.MtObtenerProgramas: " + ex.Message);
            }
            return dt;
        }

        public bool MtModificarPrograma(Programa programa)
        {
            try
            {
                using (SqlConnection con = ConexionDB.MtAbrirConexion())
                {
                    string query = @"UPDATE Programa 
                                    SET CodigoPrograma = @Codigo, NombrePrograma = @Nombre, 
                                        NivelFormacion = @Nivel, Estado = @Estado 
                                    WHERE Id = @Id";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@Codigo", programa.CodigoPrograma);
                        cmd.Parameters.AddWithValue("@Nombre", programa.NombrePrograma);
                        cmd.Parameters.AddWithValue("@Nivel", programa.NivelFormacion);
                        cmd.Parameters.AddWithValue("@Estado", programa.Estado);
                        cmd.Parameters.AddWithValue("@Id", programa.Id);

                        con.Open();
                        int filasAfectadas = cmd.ExecuteNonQuery();
                        return filasAfectadas > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error en ProgramaD.MtModificarPrograma: " + ex.Message);
            }
        }

        public bool MtEliminarPrograma(int id)
        {
            try
            {
                using (SqlConnection con = ConexionDB.MtAbrirConexion())
                {
                    string query = "DELETE FROM Programa WHERE Id = @Id";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@Id", id);

                        con.Open();
                        int filasAfectadas = cmd.ExecuteNonQuery();
                        return filasAfectadas > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error en ProgramaD.MtEliminarPrograma: " + ex.Message);
            }
        }
    }
}