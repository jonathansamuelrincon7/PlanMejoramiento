using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;


namespace PlanMejoramiento2.Modelo
{
    public class ActividadesPlan
    {
        public int Id { get; set; }
        public string DescripcionActividad { get; set; }
        public DateTime FechaEntrega { get; set; }
        public string EstadoActividad { get; set; }
        public int IdPlan { get; set; }
    }
}