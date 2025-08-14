using Homer_MVC.Entidades.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Homer_MVC.Models
{
    public class UserSesionModel
    {

        public int idCliente { get; set; }
        public string nombre { get; set; }
        public string apellidos { get; set; }
        public string correoElectronico { get; set; }
        public string password { get; set; }
        public string sesion { get; set; }
        public bool esValido { get; set; }

        public bool validarSesion()
        {
            if (idCliente > 0) return true; else return false;
        }

    }
}