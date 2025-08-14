using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Http;
using Tienda.Modelos;
using Tienda.Logica;

namespace APITienda.Controllers
{
    public class CarritoController : ApiController
    {
        //Post api/values
        [System.Web.Http.HttpPost]
        [System.Web.Http.Route("APITienda/Carrito/IngresarCarrito")]
        public ResIngresarCarrito Post(ReqIngresarCarrito req)
        {
            return new LogCarrito().ingresarCarrito(req);   
        }

        [System.Web.Http.HttpPost]
        [System.Web.Http.Route("APITienda/Carrito/ObtenerCarrito")]
        public ResObtenerCarrito ObtenerCarrito(ReqObtenerCarrito req)
        {
            return new LogCarrito().obtenerCarritos(req);
        }
    }
}