using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Homer_MVC.Entidades.Response
{
    public class ResLogin:ResBase
    {
        public string nombre { get; set; }
        public string apellido { get; set; }
        public int tipoUsuario { get; set; }
        public int IdCliente { get; set; }

    }
}