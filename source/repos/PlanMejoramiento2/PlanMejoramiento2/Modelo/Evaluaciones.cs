using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;



namespace PlanMejoramiento2.Modelo
{
    public class Evaluaciones
    {
        public int Id { get; set; }
        public string EvaluacionProducto { get; set; }
        public string EvaluacionConocimiento { get; set; }
        public string EvaluacionDesempeño { get; set; }
        public DateTime FechaEvaluacion { get; set; }
        public int IdPlan { get; set; }
    }
}