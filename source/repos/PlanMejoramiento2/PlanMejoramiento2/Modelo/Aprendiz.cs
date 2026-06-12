using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PlanMejoramiento2.Modelo
{
    public class Aprendiz : Usuario
    {
        public int IdAprendiz { get; set; } 
        public string Estado { get; set; }
        public string ImagenUrl { get; set; }
        public int IdFicha { get; set; }
        public int IdCentroFormacion { get; set; }
    }
}