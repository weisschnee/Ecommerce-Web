using System;
using System.ComponentModel.DataAnnotations;

namespace Homer_MVC.Models
{
    public class DomicilioClienteModel
    {
        public class Obtener
        {
            [Required(ErrorMessage = "El ID del domicilio es obligatorio")]
            public int IdDomicilio { get; set; }

            [Required(ErrorMessage = "Ingrese la provincia")]
            [StringLength(100, ErrorMessage = "La provincia no puede ser más de 100 caracteres")]
            public string Provincia { get; set; }

            [Required(ErrorMessage = "Ingrese el cantón")]
            [StringLength(100, ErrorMessage = "El cantón no puede ser más de 100 caracteres")]
            public string Canton { get; set; }

            [Required(ErrorMessage = "Ingrese la dirección")]
            [StringLength(500, ErrorMessage = "La dirección no puede ser más de 500 caracteres")]
            public string Direccion { get; set; }
        }
    }
}
