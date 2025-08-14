using System;
using System.ComponentModel.DataAnnotations;

namespace Homer_MVC.Models
{
    public class DetallesPedidoModel
    {
        public class Obtener
        {
            [Required(ErrorMessage = "Ingrese la cantidad")]
            [Range(1, int.MaxValue, ErrorMessage = "La cantidad debe ser al menos 1")]
            public int Cantidad { get; set; }

            [StringLength(100, ErrorMessage = "La variante no puede ser más de 100 caracteres")]
            public string Variante { get; set; }

            [Required(ErrorMessage = "Ingrese el precio")]
            [Range(0.01, double.MaxValue, ErrorMessage = "El precio debe ser mayor a 0")]
            public decimal Precio { get; set; }

            [Required(ErrorMessage = "Ingrese el nombre del producto")]
            [StringLength(100, ErrorMessage = "El nombre no puede ser más de 100 caracteres")]
            public string Nombre { get; set; }

            [StringLength(500, ErrorMessage = "La descripción no puede ser más de 500 caracteres")]
            public string Descripcion { get; set; }
        }
    }
}
