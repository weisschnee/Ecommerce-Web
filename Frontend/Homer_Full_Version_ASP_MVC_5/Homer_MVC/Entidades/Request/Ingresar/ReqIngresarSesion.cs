using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Homer_MVC.Entidades.Request
{
    public class ReqIngresarSesion
    {
        public string correoElectronico { get; set; }
        public string password { get; set; }
    }
}