//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;
//using Tienda.AccesoDatos;
//using Tienda.Modelos;
//using Tienda.Modelos.Entidades.Obtener;

//namespace Tienda.Logica
//{
//    public class LogImagen
//    {
//        public ResIngresarImagen ingresarImagen(ReqIngresarImagen req)
//        {
//            ResIngresarImagen res = new ResIngresarImagen();

//            try
//            {
//                if (req == null)
//                {
//                    res.resultado = false;
//                    res.error = "Bad request";
//                }
//                else if (string.IsNullOrEmpty(req.imagen.NombreProducto))
//                {
//                    res.resultado = false;
//                    res.error = "Nombre del producto es requerido";
//                }
//                else if (string.IsNullOrEmpty(req.imagen.RutaImagen))
//                {
//                    res.resultado = false;
//                    res.error = "Ruta de la imagen es requerida";
//                }
//                else
//                {
//                    int? returnId = 0;
//                    int? errorId = 0;
//                    string errorDescripcion = "";

//                    conexionLinqDataContext miLinq = new conexionLinqDataContext();
//                    miLinq.SP_INGRESAR_IMAGEN(req.imagen.NombreProducto, req.imagen.RutaImagen, ref returnId, ref errorId, ref errorDescripcion);
//                    if (returnId <= 0 || returnId == null)
//                    {
//                        res.resultado = false;
//                        res.error = "Error en base de Datos";
//                    }
//                    else
//                    {
//                        res.resultado = true;
//                    }
//                }
//            }
//            catch (Exception ex)
//            {
//                res.resultado = false;
//                res.error = "500 - Error Interno!!!";
//            }
//            return res;
//        }

//        // Método para obtener las imágenes de un producto
//        public ResObtener_Imagen_Producto ObtenerImagenProducto(ReqObtener_Imgen_Producto req)
//        {
//            ResObtener_Imagen_Producto res = new ResObtener_Imagen_Producto();

//            try
//            {
//                if (req == null || req.IdProducto <= 0)
//                {
//                    res.resultado = false;
//                    res.error = "Bad request - ID del producto es incorrecto";
//                }
//                else
//                {
//                    conexionLinqDataContext miLinq = new conexionLinqDataContext();

//                    // Ejecutar el procedimiento almacenado y obtener los resultados
//                    List<SP_OBTENER_IMAGENES_PRODUCTOResult> resultSet = miLinq.SP_OBTENER_IMAGENES_PRODUCTO(req.IdProducto).ToList();

//                    // Mapear los resultados a objetos Obtener_Imagenes_Producto
//                    foreach (SP_OBTENER_IMAGENES_PRODUCTOResult imagenLinq in resultSet)
//                    {
//                        res.MiListaObtenerImagen.Add(FabricaDeImagen(imagenLinq));
//                    }

//                    // Si todo va bien, se establece el resultado como verdadero
//                    res.resultado = true;
//                }
//            }
//            catch (Exception ex)
//            {
//                // Si ocurre un error, se establece el resultado como falso
//                res.resultado = false;
//                res.error = "500 - Error Interno!!!";
//            }

//            return res;
//        }

//        // Método para mapear los resultados del procedimiento almacenado a objetos Obtener_Imagenes_Producto
//        private Obtener_Imagenes_Producto FabricaDeImagen(SP_OBTENER_IMAGENES_PRODUCTOResult imagenLinq)
//        {
//            Obtener_Imagenes_Producto imagenFabricada = new Obtener_Imagenes_Producto();
//            imagenFabricada.IdImagen = imagenLinq.idImagen;
//            imagenFabricada.ImagenUrl = imagenLinq.IMAGEN;

//            return imagenFabricada;
//        }

//    }
//}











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
    public class LogImagen
    {
        //public ResIngresarImagen ingresarImagen(ReqIngresarImagen req)
        //{
        //    ResIngresarImagen res = new ResIngresarImagen();

        //    try
        //    {
        //        if (req == null)
        //        {
        //            res.resultado = false;
        //            res.error = "Bad request";
        //        }
        //        else if (string.IsNullOrEmpty(req.imagen.NombreProducto))
        //        {
        //            res.resultado = false;
        //            res.error = "Nombre del producto es requerido";
        //        }
        //        else if (req.imagen.imagen == null || req.imagen.imagen.Length == 0) // Validación para bytes
        //        {
        //            res.resultado = false;
        //            res.error = "La imagen en bytes es requerida";
        //        }
        //        else
        //        {
        //            int? returnId = 0;
        //            int? errorId = 0;
        //            string errorDescripcion = "";

        //            conexionLinqDataContext miLinq = new conexionLinqDataContext();
        //            miLinq.SP_INGRESAR_IMAGEN(req.imagen.NombreProducto,req.imagen. req.imagen.imagen, ref returnId, ref errorId, ref errorDescripcion); // Llamada al SP modificado

        //            if (returnId <= 0 || returnId == null)
        //            {
        //                res.resultado = false;
        //                res.error = "Error en base de Datos";
        //            }
        //            else
        //            {
        //                res.resultado = true;
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        res.resultado = false;
        //        res.error = "500 - Error Interno!!!";
        //    }
        //    return res;
        //}

        public ResObtener_Imagen_Producto ObtenerImagenProducto(ReqObtener_Imgen_Producto req)
        {
            ResObtener_Imagen_Producto res = new ResObtener_Imagen_Producto();

            try
            {
                if (req == null || req.IdProducto <= 0)
                {
                    res.resultado = false;
                    res.error = "Bad request - ID del producto es incorrecto";
                }
                else
                {
                    using (var miLinq = new conexionLinqDataContext())
                    {
                        var resultSet = miLinq.SP_OBTENER_IMAGENES_PRODUCTO(req.IdProducto).ToList();

                        foreach (var imagenLinq in resultSet)
                        {
                            Obtener_Imagenes_Producto imagen = FabricaDeImagen(imagenLinq);
                            res.MiListaObtenerImagen.Add(imagen);
                        }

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

        private Obtener_Imagenes_Producto FabricaDeImagen(SP_OBTENER_IMAGENES_PRODUCTOResult imagenLinq)
        {
            return new Obtener_Imagenes_Producto
            {
                IdImagen = imagenLinq.idImagen,
                ImagenNombre = imagenLinq.IMAGENURL,
                ImagenUrl = imagenLinq.IMAGEN.ToArray() // Asegúrate de que ImagenUrl sea byte[]
            };
        }



    }
}






