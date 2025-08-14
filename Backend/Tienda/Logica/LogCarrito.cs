using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tienda.AccesoDatos;
using Tienda.Modelos;
using Tienda.Modelos.Entidades.Obtener;

namespace Tienda.Logica
{
    public class LogCarrito
    {
        public ResIngresarCarrito ingresarCarrito(ReqIngresarCarrito req)
        {
            ResIngresarCarrito res = new ResIngresarCarrito();

            try
            {
                if (req == null)
                {
                    res.resultado = false;
                    res.error = "Bad requet";
                }
                else if (req.carrito.IdCliente == 0)
                {
                    res.resultado = false;
                    res.error = "Cliente incorrecto";
                }
                else if (req.carrito.IdProducto == 0)
                {
                    res.resultado = false;
                    res.error = "Producto incorrecto";
                }
                else if (req.carrito.Cantidad <= 0)
                {
                    res.resultado = false;
                    res.error = "Cantidad incorrecta";
                }
                else
                {
                    int? returnId = 0;
                    int? errorId = 0;
                    string errorDescripcion = "";


                    conexionLinqDataContext miLinq = new conexionLinqDataContext();
                    miLinq.SP_INGRESAR_CARRITO(req.carrito.IdCliente, req.carrito.IdProducto, req.carrito.Cantidad,null, ref returnId, ref errorId, ref errorDescripcion);
                    if (returnId <= 0 || returnId == null)
                    {
                        res.resultado = false;
                        res.error = errorDescripcion;
                    }
                    else
                    {
                        //Todo Bien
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

        // Método para obtener carritos (nuevo)
        public ResObtenerCarrito obtenerCarritos(ReqObtenerCarrito req)
        {
            ResObtenerCarrito res = new ResObtenerCarrito();

            try
            {
                conexionLinqDataContext miLinq = new conexionLinqDataContext();

                // Ejecutar el procedimiento almacenado y obtener los resultados
                List<SP_OBTENER_CARRITOSResult> resultSet = miLinq.SP_OBTENER_CARRITOS(req.obtenerCarritoObtener.IdCliente).ToList();

                // Mapear los resultados a objetos ObtenerCarrito
                foreach (SP_OBTENER_CARRITOSResult carritoLinq in resultSet)
                {
                    res.MilistaObtenerCarrito.Add(fabricaDeCarrito(carritoLinq));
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

        private ObtenerCarrito.Carrito fabricaDeCarrito(SP_OBTENER_CARRITOSResult carritoLinq)
        {
            ObtenerCarrito.Carrito carritoFabricado = new ObtenerCarrito.Carrito();
            carritoFabricado.IdCarrito = carritoLinq.idCarrito;
            carritoFabricado.IdCliente = carritoLinq.idProducto;
            carritoFabricado.IdProducto = carritoLinq.idProducto;
            carritoFabricado.Nombre = carritoLinq.NOMBRE;
            carritoFabricado.Cantidad = carritoLinq.CANTIDAD;
            return carritoFabricado;
        }



    }
}
