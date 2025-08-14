using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Homer_MVC.Entidades
{
    public class Sesion
    {
        public int idCliente { get; set; }
        public Usuario usuario { get; set; }
        public string sesion { get; set; }
        public bool esValido { get; set; }
    }
}