using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Http;
using Tienda.Modelos;
using Tienda.Logica;
using Tienda.Modelos.Request.otros;
using Tienda.Modelos.Response.Otros;

namespace APITienda.Controllers
{
    public class ClienteController : ApiController
    {
        //Post api/values
        [System.Web.Http.HttpPost]
        [System.Web.Http.Route("APITienda/Cliente/IngresarCliente")]
        public ResIngresarCliente Post(ReqIngresarCliente req)
        {
            return new LogCliente().IngresarCliente(req);
        }

        [System.Web.Http.HttpPost]
        [System.Web.Http.Route("APITienda/Cliente/Login")]
        public ResLogin login(ReqLogin req)
        {
            return new LogCliente().ObtenerCliente(req);
        }


    }
}