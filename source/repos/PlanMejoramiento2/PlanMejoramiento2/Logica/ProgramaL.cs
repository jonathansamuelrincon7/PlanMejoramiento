using System;
using System.Data;
using PlanMejoramiento2.Modelo;
using PlanMejoramiento2.Datos;

namespace PlanMejoramiento2.Logica
{
    public class ProgramaL
    {
        private ProgramaD programaD = new ProgramaD();

        public bool MtRegistrarPrograma(Programa programa)
        {
            if (string.IsNullOrEmpty(programa.CodigoPrograma)) return false;
            if (string.IsNullOrEmpty(programa.NombrePrograma)) return false;
            if (string.IsNullOrEmpty(programa.NivelFormacion)) return false;

            if (string.IsNullOrEmpty(programa.Estado))
            {
                programa.Estado = "Activo";
            }

            return programaD.MtInsertarPrograma(programa);
        }

        public DataTable MtObtenerProgramas()
        {
            return programaD.MtObtenerProgramas();
        }

        public bool MtModificarPrograma(Programa programa)
        {
            if (programa.Id <= 0) return false;
            if (string.IsNullOrEmpty(programa.CodigoPrograma)) return false;
            if (string.IsNullOrEmpty(programa.NombrePrograma)) return false;

            return programaD.MtModificarPrograma(programa);
        }

        public bool MtEliminarPrograma(int id)
        {
            if (id <= 0) return false;

            return programaD.MtEliminarPrograma(id);
        }
    }
}