using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tienda.AccesoDatos;
using Tienda.Modelos;
using Tienda.Modelos.Entidades.Obtener;
using Tienda.Modelos.Request.otros;
using Tienda.Modelos.Response.Otros;

namespace Tienda.Logica
{
    public class LogProducto
    {
        public ResIngresarProducto ingresarProducto(ReqIngresarProducto req)
        {
            ResIngresarProducto res = new ResIngresarProducto();

            try
            {
                if (req == null)
                {
                    res.resultado = false;
                    res.error = "Bad request";
                }
                else if (string.IsNullOrEmpty(req.producto.Nombre))
                {
                    res.resultado = false;
                    res.error = "Nombre del producto es requerido";
                }
                else if (string.IsNullOrEmpty(req.producto.Descripcion))
                {
                    res.resultado = false;
                    res.error = "Descripción del producto es requerida";
                }
                else if (req.producto.Stock < 0)
                {
                    res.resultado = false;
                    res.error = "Stock no puede ser negativo";
                }
                else if (req.producto.Precio <= 0)
                {
                    res.resultado = false;
                    res.error = "Precio debe ser mayor que cero";
                }
                else if (string.IsNullOrEmpty(req.producto.NombreProveedor))
                {
                    res.resultado = false;
                    res.error = "Nombre del proveedor es requerido";
                }
                else if (string.IsNullOrEmpty(req.producto.NombreCategoria))
                {
                    res.resultado = false;
                    res.error = "Nombre de la categoría es requerido";
                }
                else
                {
                    int? returnId = 0;
                    int? errorId = 0;
                    string errorDescripcion = "";

                    conexionLinqDataContext miLinq = new conexionLinqDataContext();
                    miLinq.SP_INGRESAR_PRODUCTO(req.producto.Nombre, req.producto.Descripcion, req.producto.Stock, req.producto.Precio, req.producto.NombreProveedor, req.producto.NombreCategoria, ref returnId, ref errorId, ref errorDescripcion);
                    if (returnId <= 0 || returnId == null)
                    {
                        res.resultado = false;
                        res.error = "Error en base de Datos";
                    }
                    else
                    {
                        res.resultado = true;
                    }
                }
            }
            catch (Exception ex)
            {
                res.resultado = false;
                res.error = "500 - Error Interno!!!";
            }
            return res;
        }

        public ResObtenerProducto obtenerProductos()
        {
            ResObtenerProducto res = new ResObtenerProducto();

            try
            {
                conexionLinqDataContext miLinq = new conexionLinqDataContext();

                // Ejecutar el procedimiento almacenado y obtener los resultados
                List<SP_OBTENER_PRODUCTOS1Result> resultSet = miLinq.SP_OBTENER_PRODUCTOS1().ToList();

                // Mapear los resultados a objetos ObtenerProductos
                foreach (SP_OBTENER_PRODUCTOS1Result productoLinq in resultSet)
                {
                    res.MiListaObtenerProducto.Add(fabricaDeProducto(productoLinq));
                }

                // Si todo va bien, se establece el resultado como verdadero
                res.resultado = true;
            }
            catch (Exception ex)
            {
                // Si ocurre un error, se establece el resultado como falso
                res.resultado = false;
                res.error = "500 - Error Interno!!!";
            }

            return res;
        }

        public ResObjetoUnico selecionarProducto(ReqObjetoUnico req) {

            ResObjetoUnico res = new ResObjetoUnico();

            try
            {
                if (req == null)
                {
                    res.resultado = false;
                    res.error = "Bad request";
                }
                else if (req.objetoUnico.IdProducto == 0) { 
                res.resultado = false;
                res.error = "Id faltante";
                }
                else
                {

                    int? idProducto = 0;
                    string nombre = "";
                    string descripcion = "";
                    int? stock = 0;
                    decimal? precio = 0;
                    string proveedorNombre = "";
                    string categoriaNombre = "";
                    int? descuento = 0;

                   
                    int? errorId = 0;
                    string errorDescripcion = "";

                    conexionLinqDataContext miLinq = new conexionLinqDataContext();
                    miLinq.SP_SELECCIONAR_PRODUCTOS(req.objetoUnico.IdProducto, ref idProducto, ref nombre, ref descripcion, 
                        ref stock, ref precio, ref proveedorNombre, ref categoriaNombre, ref descuento,ref errorId, ref errorDescripcion);
                    if (idProducto <= 0 || idProducto == null)
                    {
                        res.resultado = false;
                        res.error = "Error en base de Datos";
                    }
                    else
                    {
                        res.resultado = true;
                        res.IdProducto = idProducto;
                        res.Nombre = nombre;
                        res.Descripcion = descripcion;
                        res.Stock = stock;
                        res.Precio = precio;
                        res.ProveedorNombre = proveedorNombre;
                        res.CategoriaNombre = categoriaNombre;
                        res.Descuento = descuento;

                    }
                }
            }
            catch (Exception ex)
            {
                res.resultado = false;
                res.error = "500 - Error Interno!!!";
            }
            return res;



        }

        private ObtenerProductos fabricaDeProducto(SP_OBTENER_PRODUCTOS1Result productoLinq)
        {
            ObtenerProductos productoFabricado = new ObtenerProductos();
            productoFabricado.IdProducto = productoLinq.idProducto;
            productoFabricado.Nombre = productoLinq.NOMBRE;
            productoFabricado.Descripcion = productoLinq.DESCRIPCION;
            productoFabricado.Stock = productoLinq.STOCK;
            productoFabricado.Precio = productoLinq.PRECIO;
            productoFabricado.ProveedorNombre = productoLinq.NOMBRE_PROVEEDOR;
            productoFabricado.CategoriaNombre = productoLinq.NOMBRE_CATEGORIA;
            productoFabricado.Descuento = productoLinq.DESCUENTO;
            
            return productoFabricado;
        }

    }
}
