using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace PlanMejoramiento2.Datos
{
    public class CentroFormacionD
    {
        public DataTable MtObtenerCentrosFormacion()
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = ConexionDB.MtAbrirConexion())
                {
                    string query = "SELECT Id, NombreCentro FROM CentroFormacion";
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
                throw new Exception("Error en CentroFormacionD.MtObtenerCentrosFormacion" + ex.Message);
            }
            return dt;
        }
    }
}