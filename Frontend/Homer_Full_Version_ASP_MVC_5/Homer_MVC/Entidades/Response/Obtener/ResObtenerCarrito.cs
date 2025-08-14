using Homer_MVC.Entidades.Entities.Obtener;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Homer_MVC.Entidades
{
    public class ResObtenerCarrito : ResBase
    {
        public List<ObtenerCarrito.Carrito> MilistaObtenerCarrito = new List<ObtenerCarrito.Carrito>();
    }
}