using System;
using System.Data;
using PlanMejoramiento2.Datos;

namespace PlanMejoramiento2.Logica
{
    public class LoginL
    {
        private LoginD loginD = new LoginD();

        public DataTable MtIniciarSesion(string correo, string contrasena)
        {
            if (string.IsNullOrEmpty(correo) || string.IsNullOrEmpty(contrasena))
            {
                return null;
            }

            return loginD.MtIniciarSesion(correo, contrasena);
        }
    }
}