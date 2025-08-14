using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Homer_MVC.Models
{
    public class ImagenesProductoModel
    {
        public class Obtener
        {

          

            [Required(ErrorMessage = "El ID de la imagen es obligatorio")]
            public int IdImagen { get; set; }

            [Required(ErrorMessage = "El ID del producto es obligatorio")]
            public int? IdProducto { get; set; }

            [Required(ErrorMessage = "El nombre es obligatorio")]
            public string ImagenNombre { get; set; }

            [Required(ErrorMessage = "Ingrese la URL de la imagen")]
            [Url(ErrorMessage = "Ingrese una URL válida")]
            public string ImagenUrl { get; set; } // Tipo string para la URL de la imagen

          
        }
    }
}
