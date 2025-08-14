using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Http;
using Tienda.Modelos;
using Tienda.Logica;
using Tienda.Modelo;

namespace APITienda.Controllers
{
    public class ProveedoresController : ApiController
    {
        //Post api/values
        [System.Web.Http.HttpPost]
        [System.Web.Http.Route("APITienda/Proveedores/IngresarProveedores")]
        public ResIngresarProveedor Post(ReqIngresarProveedor req)
        {
            return new LogProveedor().ingresarProveedor(req);
        }

        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("APITienda/Proveedores/ObtenerProveedores")]
        public ResObtenerProveedores ObtenerProveedores()
        {
            return new LogProveedor().ObtenerProveedores();
        }
    }
}