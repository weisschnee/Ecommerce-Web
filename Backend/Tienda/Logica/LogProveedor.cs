using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tienda.AccesoDatos;
using Tienda.Modelo;
using Tienda.Modelos;
using Tienda.Modelos.Entidades.Obtener;

namespace Tienda.Logica
{
    public class LogProveedor
    {
        public ResIngresarProveedor ingresarProveedor(ReqIngresarProveedor req)
        {
            ResIngresarProveedor res = new ResIngresarProveedor();

            try
            {
                if (req == null)
                {
                    res.resultado = false;
                    res.error = "Bad request";
                }
                else if (string.IsNullOrEmpty(req.proveedores.Nombre))
                {
                    res.resultado = false;
                    res.error = "Nombre del proveedor es requerido";
                }
                else if (string.IsNullOrEmpty(req.proveedores.Telefono))
                {
                    res.resultado = false;
                    res.error = "Telefono del proveedor es requerido";
                }
                else
                {
                    int? returnId = 0;
                    int? errorId = 0;
                    string errorDescripcion = "";

                    conexionLinqDataContext miLinq = new conexionLinqDataContext();
                    miLinq.SP_INGRESAR_PROVEEDOR(req.proveedores.Nombre, req.proveedores.Telefono, ref returnId, ref errorId, ref errorDescripcion);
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

        // Método para obtener proveedores
        public ResObtenerProveedores ObtenerProveedores()
        {
            ResObtenerProveedores res = new ResObtenerProveedores();

            try
            {
                conexionLinqDataContext miLinq = new conexionLinqDataContext();

                // Ejecutar el procedimiento almacenado y obtener los resultados
                List<SP_OBTENER_PROVEEDORESResult> resultSet = miLinq.SP_OBTENER_PROVEEDORES().ToList();

                // Mapear los resultados a objetos ObtenerProveedores
                foreach (SP_OBTENER_PROVEEDORESResult proveedorLinq in resultSet)
                {
                    res.MiListaObtenerProveedores.Add(FabricaDeProveedor(proveedorLinq));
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

        // Método para mapear los resultados del procedimiento almacenado a objetos ObtenerProveedores
        private ObtenerProveedores FabricaDeProveedor(SP_OBTENER_PROVEEDORESResult proveedorLinq)
        {
            ObtenerProveedores proveedorFabricado = new ObtenerProveedores();
            proveedorFabricado.IdProveedor = proveedorLinq.idProveedor;
            proveedorFabricado.Nombre = proveedorLinq.NOMBRE;
            proveedorFabricado.Telefono = proveedorLinq.TELEFONO;

            return proveedorFabricado;
        }

    }
}
