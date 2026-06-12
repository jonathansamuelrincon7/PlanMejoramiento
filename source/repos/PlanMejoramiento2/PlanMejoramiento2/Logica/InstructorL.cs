using PlanMejoramiento2.Datos;
using PlanMejoramiento2.Modelo;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Web;

namespace PlanMejoramiento2.Logica
{
    public class InstructorL
    {
        private InstructorD instructorD = new InstructorD();

        public bool MtRegistrarInstructor(Instructor instructor, Usuario usuario)
        {
            if (string.IsNullOrEmpty(usuario.NumeroDocumento)) return false;
            if (string.IsNullOrEmpty(usuario.Nombres)) return false;
            if (string.IsNullOrEmpty(usuario.Apellidos)) return false;
            if (string.IsNullOrEmpty(usuario.Contrasena)) return false;

            usuario.IdRol = 2;

            if (string.IsNullOrEmpty(instructor.Especialidad)) return false;

            return instructorD.MtInsertarInstructor(instructor, usuario);
        }

        public DataTable MtObtenerInstructores()
        {
            return instructorD.MtObtenerInstructores();
        }

        public bool MtModificarInstructor(Instructor instructor, Usuario usuario)
        {
            if (instructor.Id <= 0) return false;
            if (usuario.Id <= 0) return false;

            if (string.IsNullOrEmpty(usuario.Nombres)) return false;
            if (string.IsNullOrEmpty(usuario.Apellidos)) return false;
            if (string.IsNullOrEmpty(instructor.Especialidad)) return false;

            return instructorD.MtModificarInstructor(instructor,usuario);


        }
        public bool MtEliminarInstructor(int IdUsuario)
        {
            if (IdUsuario <= 0) return false;

            return instructorD.MtEliminarInstructor(IdUsuario);
        }

        public bool MtAsignarInstructorAFicha(int IdInstructor, int IdFicha)
        {
            if (IdInstructor <= 0) return false;
            if (IdFicha <= 0) return false;

            return instructorD.MtAsignarInstructorAFicha(IdInstructor, IdFicha);
        }
    }
}