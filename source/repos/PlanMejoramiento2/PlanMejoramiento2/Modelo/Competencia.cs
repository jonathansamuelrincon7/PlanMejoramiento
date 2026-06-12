using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PlanMejoramiento2.Modelo
{
    public class Competencia
    {
        public int Id { get; set; }
        public string CodigoCompetencia { get; set; }
        public int IdPrograma { get; set; }
    }
}