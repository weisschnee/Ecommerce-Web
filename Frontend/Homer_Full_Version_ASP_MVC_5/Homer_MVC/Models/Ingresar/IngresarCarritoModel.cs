using System;
using System.ComponentModel.DataAnnotations;

namespace Homer_MVC.Models
{
    public class IngresarCarritoModel
    {
       
        public int IdCliente { get; set; }

      
        public int IdProducto { get; set; }

       
        public int Cantidad { get; set; }

     
    }
}
