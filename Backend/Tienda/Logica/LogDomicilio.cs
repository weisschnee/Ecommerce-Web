using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tienda.AccesoDatos;
using Tienda.Modelos;
using Tienda.Modelos.Entidades;
using Tienda.Modelos.Request;

namespace Tienda.Logica
{
    public class LogDomicilio
    {
        public ResIngresarDomicilio ingresarDomicilio(ReqIngresarDomicilio req)
        {
            ResIngresarDomicilio res = new ResIngresarDomicilio();

            try
            {
                if (req == null)
                {
                    res.resultado = false;
                    res.error = "Bad request";
                }
                else if (req.domicilio.IdCliente <= 0)
                {
                    res.resultado = false;
                    res.error = "ID del cliente incorrecto";
                }
                else if (string.IsNullOrEmpty(req.domicilio.Provincia) || string.IsNullOrEmpty(req.domicilio.Canton) || string.IsNullOrEmpty(req.domicilio.Direccion))
                {
                    res.resultado = false;
                    res.error = "Todos los campos de la dirección son requeridos";
                }
                else
                {
                    int? returnId = 0;
                    int? errorId = 0;
                    string errorDescripcion = "";

                    conexionLinqDataContext miLinq = new conexionLinqDataContext();
                    miLinq.SP_INGRESAR_DOMICILIO(req.domicilio.IdCliente, req.domicilio.Provincia, req.domicilio.Canton, req.domicilio.Direccion, ref returnId, ref errorId, ref errorDescripcion);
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

        // Método para obtener los domicilios de un cliente
        public ResObtener_Domicilio_Cliente ObtenerDomicilioCliente(ReqObtener_Domicilio_Cliente req)
        {
            ResObtener_Domicilio_Cliente res = new ResObtener_Domicilio_Cliente();

            try
            {
                if (req == null || req.IdCliente <= 0)
                {
                    res.resultado = false;
                    res.error = "Bad request - ID del cliente es incorrecto";
                }
                else
                {
                    conexionLinqDataContext miLinq = new conexionLinqDataContext();

                    // Ejecutar el procedimiento almacenado y obtener los resultados
                    List<SP_OBTENER_DOMICILIOS_CLIENTEResult> resultSet = miLinq.SP_OBTENER_DOMICILIOS_CLIENTE(req.IdCliente).ToList();

                    // Mapear los resultados a objetos Obtener_Domicilio_Cliente
                    foreach (SP_OBTENER_DOMICILIOS_CLIENTEResult domicilioLinq in resultSet)
                    {
                        res.MiListaObtenerDomicilios.Add(FabricaDeDomicilio(domicilioLinq));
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

        // Método para mapear los resultados del procedimiento almacenado a objetos Obtener_Domicilio_Cliente
        private Obtener_Domicilio_Cliente FabricaDeDomicilio(SP_OBTENER_DOMICILIOS_CLIENTEResult domicilioLinq)
        {
            Obtener_Domicilio_Cliente domicilioFabricado = new Obtener_Domicilio_Cliente();
            domicilioFabricado.IdDomicilio = domicilioLinq.idDomicilio;
            domicilioFabricado.Provincia = domicilioLinq.PROVINCIA;
            domicilioFabricado.Canton = domicilioLinq.CANTON;
            domicilioFabricado.Direccion = domicilioLinq.DIRECCION;

            return domicilioFabricado;
        }

    }
}
