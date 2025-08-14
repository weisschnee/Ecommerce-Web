using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tienda.AccesoDatos;
using Tienda.Modelos;
using Tienda.Modelos.Entidades.Obtener;
using Tienda.Modelos.Request;

namespace Tienda.Logica
{
    public class LogVariante
    {
        public ResIngresarVariante ingresarVariante(ReqIngresarVariante req)
        {
            ResIngresarVariante res = new ResIngresarVariante();

            try
            {
                if (req == null)
                {
                    res.resultado = false;
                    res.error = "Bad request";
                }
                else if (string.IsNullOrEmpty(req.variante.NombreProducto))
                {
                    res.resultado = false;
                    res.error = "Nombre del producto es requerido";
                }
                else if (string.IsNullOrEmpty(req.variante.NombreVariante))
                {
                    res.resultado = false;
                    res.error = "Nombre de la variante es requerido";
                }
                else
                {
                    int? returnId = 0;
                    int? errorId = 0;
                    string errorDescripcion = "";

                    conexionLinqDataContext miLinq = new conexionLinqDataContext();
                    miLinq.SP_INGRESAR_VARIANTE(req.variante.NombreProducto, req.variante.NombreVariante, ref returnId, ref errorId, ref errorDescripcion);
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

        // Método para obtener las variantes de un producto
        public ResObtener_Variable_Producto ObtenerVarianteProducto(ReqObtener_Variable_Producto req)
        {
            ResObtener_Variable_Producto res = new ResObtener_Variable_Producto();

            try
            {
                if (req == null || req.IdProducto <= 0)
                {
                    res.resultado = false;
                    res.error = "Bad request - ID del producto es incorrecto";
                }
                else
                {
                    conexionLinqDataContext miLinq = new conexionLinqDataContext();

                    // Ejecutar el procedimiento almacenado y obtener los resultados
                    List<SP_OBTENER_VARIANTEPRODUCTOS_PRODUCTOResult> resultSet = miLinq.SP_OBTENER_VARIANTEPRODUCTOS_PRODUCTO(req.IdProducto).ToList();

                    // Mapear los resultados a objetos Obtener_Variante_Producto
                    foreach (SP_OBTENER_VARIANTEPRODUCTOS_PRODUCTOResult varianteLinq in resultSet)
                    {
                        res.MiListaVarianteProducto.Add(FabricaDeVariante(varianteLinq));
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

        // Método para mapear los resultados del procedimiento almacenado a objetos Obtener_Variante_Producto
        private Obtener_Variante_Producto FabricaDeVariante(SP_OBTENER_VARIANTEPRODUCTOS_PRODUCTOResult varianteLinq)
        {
            Obtener_Variante_Producto varianteFabricada = new Obtener_Variante_Producto();
            varianteFabricada.IdVarianteProducto = varianteLinq.idVarianteProducto;
            varianteFabricada.Variante = varianteLinq.VARIANTE;

            return varianteFabricada;
        }

    }
}
