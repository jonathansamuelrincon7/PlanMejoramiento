using System;
using System.Data;
using PlanMejoramiento2.Modelo;
using PlanMejoramiento2.Datos;

namespace PlanMejoramiento2.Logica
{
    public class AprendizL
    {
        private AprendizD aprendizD = new AprendizD();

        public bool MtRegistrarAprendiz(Aprendiz aprendiz, Usuario usuario)
        {
            if (string.IsNullOrEmpty(usuario.NumeroDocumento)) return false;
            if (string.IsNullOrEmpty(usuario.Nombres)) return false;
            if (string.IsNullOrEmpty(usuario.Apellidos)) return false;
            if (string.IsNullOrEmpty(usuario.Contrasena)) return false;

         
            usuario.IdRol = 3;

            if (aprendiz.IdFicha <= 0) return false;

            return aprendizD.MtInsertarAprendiz(aprendiz, usuario);
        }

        public DataTable MtObtenerAprendices()
        {
            return aprendizD.MtObtenerAprendices();
        }

        public bool MtModificarAprendiz(Aprendiz aprendiz, Usuario usuario)
        {
            if (aprendiz.Id <= 0) return false;
            if (usuario.Id <= 0) return false;

            if (string.IsNullOrEmpty(usuario.Nombres)) return false;
            if (string.IsNullOrEmpty(usuario.Apellidos)) return false;
            if (aprendiz.IdFicha <= 0) return false;

            return aprendizD.MtModificarAprendiz(aprendiz, usuario);
        }

     
        public bool MtEliminarAprendiz(int idUsuario)
        {
            if (idUsuario <= 0) return false;

            return aprendizD.MtEliminarAprendiz(idUsuario);
        }
    }
}