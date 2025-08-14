using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Http;
using Tienda.Modelos;
using Tienda.Logica;
using Tienda.Modelos.Request;

namespace APITienda.Controllers
{
    public class VarianteController : ApiController
    {
        //Post api/values
        [System.Web.Http.HttpPost]
        [System.Web.Http.Route("APITienda/Variante/IngresarVariante")]
        public ResIngresarVariante Post(ReqIngresarVariante req)
        {
            return new LogVariante().ingresarVariante(req);
        }

        [System.Web.Http.HttpPost]
        [System.Web.Http.Route("APITienda/Variante/ObtenerVarianteProducto")]
        public ResObtener_Variable_Producto Post(ReqObtener_Variable_Producto req)
        {
            return new LogVariante().ObtenerVarianteProducto(req);
        }
    }
}