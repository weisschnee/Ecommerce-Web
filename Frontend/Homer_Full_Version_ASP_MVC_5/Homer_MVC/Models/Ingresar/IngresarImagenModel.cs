using System;
using System.ComponentModel.DataAnnotations;

namespace Homer_MVC.Models
{
    public class IngresarImagenModel
    {
        [Required(ErrorMessage = "El nombre del producto es obligatorio")]
        [StringLength(100, ErrorMessage = "El nombre del producto no puede ser más de 100 caracteres")]
        public string NombreProducto { get; set; }

        [Required(ErrorMessage = "La ruta de la imagen es obligatoria")]
        [StringLength(200, ErrorMessage = "La ruta de la imagen no puede ser más de 200 caracteres")]
        public string RutaImagen { get; set; }
    }
}
