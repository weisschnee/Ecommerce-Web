using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Homer_MVC.Models
{
    public class ProductoModel
    {
        public class Obtener
        {

            public Obtener()
            {
                listaObtenerModelo = new List<Obtener>();
            }

            public int IdProducto { get; set; }

            public string Nombre { get; set; }

            public string Descripcion { get; set; }

            public int Stock { get; set; }

            public decimal Precio { get; set; }

            public decimal PrecioDescuento  { get; set; }

            public string ProveedorNombre { get; set; }

            public string CategoriaNombre { get; set; }

            public int Descuento { get; set; }

            public List<Obtener> listaObtenerModelo = new List<Obtener>();
        }

        //public class listaObtener { 
        //List<Obtener> listaObtenerModelo = new List<Obtener>();
        //}



    }
}