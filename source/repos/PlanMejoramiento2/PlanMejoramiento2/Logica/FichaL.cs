using System;
using System.Collections.Generic;
using System.Data; 
using System.Linq;
using System.Web;
using PlanMejoramiento2.Datos;
using PlanMejoramiento2.Modelo;

namespace PlanMejoramiento2.Logica
{
    public class FichaL
    {
        private FichaD fichaD = new FichaD();

        public bool MtRegistrarFicha(Ficha ficha)
        {
            if (string.IsNullOrEmpty(ficha.NumeroFicha)) return false;
            if (string.IsNullOrEmpty(ficha.Jornada)) return false;
            if (ficha.IdPrograma <= 0) return false;
            if (ficha.IdCentroFormacion <= 0) return false; 

            if (ficha.FechaFinal <= ficha.FechaIngreso) return false;

            if (string.IsNullOrEmpty(ficha.Estado))
            {
                ficha.Estado = "Activo";
            }

            return fichaD.MtInsertarFicha(ficha);
        }

        public DataTable MtObtenerFichas()
        {
            return fichaD.MtObtenerFichas();
        }

        public bool MtModificarFicha(Ficha ficha)
        {
            if (ficha.Id <= 0) return false;
            if (string.IsNullOrEmpty(ficha.NumeroFicha)) return false;
            if (string.IsNullOrEmpty(ficha.Jornada)) return false;
            if (ficha.IdPrograma <= 0 || ficha.IdCentroFormacion <= 0) return false;
            if (ficha.FechaFinal <= ficha.FechaIngreso) return false;

            return fichaD.MtModificarFicha(ficha);
        }

        public bool MtEliminarFicha(int id)
        {
            if (id <= 0) return false;

            return fichaD.MtEliminarFicha(id);
        }
    }
}