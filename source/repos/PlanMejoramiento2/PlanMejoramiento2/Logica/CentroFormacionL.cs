using PlanMejoramiento2.Datos;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

namespace PlanMejoramiento2.Logica
{
    public class CentroFormacionL
    {
        private CentroFormacionD centroD = new CentroFormacionD();

        public DataTable MtObtenerCentrosFormacion()
        {
            return centroD.MtObtenerCentrosFormacion();
        }
    }
}