using Homer_MVC.Entidades.Entities.Obtener;
using Homer_MVC.Entidades.Entities;
using Homer_MVC.Entidades;
using Homer_MVC.Entidades.Response.Obtener;
using Homer_MVC.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Web;
using System.Web.Mvc;
using Homer_MVC.Entidades.Request;
using Homer_MVC.Entidades.Response;
using System.Threading.Tasks;
using System.Reflection;
using System.Text;

namespace Homer_MVC.Controllers.otro
{
    public class UniversalController : Controller
    {

        public readonly string baseURL = "https://localhost:44379/";

        public ProductoModel.Obtener ObtenerProductos()
        {
            var productosModel = new ProductoModel.Obtener
            {
                listaObtenerModelo = new List<ProductoModel.Obtener>()
            };

            try
            {
                using (HttpClient httpClient = new HttpClient())
                {
                    var response = httpClient.GetAsync(baseURL + "APITienda/Producto/ObtenerProducto").Result;

                    if (response.IsSuccessStatusCode)
                    {
                        var responseContent = response.Content.ReadAsStringAsync().Result;
                        var resProductos = JsonConvert.DeserializeObject<ResObtenerProducto>(responseContent);

                        foreach (var item in resProductos.MiListaObtenerProducto)
                        {
                            var producto = FabricaDeProducto(item);
                            productosModel.listaObtenerModelo.Add(producto);
                        }
                    }
                    else
                    {
                        ModelState.AddModelError("", "Productos no encontrados.");
                    }
                }
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Ocurrió un error: " + ex.Message);
            }

            return productosModel;
        }

        public async Task<List<ImagenesProductoModel.Obtener>> ObtenerImagenes(int idProducto)
        {
            var imagenesModel = new List<ImagenesProductoModel.Obtener>();

            try
            {
                using (HttpClient httpClient = new HttpClient())
                {
                    // Enviar la solicitud asincrónicamente
                    var response = await httpClient.PostAsJsonAsync($"{baseURL}APITienda/Imagen/ObtenerImagenProducto", new ReqObtenerImagenProducto { IdProducto = idProducto });

                    if (response.IsSuccessStatusCode)
                    {
                        // Leer la respuesta de manera asincrónica
                        var responseContent = await response.Content.ReadAsStringAsync();
                        var resImagenes = JsonConvert.DeserializeObject<ResObtenerImagenProducto>(responseContent);

                        if (resImagenes != null && resImagenes.MiListaObtenerImagen != null)
                        {
                            // Convertir las imágenes de byte[] a string Base64
                            imagenesModel = resImagenes.MiListaObtenerImagen.Select(imagen => new ImagenesProductoModel.Obtener
                            {
                                IdImagen = imagen.IdImagen,
                                IdProducto = idProducto,
                                ImagenNombre = imagen.ImagenNombre,
                                ImagenUrl = $"data:image/jpeg;base64,{Convert.ToBase64String(imagen.ImagenUrl)}" // Asegúrate del tipo de imagen
                            }).ToList();
                        }
                        else
                        {
                            // Manejo de caso donde no hay imágenes en la respuesta
                            // Dependiendo de cómo manejes los errores en tu vista, puedes ajustar esto
                            ModelState.AddModelError("", "No se encontraron imágenes en la respuesta.");
                        }
                    }
                    else
                    {
                        // Manejo de error cuando la respuesta no es exitosa
                        ModelState.AddModelError("", "Error al obtener imágenes.");
                    }
                }
            }
            catch (Exception ex)
            {
                // Manejo de excepciones
                ModelState.AddModelError("", "Ocurrió un error: " + ex.Message);
            }

            return imagenesModel;
        }

        public UserSesionModel ObtenerSesion()
        {

            UserSesionModel model = new UserSesionModel();

            if (UserSesion.idCliente == 0)
            {
                model.idCliente = 0;

                return model;
            }
            else
            {

                model.idCliente = UserSesion.idCliente;
                model.nombre = UserSesion.nombre;
                model.apellidos = UserSesion.apellidos;
                model.correoElectronico = UserSesion.correoElectronico;

                return model;
            }
        }

       
        public ActionResult CerrarSesion(int idCliente)
        {

           

                UserSesion.idCliente = 0;
                UserSesion.nombre = "";
                UserSesion.apellidos = "";
                UserSesion.correoElectronico = "";

                return RedirectToAction("Home", "Index");
            

        }

