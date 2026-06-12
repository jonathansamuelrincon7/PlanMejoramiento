using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

using System;

namespace PlanMejoramiento2.Modelo
{
    public class Ficha
    {
        public int Id { get; set; }
        public string NumeroFicha { get; set; }
        public string Jornada { get; set; }
        public DateTime FechaIngreso { get; set; }
        public DateTime FechaFinal { get; set; }
        public string Descripcion { get; set; }
        public string Estado { get; set; }
        public int IdPrograma { get; set; }
        public int IdCentroFormacion { get; set; }
    }
}