using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tienda.AccesoDatos;
using Tienda.Modelos;
using Tienda.Modelos.Entidades.Obtener;
using Tienda.Modelos.Entidades.Otros;
using Tienda.Modelos.Request.otros;
using Tienda.Modelos.Response.Otros;

namespace Tienda.Logica
{
    public class LogCliente
    {
        public ResIngresarCliente IngresarCliente(ReqIngresarCliente req)
        {
            ResIngresarCliente res = new ResIngresarCliente();

            try
            {
                if (req == null)
                {
                    res.resultado = false;
                    res.error = "Bad request";
                }
                else if (string.IsNullOrEmpty(req.cliente.Nombre))
                {
                    res.resultado = false;
                    res.error = "Nombre incorrecto";
                }
                else if (string.IsNullOrEmpty(req.cliente.Apellidos))
                {
                    res.resultado = false;
                    res.error = "Apellido incorrecto";
                }
                else if (string.IsNullOrEmpty(req.cliente.CorreoElectronico))
                {
                    res.resultado = false;
                    res.error = "Email incorrecto";
                }
                else if (string.IsNullOrEmpty(req.cliente.Password))
                {
                    res.resultado = false;
                    res.error = "Contraseña incorrecto";
                }
                else if (req.cliente.TipoUsuario == 0)
                {
                    res.resultado = false;
                    res.error = "Usuario incorrecta";
                }
                else
                {
                    int? returnId = 0;
                    int? errorId = 0;
                    string errorDescripcion = "";

                    conexionLinqDataContext miLinq = new conexionLinqDataContext();
                    miLinq.SP_INGRESAR_CLIENTE(req.cliente.Nombre, req.cliente.Apellidos, req.cliente.CorreoElectronico, req.cliente.Password,2 ,ref returnId, ref errorId, ref errorDescripcion);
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

        // Método para obtener clientes
        public ResLogin ObtenerCliente(ReqLogin req)
        {
            ResLogin res = new ResLogin();


            try
            {
                if (req == null)
                {
                    res.resultado = false;
                    res.error = "Bad request";
                }
                else if (string.IsNullOrEmpty(req.login.CorreoElectronico))
                {
                    res.resultado = false;
                    res.error = "Email incorrecto";
                }
                else if (string.IsNullOrEmpty(req.login.Password))
                {
                    res.resultado = false;
                    res.error = "Contraseña incorrecto";
                }
                else
                {
                    int? returnId = 0;
                    int? errorId = 0;
                    string errorDescripcion = "";
                    string nombre = "";
                    string apellidos = "";
                    int? tipoUsuario = 0;

                    conexionLinqDataContext miLinq = new conexionLinqDataContext();
                    miLinq.SP_LOGIN( req.login.CorreoElectronico , req.login.Password, ref returnId,ref nombre,ref apellidos,ref tipoUsuario, ref errorId, ref errorDescripcion);
                    if (returnId <= 0 || returnId == null)
                    {
                        res.resultado = false;
                        res.error = "Error en base de Datos";
                    }
                    else
                    {
                        res.resultado = true;
                        res.IdCliente = returnId;
                        res.nombre = nombre;
                        res.apellido = apellidos;
                        res.tipoUsuario= tipoUsuario;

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

        // Método para mapear los resultados del procedimiento almacenado a objetos ObtenerCliente
        private ObtenerCliente FabricaDeCliente(SP_OBTENER_CLIENTESResult clienteLinq)
        {
            ObtenerCliente clienteFabricado = new ObtenerCliente();
            clienteFabricado.IdCliente = clienteLinq.idCliente;
            clienteFabricado.Nombre = clienteLinq.NOMBRE;
            clienteFabricado.Apellidos = clienteLinq.APELLIDOS;
            clienteFabricado.CorreoElectronico = clienteLinq.CORREO_ELECTRONICO;
            clienteFabricado.TipoUsuario = clienteLinq.TIPO_USUARIO;

            return clienteFabricado;
        }



    }
}
