using System;
using System.ComponentModel.DataAnnotations;

namespace Homer_MVC.Models
{
    public class CategoriaModel
    {
        public class Obtener
        {
            [Required(ErrorMessage = "El ID de la categoría es obligatorio")]
            public int IdCategoria { get; set; }

            [Required(ErrorMessage = "Ingrese el nombre de la categoría")]
            [StringLength(100, ErrorMessage = "El nombre no puede ser más de 100 caracteres")]
            public string Nombre { get; set; }
        }
    }
}
