using System;
using System.ComponentModel.DataAnnotations;

namespace Homer_MVC.Models
{
    public class IngresarDomicilioModel
    {
        [Required(ErrorMessage = "El ID del cliente es obligatorio")]
        public int IdCliente { get; set; }

        [Required(ErrorMessage = "La provincia es obligatoria")]
        [StringLength(100, ErrorMessage = "La provincia no puede ser más de 100 caracteres")]
        public string Provincia { get; set; }

        [Required(ErrorMessage = "El cantón es obligatorio")]
        [StringLength(100, ErrorMessage = "El cantón no puede ser más de 100 caracteres")]
        public string Canton { get; set; }

        [Required(ErrorMessage = "La dirección es obligatoria")]
        [StringLength(200, ErrorMessage = "La dirección no puede ser más de 200 caracteres")]
        public string Direccion { get; set; }
    }
}
