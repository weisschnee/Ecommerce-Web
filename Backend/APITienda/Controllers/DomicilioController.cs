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
    public class DomicilioController : ApiController
    {
        //Post api/values
        [System.Web.Http.HttpPost]
        [System.Web.Http.Route("APITienda/Domicilio/IngresarDomicilio")]
        public ResIngresarDomicilio Post(ReqIngresarDomicilio req)
        {
            return new LogDomicilio().ingresarDomicilio(req);
        }

        [System.Web.Http.HttpPost]
        [System.Web.Http.Route("APITienda/Domicilio/ObtenerDomicilio")]
        public ResObtener_Domicilio_Cliente Post(ReqObtener_Domicilio_Cliente req)
        {
            return new LogDomicilio().ObtenerDomicilioCliente(req);
        }
    }
}