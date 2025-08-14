using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Web.Mvc;
using Homer_MVC.Entidades.Entities.Obtener;
using Homer_MVC.Entidades.Response.Obtener;
using Homer_MVC.Entidades;
using Homer_MVC.Models;
using Newtonsoft.Json;
using Homer_MVC.Entidades.Entities;
using Homer_MVC.Controllers.otro;
using System.Threading.Tasks;


public class IndexController : Controller
{
   

    [HttpGet]
    public async Task<ActionResult> Home()
    {
        UniversalController controlador = new UniversalController();
        
        
        

         var productosModel = controlador.ObtenerProductos();
         var sesionModel = controlador.ObtenerSesion();
         var imagenesModel = new List<ImagenesProductoModel.Obtener>();
        var carritoModel = await controlador.ObtenerCarrito(sesionModel.idCliente);

        foreach (var producto in productosModel.listaObtenerModelo)
        {
            var imagenes = await controlador.ObtenerImagenes(producto.IdProducto);
            imagenesModel.AddRange(imagenes);
        }

       
        return View(new Tuple<ProductoModel.Obtener, List<ImagenesProductoModel.Obtener>, Homer_MVC.Models.UserSesionModel, List<Homer_MVC.Models.CarritoModel.Obtener>> (productosModel, imagenesModel,sesionModel, carritoModel));
    }

    [HttpGet]
    public async Task<ActionResult> Carrito(int idCliente)
    {
        UniversalController controlador = new UniversalController();

        var sesionModel = controlador.ObtenerSesion();
        var CarritoModel = await controlador.ObtenerCarrito(idCliente);
        var ProductosModel = new List<ObjetoUnicoModel>();
        var imagenesModel = new List<ImagenesProductoModel.Obtener>();
        

        foreach (var carrito in CarritoModel)
        {
            var producto = await controlador.SelecionarProducto((int)carrito.IdProducto);
            ProductosModel.Add(producto);
        }

        foreach (var producto in ProductosModel)
        {
            var imagenes = await controlador.ObtenerImagenes(producto.IdProducto);
            imagenesModel.AddRange(imagenes);
        }



        return View(new Tuple<Homer_MVC.Models.UserSesionModel, List<Homer_MVC.Models.CarritoModel.Obtener>, List<Homer_MVC.Models.ObjetoUnicoModel>, List<ImagenesProductoModel.Obtener>>(sesionModel, CarritoModel, ProductosModel, imagenesModel));
        ;
    }

    [HttpGet]
    public  ActionResult Pedido(string CodigoPedido)
    {
      
        PedidoModel model = new PedidoModel();
        model.codigo = CodigoPedido;
        return View(model);
    }


    //[HttpGet]
    //public ActionResult Carrito()
    //{
    //    var model = new CarritoModel.Obtener(); // Asegúrate de que CarritoModel.Obtener esté definido
    //    return View(model);
    //}



}