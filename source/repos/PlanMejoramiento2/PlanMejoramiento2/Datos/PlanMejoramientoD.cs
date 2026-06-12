using PlanMejoramiento2.Modelo;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Net.NetworkInformation;
using System.Web;

namespace PlanMejoramiento2.Datos
{
    public class PlanMejoramientoD
    {
        public bool MtInsertarPlan(PlanesMejoramiento plan)
        {
            try
            {
                using (SqlConnection con = ConexionDB.MtAbrirConexion())
                {
                    string query = @"INSERT INTO PlanMejoramiento (TipoPlan, FechaAsignacion, FechaLimite, Observaciones, EstadoPlan, IdAprendiz, IdInstructor, IdPlanOrigen) 
                                     VALUES (@TipoPlan, @FechaAsignacion, @FechaLimite, @Observaciones, @EstadoPlan, @IdAprendiz, @IdInstructor, @IdPlanOrigen)";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@TipoPlan", plan.TipoPlan);
                        cmd.Parameters.AddWithValue("@FechaAsignacion", plan.FechaAsignacion);
                        cmd.Parameters.AddWithValue("@FechaLimite", plan.FechaLimite);
                        cmd.Parameters.AddWithValue("@Observaciones", plan.Observaciones);
                        cmd.Parameters.AddWithValue("@EstadoPlan", plan.EstadoPlan);
                        cmd.Parameters.AddWithValue("@IdAprendiz", plan.IdAprendiz);
                        cmd.Parameters.AddWithValue("@IdInstructor", plan.IdInstructor);
                        cmd.Parameters.AddWithValue("@IdPlanOrigen", plan.IdPlanOrigen ?? (object)DBNull.Value);

                        con.Open();
                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error en PlanMejoramientoD.MtInsertarPlan" + ex.Message);
            }
        }

        public DataTable MtObtenerPlanes()
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = ConexionDB.MtAbrirConexion())
                {
                    
                    string query = @"SELECT p.Id AS IdPlan, p.TipoPlan, p.FechaAsignacion, p.FechaLimite, p.Observaciones, p.EstadoPlan,
                                            uA.Nombres + ' ' + uA.Apellidos AS NombreAprendiz,
                                            uI.Nombres + ' ' + uI.Apellidos AS NombreInstructor
                                     FROM PlanMejoramiento p
                                     INNER JOIN Aprendiz a ON p.IdAprendiz = a.Id
                                     INNER JOIN Usuarios uA ON a.IdUsuario = uA.Id
                                     INNER JOIN Instructor i ON p.IdInstructor = i.Id
                                     INNER JOIN Usuarios uI ON i.IdUsuario = uI.Id";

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
                throw new Exception("Error en PlanMejoramientoD.MtObtenerPlanes: " + ex.Message);
            }
            return dt;
        }

        public bool MtInsertarActividad(ActividadesPlan actividad)
        {
            try
            {
                using (SqlConnection con = ConexionDB.MtAbrirConexion())
                {
                    string query = @"INSERT INTO ActividadPlan (DescripcionActividad, FechaEntrega, EstadoActividad, IdPlan) 
                                     VALUES (@DescripcionActividad, @FechaEntrega, @EstadoActividad, @IdPlan)";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@DescripcionActividad", actividad.DescripcionActividad);
                        cmd.Parameters.AddWithValue("@FechaEntrega", actividad.FechaEntrega);
                        cmd.Parameters.AddWithValue("@EstadoActividad", actividad.EstadoActividad);
                        cmd.Parameters.AddWithValue("@IdPlan", actividad.IdPlan);

                        con.Open();
                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error en PlanMejoramientoD.MtInsertarActividad: " + ex.Message);
            }
        }

        public DataTable MtObtenerActividadesPorPlan(int IdPlan)
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = ConexionDB.MtAbrirConexion())
                {
                    string query = "SELECT Id, DescripcionActividad, FechaEntrega, EstadoActividad FROM ActividadPlan WHERE IdPlan = @IdPlan";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@IdPlan", IdPlan);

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
                throw new Exception("Error en PlanMejoramientoD.MtObtenerActividadesPorPlan: " + ex.Message);
            }

            return dt;
        }

        
        public bool MtModificarEstadoPlan(int idPlan, string nuevoEstado)
        {
            try
            {
                using (SqlConnection con = ConexionDB.MtAbrirConexion())
                {
                    string query = "UPDATE PlanMejoramiento SET EstadoPlan = @EstadoPlan WHERE Id = @Id";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@EstadoPlan", nuevoEstado);
                        cmd.Parameters.AddWithValue("@Id", idPlan);

                        con.Open();
                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error en PlanMejoramientoD.MtModificarEstadoPlan: " + ex.Message);
            }
        }
    }
}