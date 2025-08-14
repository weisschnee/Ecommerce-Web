using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Homer_MVC.Models
{
    public class CarritoModel
    {
        public class Obtener
        {

            public Obtener() {

                listaObtenerModeloCarrito = new List<Obtener>();
            }    
           

            [Required(ErrorMessage = "El ID del carrito es obligatorio")]
            public int? IdCarrito { get; set; }

            [Required(ErrorMessage = "El ID del carrito es obligatorio")]
            public int? IdCliente { get; set; }

            [Required(ErrorMessage = "El ID del carrito es obligatorio")]
            public int? IdProducto { get; set; }

            public string Nombre { get; set; }

            public int? Cantidad { get; set; }

            public decimal? Total { get; set; }

            public List<Obtener> listaObtenerModeloCarrito = new List<Obtener>();
        }
    }
}
