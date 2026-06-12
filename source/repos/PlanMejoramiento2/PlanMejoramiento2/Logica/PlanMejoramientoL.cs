using System;
using System.Data;
using PlanMejoramiento2.Modelo;
using PlanMejoramiento2.Datos;

namespace PlanMejoramiento2.Logica
{
    public class PlanMejoramientoL
    {
        private PlanMejoramientoD planD = new PlanMejoramientoD();

        public bool MtRegistrarPlan(PlanesMejoramiento plan)
        {
            if (string.IsNullOrEmpty(plan.TipoPlan)) return false;
            if (plan.IdAprendiz <= 0) return false;
            if (plan.IdInstructor <= 0) return false;

            if (string.IsNullOrEmpty(plan.EstadoPlan))
            {
                plan.EstadoPlan = "En Proceso";
            }

            return planD.MtInsertarPlan(plan);
        }

        public DataTable MtObtenerPlanes()
        {
            return planD.MtObtenerPlanes();
        }

        public bool MtModificarEstadoPlan(int idPlan, string nuevoEstado)
        {
            if (idPlan <= 0 || string.IsNullOrEmpty(nuevoEstado)) return false;
            return planD.MtModificarEstadoPlan(idPlan, nuevoEstado);
        }

        public bool MtInsertarActividad(ActividadesPlan actividad)
        {
            if (string.IsNullOrEmpty(actividad.DescripcionActividad)) return false;
            if (actividad.IdPlan <= 0) return false;

            if (string.IsNullOrEmpty(actividad.EstadoActividad))
            {
                actividad.EstadoActividad = "Pendiente";
            }

            return planD.MtInsertarActividad(actividad);
        }

        public DataTable MtObtenerActividadesPorPlan(int idPlan)
        {
            if (idPlan <= 0) return null;
            return planD.MtObtenerActividadesPorPlan(idPlan);
        }
    }
}