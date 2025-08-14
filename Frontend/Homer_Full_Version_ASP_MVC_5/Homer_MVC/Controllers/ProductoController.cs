using Homer_MVC.Controllers.otro;
using Homer_MVC.Entidades;
using Homer_MVC.Entidades.Entities;
using Homer_MVC.Entidades.Entities.Obtener;
using Homer_MVC.Entidades.Request;
using Homer_MVC.Entidades.Response;
using Homer_MVC.Entidades.Response.Obtener;
using Homer_MVC.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Mvc;


namespace Homer_MVC.Controllers
{
    public class ProductoController : Controller
    {
     
        [HttpGet]
        public async Task<ActionResult>  ProductoDeta(int idProducto)
        {
            UniversalController controlador = new UniversalController();

            var SeleccionarModel = await controlador.SelecionarProducto(idProducto);
            var imagenesModel = await controlador.ObtenerImagenes(idProducto);
            var sesionModel = controlador.ObtenerSesion();
            var productosModel = controlador.ObtenerProductos();
            

            return View(new Tuple<
        Homer_MVC.Models.ObjetoUnicoModel,
        List<Homer_MVC.Models.ImagenesProductoModel.Obtener>,
        Homer_MVC.Models.UserSesionModel,
        Homer_MVC.Models.ProductoModel.Obtener
         >(
         SeleccionarModel,
         imagenesModel,
         sesionModel,
         productosModel
        ));

        }
       
       
    }
}
