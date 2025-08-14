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
    public class LogCategoria
    {
        public ResIngresarCategoria IngresarCategoria(ReqIngresarCategoria req)
        {
            ResIngresarCategoria res = new ResIngresarCategoria();

            try
            {
                if (req == null)
                {
                    res.resultado = false;
                    res.error = "Bad request";
                }
                else if (string.IsNullOrEmpty(req.categoria.Nombre))
                {
                    res.resultado = false;
                    res.error = "Nombre incorrecto";
                }
                else
                {
                    int? returnId = 0;
                    int? errorId = 0;
                    string errorDescripcion = "";

                    conexionLinqDataContext miLinq = new conexionLinqDataContext();
                    miLinq.SP_INGRESAR_CATEGORIA(req.categoria.Nombre, ref returnId, ref errorId, ref errorDescripcion);
                    if (returnId <= 0 || returnId == null)
                    {
                        res.resultado = false;
                        res.error = "Error en base de Datos";
                    }
                    else
                    {
                        // Todo Bien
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


        public ResObtenerCategoria ObtenerCategoria()
        {
            ResObtenerCategoria res = new ResObtenerCategoria();

            try
            {
                // Conexión al Linq
                conexionLinqDataContext miLinq = new conexionLinqDataContext();

                // Obtener datos desde el procedimiento almacenado
                List<SP_OBTENER_CATEGORIASResult> resultSet = miLinq.SP_OBTENER_CATEGORIAS().ToList();

                // Inicializar la lista si no está inicializada
                if (res.MiListaObtenerCategoria == null)
                {
                    res.MiListaObtenerCategoria = new List<ObtenerCategoria>();
                }

                // Convertir los resultados a la lista de ObtenerCategoria
                foreach (SP_OBTENER_CATEGORIASResult unaCategoria in resultSet)
                {
                    res.MiListaObtenerCategoria.Add(this.FabricaDeCategoria(unaCategoria));
                }

                // Si todo va bien, el resultado es verdadero
                res.resultado = true;
            }
            catch (Exception ex)
            {
                // Manejo de excepciones
                res.resultado = false;
                res.error = "500 - Error Interno!!!";
            }

            return res;
        }

        private ObtenerCategoria FabricaDeCategoria(SP_OBTENER_CATEGORIASResult categoriaLinq)
        {
            ObtenerCategoria categoriaFabricada = new ObtenerCategoria
            {
                IdCategoria = categoriaLinq.idCategoria,
                Nombre = categoriaLinq.NOMBRE          
            };
            return categoriaFabricada;
        }


    }
}
