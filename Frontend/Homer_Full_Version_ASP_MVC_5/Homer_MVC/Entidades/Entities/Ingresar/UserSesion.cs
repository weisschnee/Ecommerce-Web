using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Homer_MVC.Entidades.Entities
{
    public static class UserSesion
    {
        public static int idCliente { get; set; }
        public static string nombre { get; set; }
        public static string apellidos { get; set; }
        public static string correoElectronico { get; set; }
        public static string password { get; set; }

        public static string sesion { get; set; }
        public static bool esValido { get; set; }

        public static bool validarSesion()
        {
            if (idCliente == 0)
            {
                return false;
            }
            else
            {
                return true;
            }
        }

        public static void cerrarSesion()
        {
            idCliente = 0;
            nombre = string.Empty;
            apellidos = string.Empty;
            correoElectronico = string.Empty;
            password = string.Empty;
        }
    }
}