        [HttpPost]
        public async Task<ObjetoUnicoModel> SelecionarProducto(int idProducto)
        {
            ObjetoUnicoModel model = new ObjetoUnicoModel();

            ReqObjetoUnico req = new ReqObjetoUnico();
            req.objetoUnico = new ObjetoUnico();
            req.objetoUnico.IdProducto = idProducto;

            var jsonContent = new StringContent(JsonConvert.SerializeObject(req), System.Text.Encoding.UTF8, "application/json");
            HttpClient httpClient = new HttpClient();


            try
            {


                var response = await httpClient.PostAsync(baseURL + "APITienda/Producto/SeleccionarProducto", jsonContent);

                if (response.IsSuccessStatusCode)
                {
                    var responseContent = await response.Content.ReadAsStringAsync();

                    ResObjetoUnico res = new ResObjetoUnico();
                    res = JsonConvert.DeserializeObject<ResObjetoUnico>(responseContent);

                    if (res.resultado)
                    {

                        model.IdProducto = res.IdProducto;
                        model.Nombre = res.Nombre;
                        model.Descripcion = res.Descripcion;
                        model.Stock = res.Stock;
                        model.Precio = res.Precio;
                        model.ProveedorNombre = res.ProveedorNombre;
                        model.CategoriaNombre = res.CategoriaNombre;
                        model.Descuento = res.Descuento;


                        if (model.Descuento > 0) model.PrecioDescuento = (model.Precio) - (model.Precio * ((decimal)model.Descuento / 100m));



                        return model;
                    }

                }
                else { return model; }

            }
            catch (Exception ex)
            {
                return model;
            }
            return model;
        }

        public ProductoModel.Obtener FabricaDeProducto(ObtenerProducto productoEntidad)
        {
            return new ProductoModel.Obtener
            {
                IdProducto = productoEntidad.IdProducto,
                Nombre = productoEntidad.Nombre,
                Descripcion = productoEntidad.Descripcion,
                Stock = productoEntidad.Stock,
                Precio = productoEntidad.Precio,
                ProveedorNombre = productoEntidad.ProveedorNombre,
                CategoriaNombre = productoEntidad.CategoriaNombre,
                Descuento = productoEntidad.Descuento,
                PrecioDescuento = (productoEntidad.Precio) - (productoEntidad.Precio * ((decimal)productoEntidad.Descuento / 100m)),
            };
        }
        public async Task<List<CarritoModel.Obtener>> ObtenerCarrito(int idCliente)
        {
            var carritoModel = new List<CarritoModel.Obtener>();
           

            ReqObtenerCarrito req = new ReqObtenerCarrito
            {
                obtenerCarritoObtener = new ObtenerCarrito.Obtener()
            };

            req.obtenerCarritoObtener.IdCliente = idCliente;


            var jsonContent = new StringContent(JsonConvert.SerializeObject(req), System.Text.Encoding.UTF8, "application/json");
            HttpClient httpClient = new HttpClient();

            try
            {

                
                    // Realizar la solicitud POST con el contenido JSON
                    var response = await httpClient.PostAsync(baseURL + "APITienda/Carrito/ObtenerCarrito", jsonContent);

                    if (response.IsSuccessStatusCode)
                    {
                        var responseContent = await response.Content.ReadAsStringAsync();

                        var resCarrito = JsonConvert.DeserializeObject<ResObtenerCarrito>(responseContent);

                        // Mapear la respuesta a la lista de CarritoModel.Obtener
                        carritoModel = resCarrito.MilistaObtenerCarrito.Select(carrito => new CarritoModel.Obtener
                        {
                            IdCarrito = carrito.IdCarrito,
                            IdCliente = carrito.IdCliente,
                            IdProducto = carrito.IdProducto,
                            Nombre = carrito.Nombre,
                            Cantidad = carrito.Cantidad,
                        }).ToList();

                        return carritoModel;
                    }
                    else
                    {
                        // Manejar el caso en que la respuesta no fue exitosa
                        ModelState.AddModelError("", "Carrito no encontrado.");
                        return carritoModel;
                    }
                
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Ocurrió un error: " + ex.Message);
                return carritoModel;
            }
        }

        public async Task<ActionResult> AgregarAlCarrito(int IdCliente, int IdProducto, int Cantidad)
        {
            var carrito = new Carrito
            {
                IdCliente = IdCliente,
                IdProducto = IdProducto,
                Cantidad = Cantidad
            };

            var req = new ReqIngresarCarrito
            {
                carrito = carrito
            };

            var jsonContent = new StringContent(JsonConvert.SerializeObject(req), System.Text.Encoding.UTF8, "application/json");
            HttpClient httpClient = new HttpClient();

            try
            {
                var response = await httpClient.PostAsync(baseURL + "APITienda/Carrito/IngresarCarrito", jsonContent);

                if (response.IsSuccessStatusCode)
                {
                    var responseContent = await response.Content.ReadAsStringAsync();
                    var resCarrito = JsonConvert.DeserializeObject<ResIngresarCarrito>(responseContent);

                    return RedirectToAction("Home", "Index");
                }
                else
                {
                    ModelState.AddModelError("", "No se pudo ingresar el carrito.");
                }
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Ocurrió un error: " + ex.Message);
            }

            return RedirectToAction("ProductoDeta", new { idProducto = IdProducto });
        }

