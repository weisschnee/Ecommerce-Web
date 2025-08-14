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
    public class PedidoController : ApiController
    {
        //Post api/values
        [System.Web.Http.HttpPost]
        [System.Web.Http.Route("APITienda/Pedido/IngresarPedido")]
        public ResIngresarPedido Post(ReqIngresarPedido req)
        {
            return new LogPedido().ingresarPedido(req);
        }

        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("APITienda/Pedido/ObtenerPedido")]
        public ResObtenerPedido obtenerPedido()
        {
            return new LogPedido().ObtenerPedidos();

        }

        //Post api/values
        [System.Web.Http.HttpPost]
        [System.Web.Http.Route("APITienda/Pedido/DetallePedido")]
        public ResObtener_Detalles_Pedido Post(ReqObtener_Detalles_Pedido req)
        {
            return new LogPedido().ObtenerDetallesPedido(req);
        }
    }
}