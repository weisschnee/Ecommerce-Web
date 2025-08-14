using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Homer_MVC.Entidades.Response
{
    public class ResIngresarSesion : ResBase
    {
        public Usuario usuario { get; set; }
    }
}