        public async Task<ActionResult> EliminarCarrito(int idCarrito, int IdCliente)
        {



            ReqEliminarCarrito req = new ReqEliminarCarrito();
            req.eliminarCarrito = new EliminarCarrito();
            req.eliminarCarrito.IdCarrito = idCarrito;

            var jsonContent = new StringContent(JsonConvert.SerializeObject(req), System.Text.Encoding.UTF8, "application/json");
            HttpClient httpClient = new HttpClient();

            try
            {

                var response = await httpClient.PostAsync(baseURL + "APITienda/Carrito/EliminarCarrito", jsonContent);

                if (response.IsSuccessStatusCode)
                {

                var responseContent = await response.Content.ReadAsStringAsync();
                    ResEliminarCarrito res = new ResEliminarCarrito();
                    res = JsonConvert.DeserializeObject<ResEliminarCarrito>(responseContent);

                    if (res.resultado)
                    {
                        return RedirectToAction("Carrito", "Index", new { idCliente = IdCliente });
                    }
                    else {
                        ModelState.AddModelError("", "No se pudo eliminar el carrito, es una señal.");
                    }




                    return RedirectToAction("Carrito", "Index", new { idCliente = IdCliente });
                }
                else
                {
                    ModelState.AddModelError("", "No se pudo ingresar el carrito.");
                }
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Ocurrió un error: " + ex.Message);
            }

            return RedirectToAction("Carrito", "Index", new { idCliente = IdCliente });
        }

        [HttpPost]
        public async Task<ActionResult> InsertarPedido(int IdCliente, decimal Total)
        {
            
                string konosuba = GenerarCodigo();

                ReqIngresarPedido req = new ReqIngresarPedido();
                req.pedido = new Pedido();
                req.pedido.IdCliente = IdCliente;
                req.pedido.CodigoPedido = konosuba;
                req.pedido.Total = Total;

                var jsonContent = new StringContent(JsonConvert.SerializeObject(req), System.Text.Encoding.UTF8, "application/json");

                HttpClient httpClient = new HttpClient();

                try
                {

                    var response = await httpClient.PostAsync(baseURL + "APITienda/Pedido/IngresarPedido", jsonContent);



                    if (response.IsSuccessStatusCode)
                    {

                        var responseContent = await response.Content.ReadAsStringAsync();
                        ResIngresarPedido res = new ResIngresarPedido();
                        res = JsonConvert.DeserializeObject<ResIngresarPedido>(responseContent);

                        if (res.resultado)
                        {
                            return RedirectToAction("Home", "Index");
                        }
                        else
                        {
                        string aura = res.error;
                            ModelState.AddModelError("", "No se pudo realizar el pedido");
                        }

                        ModelState.AddModelError("", "algo paso");
                    }
                    else
                    {
                        ModelState.AddModelError("", "No se pudo ingresar el carrito.");
                    }
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "Ocurrió un error: " + ex.Message);
                }


            return RedirectToAction("Carrito", "Index", new { idCliente = IdCliente });

        }



        public async Task<ActionResult> oklahoma(int IdCliente, decimal Total) {

            string konosuba = GenerarCodigo();

            ReqIngresarPedido req = new ReqIngresarPedido();
            req.pedido = new Pedido();
            req.pedido.IdCliente = IdCliente;
            req.pedido.CodigoPedido = konosuba;
            req.pedido.Total = Total;

            var jsonContent = new StringContent(JsonConvert.SerializeObject(req), System.Text.Encoding.UTF8, "application/json");

            HttpClient httpClient = new HttpClient();

            try
            {

                var response = await httpClient.PostAsync(baseURL + "APITienda/Pedido/IngresarPedido", jsonContent);



                if (response.IsSuccessStatusCode)
                {

                    var responseContent = await response.Content.ReadAsStringAsync();
                    ResIngresarPedido res = new ResIngresarPedido();
                    res = JsonConvert.DeserializeObject<ResIngresarPedido>(responseContent);

                    if (res.resultado)
                    {
                        return RedirectToAction("Pedido", "Index",new { CodigoPedido = konosuba});
                    }
                    else
                    {
                        string aura = res.error;
                        ModelState.AddModelError("", "No se pudo realizar el pedido");
                    }

                    ModelState.AddModelError("", "algo paso");
                }
                else
                {
                    ModelState.AddModelError("", "No se pudo ingresar el carrito.");
                }
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Ocurrió un error: " + ex.Message);
            }


            return RedirectToAction("Carrito", "Index", new { idCliente = IdCliente });




        }

            public string GenerarCodigo()
            {
                const string caracteres = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
                StringBuilder resultado = new StringBuilder();
                Random random = new Random();

                for (int i = 0; i < 6; i++)
                {
                    int indice = random.Next(caracteres.Length);
                    resultado.Append(caracteres[indice]);
                }

                return resultado.ToString();
            }
        

    }
}
