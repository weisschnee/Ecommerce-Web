using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Http;
using Tienda.Modelos;
using Tienda.Logica;
using Tienda.Modelos.Response.Otros;
using Tienda.Modelos.Request.otros;

namespace APITienda.Controllers
{
    public class ProductoController : ApiController
    {
        //Post api/values
        [System.Web.Http.HttpPost]
        [System.Web.Http.Route("APITienda/Producto/IngresarProducto")]
        public ResIngresarProducto Post(ReqIngresarProducto req)
        {
            return new LogProducto().ingresarProducto(req);
        }

        //Post api/values
        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("APITienda/Producto/ObtenerProducto")]
        public ResObtenerProducto obtenerProductos()
        {
            return new LogProducto().obtenerProductos();
        }

        [System.Web.Http.HttpPost]
        [System.Web.Http.Route("APITienda/Producto/SeleccionarProducto")]
        public ResObjetoUnico SeleccionarProducto(ReqObjetoUnico req)
        {
            return new LogProducto().selecionarProducto(req);
        }

    }
}