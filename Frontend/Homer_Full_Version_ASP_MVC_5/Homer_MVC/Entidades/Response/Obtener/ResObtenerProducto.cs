using Homer_MVC.Entidades.Entities.Obtener;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Homer_MVC.Entidades.Response.Obtener
{
    public class ResObtenerProducto : ResBase
    {
        public List<ObtenerProducto> MiListaObtenerProducto = new List<ObtenerProducto>();
    }
}