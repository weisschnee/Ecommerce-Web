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
    public class LogDescuento
    {
        public ResIngresarDescuento ingresarDescuento(ReqIngresarDescuento req)
        {
            ResIngresarDescuento res = new ResIngresarDescuento();

            try
            {
                if (req == null)
                {
                    res.resultado = false;
                    res.error = "Bad request";
                }
                else if (req.descuentos.Descuento <= 0)
                {
                    res.resultado = false;
                    res.error = "Descuento debe ser mayor que cero";
                }
                else if (req.descuentos.FechaInicio == DateTime.MinValue || req.descuentos.FechaFin == DateTime.MinValue)
                {
                    res.resultado = false;
                    res.error = "Fechas incorrectas";
                }
                else if (req.descuentos.FechaInicio > req.descuentos.FechaFin)
                {
                    res.resultado = false;
                    res.error = "La fecha de inicio no puede ser mayor que la fecha de fin";
                }
                else
                {
                    int? returnId = 0;
                    int? errorId = 0;
                    string errorDescripcion = "";

                    conexionLinqDataContext miLinq = new conexionLinqDataContext();
                    miLinq.SP_INGRESAR_DESCUENTO(req.descuentos.Descuento, req.descuentos.FechaInicio, req.descuentos.FechaFin, ref returnId, ref errorId, ref errorDescripcion);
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

        // Método para obtener descuentos (nuevo)
        public ResObtenerDescuento obtenerDescuentos()
        {
            ResObtenerDescuento res = new ResObtenerDescuento();

            try
            {
                conexionLinqDataContext miLinq = new conexionLinqDataContext();

                // Ejecutar el procedimiento almacenado y obtener los resultados
                List<SP_OBTENER_DESCUENTOSResult> resultSet = miLinq.SP_OBTENER_DESCUENTOS().ToList();

                // Mapear los resultados a objetos ObtenerDescuento
                foreach (SP_OBTENER_DESCUENTOSResult descuentoLinq in resultSet)
                {
                    res.MiListaObtenerDescuento.Add(fabricaDeDescuento(descuentoLinq));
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

        private ObtenerDescuento fabricaDeDescuento(SP_OBTENER_DESCUENTOSResult descuentoLinq)
        {
            ObtenerDescuento descuentoFabricado = new ObtenerDescuento();
            descuentoFabricado.IdDescuento = descuentoLinq.idDescuento;
            descuentoFabricado.FechaInicio = descuentoLinq.FECHA_INICIO;
            descuentoFabricado.FechaFin = descuentoLinq.FECHA_FIN;

            return descuentoFabricado;
        }
    }
}
