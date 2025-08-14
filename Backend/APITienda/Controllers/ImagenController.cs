using System;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using Tienda.Modelos;
using Tienda.Logica;

namespace APITienda.Controllers
{
    public class ImagenController : ApiController
    {
        [System.Web.Http.HttpPost]
        [System.Web.Http.Route("APITienda/Imagen/ObtenerImagenProducto")]
        public ResObtener_Imagen_Producto ObtenerImagenProducto(ReqObtener_Imgen_Producto req)
        {
            return new LogImagen().ObtenerImagenProducto(req);
        }
    }
}


////Post api/values
//[System.Web.Http.HttpPost]
//[System.Web.Http.Route("APITienda/Imagen/IngresarImagen")]
//public ResIngresarImagen Post(ReqIngresarImagen req)
//{
//    return new LogImagen().ingresarImagen(req);
//}