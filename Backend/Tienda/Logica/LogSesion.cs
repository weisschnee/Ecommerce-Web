
using System;
using Tienda.AccesoDatos;
using Tienda.Modelos;

namespace BackEnd.Logica
{
    public class LogSesion
    {
        //public bool abrirSesion(Cliente cliente, string dispositivo)
        //{
        //    try
        //    {
        //        // Crear un nuevo GUID para la sesión
        //        Guid nuevoGuid = Guid.NewGuid();
        //        string sesion = nuevoGuid.ToString();

        //        // Variables para los parámetros de salida del SP
        //        int? idReturn = 0;
        //        int? idError = 0;
        //        string errorBd = "";

        //        // Crear la conexión a la base de datos
        //        using (conexionLinqDataContext linq = new conexionLinqDataContext())
        //        {
        //            // Llamar al stored procedure para abrir sesión
        //            linq.SP_ABRIR_SESION(sesion, cliente.idCliente, dispositivo, ref idReturn, ref idError, ref errorBd);
        //        }

        //        // Evaluar el resultado del stored procedure
        //        if (idError != null && idError == 0)
        //        {
        //            return true; // Sesión abierta con éxito
        //        }
        //        else
        //        {
        //            return false; // Error al abrir la sesión
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        // Manejo de errores
        //        return false;
        //    }
        //}

        //public bool cerrarSesion(string sesion)
        //{
        //    try
        //    {
        //        // Crear la conexión a la base de datos
        //        using (conexionLinqDataContext linq = new conexionLinqDataContext())
        //        {
        //            // Llamar al stored procedure para cerrar sesión
        //            linq.SP_CERRAR_SESION(sesion);
        //        }

        //        return true; // Sesión cerrada con éxito
        //    }
        //    catch (Exception ex)
        //    {
        //        // Manejo de errores
        //        return false;
        //    }
        //}
    }
}
