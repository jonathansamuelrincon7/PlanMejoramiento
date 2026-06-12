using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using PlanMejoramiento2.Modelo;

namespace PlanMejoramiento2.Datos
{
    public class FichaD
    {
        public bool MtInsertarFicha(Ficha ficha)
        {
            try
            {
                using (SqlConnection con = ConexionDB.MtAbrirConexion())
                {
                    string query = @"INSERT INTO Ficha (NumeroFicha, Jornada, FechaIngreso, FechaFinal, Descripcion, Estado, IdPrograma, IdCentroFormacion) 
                                    VALUES (@NumeroFicha, @Jornada, @FechaIngreso, @FechaFinal, @Descripcion, @Estado, @IdPrograma, @IdCentroFormacion)";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@NumeroFicha", ficha.NumeroFicha);
                        cmd.Parameters.AddWithValue("@Jornada", ficha.Jornada);
                        cmd.Parameters.AddWithValue("@FechaIngreso", ficha.FechaIngreso);
                        cmd.Parameters.AddWithValue("@FechaFinal", ficha.FechaFinal);
                        cmd.Parameters.AddWithValue("@Descripcion", ficha.Descripcion);
                        cmd.Parameters.AddWithValue("@Estado", ficha.Estado);
                        cmd.Parameters.AddWithValue("@IdPrograma", ficha.IdPrograma);
                        cmd.Parameters.AddWithValue("@IdCentroFormacion", ficha.IdCentroFormacion);

                        con.Open();
                        int filasAfectadas = cmd.ExecuteNonQuery();
                        return filasAfectadas > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error en FichaD.MtInsertarFicha: " + ex.Message);
            }
        }

        public DataTable MtObtenerFichas()
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = ConexionDB.MtAbrirConexion())
                {
                    string query = @"SELECT f.Id, f.NumeroFicha, f.Jornada, f.FechaIngreso, f.FechaFinal, f.Descripcion, f.Estado, 
                                            p.NombrePrograma, c.NombreCentro 
                                     FROM Ficha f
                                     INNER JOIN Programa p ON f.IdPrograma = p.Id
                                     INNER JOIN CentroFormacion c ON f.IdCentroFormacion = c.Id";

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
                throw new Exception("Error en FichaD.MtObtenerFichas: " + ex.Message);
            }
            return dt;
        }

        public bool MtModificarFicha(Ficha ficha)
        {
            try
            {
                using (SqlConnection con = ConexionDB.MtAbrirConexion())
                {
                    string query = @"UPDATE Ficha 
                                    SET NumeroFicha = @NumeroFicha, Jornada = @Jornada, FechaIngreso = @FechaIngreso, 
                                        FechaFinal = @FechaFinal, Descripcion = @Descripcion, Estado = @Estado, 
                                        IdPrograma = @IdPrograma, IdCentroFormacion = @IdCentroFormacion 
                                    WHERE Id = @Id";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@Id", ficha.Id);
                        cmd.Parameters.AddWithValue("@NumeroFicha", ficha.NumeroFicha);
                        cmd.Parameters.AddWithValue("@Jornada", ficha.Jornada);
                        cmd.Parameters.AddWithValue("@FechaIngreso", ficha.FechaIngreso);
                        cmd.Parameters.AddWithValue("@FechaFinal", ficha.FechaFinal);
                        cmd.Parameters.AddWithValue("@Descripcion", ficha.Descripcion);
                        cmd.Parameters.AddWithValue("@Estado", ficha.Estado);
                        cmd.Parameters.AddWithValue("@IdPrograma", ficha.IdPrograma);
                        cmd.Parameters.AddWithValue("@IdCentroFormacion", ficha.IdCentroFormacion);

                        con.Open();
                        int filasAfectadas = cmd.ExecuteNonQuery();
                        return filasAfectadas > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error en FichaD.MtModificarFicha: " + ex.Message);
            }
        }

        public bool MtEliminarFicha(int id)
        {
            try
            {
                using (SqlConnection con = ConexionDB.MtAbrirConexion())
                {
                    string query = "DELETE FROM Ficha WHERE Id = @Id";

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
                throw new Exception("Error en FichaD.MtEliminarFicha: " + ex.Message);
            }
        }
    }
}