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
    public class DescuentoController : ApiController
    {
        //Post api/values
        [System.Web.Http.HttpPost]
        [System.Web.Http.Route("APITienda/Descuento/IngresarDescuento")]
        public ResIngresarDescuento Post(ReqIngresarDescuento req)
        {
            return new LogDescuento().ingresarDescuento(req);
        }

        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("APITienda/Descuento/ObtenerDescuento")]
        public ResObtenerDescuento obtenerDescuento()
        {
            return new LogDescuento().obtenerDescuentos();
        }

    }
}