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
    public class CategoriaController : ApiController
    {
        //Post api/values
        [System.Web.Http.HttpPost]
        [System.Web.Http.Route("APITienda/Categoria/IngresarCategoria")]
        public ResIngresarCategoria Post(ReqIngresarCategoria req)
        {
            return new LogCategoria().IngresarCategoria(req);
        }


        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("APITienda/Categoria/ObtenerCategoria")]
        public ResObtenerCategoria obtenerCategoria()
        {
            return new LogCategoria().ObtenerCategoria();
        }
    }
}