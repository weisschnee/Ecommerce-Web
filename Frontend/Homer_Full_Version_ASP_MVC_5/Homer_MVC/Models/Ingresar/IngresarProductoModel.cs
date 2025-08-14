using System;
using System.ComponentModel.DataAnnotations;

namespace Homer_MVC.Models
{
    public class IngresarProductoModel
    {
        [Required(ErrorMessage = "El nombre es obligatorio")]
        [StringLength(100, ErrorMessage = "El nombre no puede ser más de 100 caracteres")]
        public string Nombre { get; set; }

        [StringLength(500, ErrorMessage = "La descripción no puede ser más de 500 caracteres")]
        public string Descripcion { get; set; }

        [Required(ErrorMessage = "El stock es obligatorio")]
        [Range(0, int.MaxValue, ErrorMessage = "El stock debe ser al menos 0")]
        public int Stock { get; set; }

        [Required(ErrorMessage = "El precio es obligatorio")]
        [Range(0.01, double.MaxValue, ErrorMessage = "El precio debe ser mayor a 0")]
        public decimal Precio { get; set; }

        [StringLength(100, ErrorMessage = "El nombre del proveedor no puede ser más de 100 caracteres")]
        public string NombreProveedor { get; set; }

        [StringLength(100, ErrorMessage = "El nombre de la categoría no puede ser más de 100 caracteres")]
        public string NombreCategoria { get; set; }
    }
}
