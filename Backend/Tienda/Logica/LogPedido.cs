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
    public class LogPedido
    {
        public ResIngresarPedido ingresarPedido(ReqIngresarPedido req)
        {
            ResIngresarPedido res = new ResIngresarPedido();

            try
            {
                if (req == null)
                {
                    res.resultado = false;
                    res.error = "Bad request";
                }
                else if (req.pedido.IdCliente <= 0)
                {
                    res.resultado = false;
                    res.error = "ID del cliente incorrecto";
                }
                else if (req.pedido.IdDomicilio <= 0)
                {
                    res.resultado = false;
                    res.error = "ID del domicilio incorrecto";
                }
                else if (string.IsNullOrEmpty(req.pedido.CodigoPedido))
                {
                    res.resultado = false;
                    res.error = "Codigo del pedido es requerido";
                }
                else if (req.pedido.Total <= 0)
                {
                    res.resultado = false;
                    res.error = "Total del pedido debe ser mayor que cero";
                }
                else
                {
                    int? returnId = 0;
                    int? errorId = 0;
                    string errorDescripcion = "";

                    conexionLinqDataContext miLinq = new conexionLinqDataContext();
                    miLinq.SP_INGRESAR_PEDIDO(req.pedido.IdCliente, req.pedido.IdDomicilio, req.pedido.CodigoPedido, req.pedido.Total, ref returnId, ref errorId, ref errorDescripcion);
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

        public ResObtenerPedido ObtenerPedidos()
        {
            ResObtenerPedido res = new ResObtenerPedido();

            try
            {
                conexionLinqDataContext miLinq = new conexionLinqDataContext();

                // Ejecutar el procedimiento almacenado y obtener los resultados
                List<SP_OBTENER_PEDIDOSResult> resultSet = miLinq.SP_OBTENER_PEDIDOS().ToList();

                // Mapear los resultados a objetos ObtenerPedidos
                foreach (SP_OBTENER_PEDIDOSResult pedidoLinq in resultSet)
                {
                    res.MiListaObtenerPedido.Add(FabricaDePedido(pedidoLinq));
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

        // Método para mapear los resultados del procedimiento almacenado a objetos ObtenerPedidos
        private ObtenerPedidos FabricaDePedido(SP_OBTENER_PEDIDOSResult pedidoLinq)
        {
            ObtenerPedidos pedidoFabricado = new ObtenerPedidos();
            pedidoFabricado.CodigoPedido = pedidoLinq.CODIGO_PEDIDO;
            pedidoFabricado.Total = pedidoLinq.TOTAL;
            pedidoFabricado.NombreCliente = pedidoLinq.NOMBRE;
            pedidoFabricado.ApellidosCliente = pedidoLinq.APELLIDOS;
            pedidoFabricado.CorreoElectronicoCliente = pedidoLinq.CORREO_ELECTRONICO;
            pedidoFabricado.Provincia = pedidoLinq.PROVINCIA;
            pedidoFabricado.Canton = pedidoLinq.CANTON;
            pedidoFabricado.Direccion = pedidoLinq.DIRECCION;

            return pedidoFabricado;
        }

        // Método para obtener detalles de un pedido
        public ResObtener_Detalles_Pedido ObtenerDetallesPedido(ReqObtener_Detalles_Pedido req)
        {
            ResObtener_Detalles_Pedido res = new ResObtener_Detalles_Pedido();

            try
            {
                if (req == null || req.IdPedido <= 0)
                {
                    res.resultado = false;
                    res.error = "Bad request - ID del pedido es incorrecto";
                }
                else
                {
                    conexionLinqDataContext miLinq = new conexionLinqDataContext();

                    // Ejecutar el procedimiento almacenado y obtener los resultados
                    List<SP_OBTENER_DETALLES_PEDIDOResult> resultSet = miLinq.SP_OBTENER_DETALLES_PEDIDO(req.IdPedido).ToList();

                    // Mapear los resultados a objetos Obtener_Detalles_Pedido
                    foreach (SP_OBTENER_DETALLES_PEDIDOResult detalleLinq in resultSet)
                    {
                        res.MiListaObtenerDetallePedido.Add(FabricaDeDetallePedido(detalleLinq));
                    }

                    // Si todo va bien, se establece el resultado como verdadero
                    res.resultado = true;
                }
            }
            catch (Exception ex)
            {
                // Si ocurre un error, se establece el resultado como falso
                res.resultado = false;
                res.error = "500 - Error Interno!!!";
            }

            return res;
        }

        // Método para mapear los resultados del procedimiento almacenado a objetos Obtener_Detalles_Pedido
        private Obtener_Detalles_Pedido FabricaDeDetallePedido(SP_OBTENER_DETALLES_PEDIDOResult detalleLinq)
        {
            Obtener_Detalles_Pedido detalleFabricado = new Obtener_Detalles_Pedido();
            detalleFabricado.Cantidad = detalleLinq.CANTIDAD;
            detalleFabricado.Variante = detalleLinq.VARIANTE;
            detalleFabricado.Precio = detalleLinq.PRECIO;
            detalleFabricado.Nombre = detalleLinq.NOMBRE;
            detalleFabricado.Descripcion = detalleLinq.DESCRIPCION;

            return detalleFabricado;
        }

    }
}
