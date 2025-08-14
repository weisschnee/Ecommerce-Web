using System;
using System.ComponentModel.DataAnnotations;

namespace Homer_MVC.Models
{
    public class IngresarCategoriaModel
    {
        [Required(ErrorMessage = "El nombre de la categoría es obligatorio")]
        [StringLength(100, ErrorMessage = "El nombre no puede ser más de 100 caracteres")]
        public string Nombre { get; set; }
    }
}
