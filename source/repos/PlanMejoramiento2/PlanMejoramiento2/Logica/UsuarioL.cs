using PlanMejoramiento2.Datos;
using PlanMejoramiento2.Modelo;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

namespace PlanMejoramiento2.Logica
{
    public class UsuarioL
    {
        private UsuarioD usuarioD = new UsuarioD();

        public DataTable MtObtenerUsuarios()
        {
            return usuarioD.MtObtenerUsuarios();
        }

        public bool MtModificarUsuario(Usuario usuario)
        {
            if (usuario.Id <= 0) return false;
            if (string.IsNullOrEmpty(usuario.NumeroDocumento)) return false;
            if (string.IsNullOrEmpty(usuario.Nombres)) return false;
            if (string.IsNullOrEmpty(usuario.Apellidos)) return false;

            return usuarioD.MtModificarUsuario(usuario);
        }

        public bool MtCambiarContrasena(int IdUsuario, string NuevaContrasena)
        {

            if (IdUsuario <= 0 || string.IsNullOrEmpty(NuevaContrasena)) return false;
            if (NuevaContrasena.Length < 4) return false; 

            return usuarioD.MtCambiarContrasena(IdUsuario, NuevaContrasena);
        }
        public DataTable MtIniciarSesion(string correo, string contrasena)
        {
            if (string.IsNullOrEmpty(correo) || string.IsNullOrEmpty(contrasena))
                return null;

            return usuarioD.MtIniciarSesion(correo, contrasena);
        }
    }
}