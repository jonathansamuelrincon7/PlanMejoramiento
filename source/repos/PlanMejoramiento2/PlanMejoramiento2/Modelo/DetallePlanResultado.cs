using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PlanMejoramiento2.Modelo
{
    public class DetallePlanResultados
    {
        public int IdPlan { get; set; }
        public int IdResultado { get; set; }
        public string EstadoResultado { get; set; }
    }
}