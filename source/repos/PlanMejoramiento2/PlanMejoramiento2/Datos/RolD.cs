using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace PlanMejoramiento2.Datos
{
    public class RolD
    {
        public DataTable MtObtenerRoles()
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = ConexionDB.MtAbrirConexion())
                {
                    string query = "SELECT Id, NombreRol FROM Rol";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        con.Open();
                        using (SqlDataAdapter da  = new SqlDataAdapter(cmd))
                        {
                            da.Fill(dt);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error en RolD.MtObtenerRoles: " + ex.Message);
            }
            return dt;
        }
    }
}