using PlanMejoramiento2.Datos;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

namespace PlanMejoramiento2.Logica
{
    public class RolL
    {
        private RolD rolD = new RolD();

        public DataTable MtObtenerRoles()
        {
            return rolD.MtObtenerRoles();
        }
    }
}