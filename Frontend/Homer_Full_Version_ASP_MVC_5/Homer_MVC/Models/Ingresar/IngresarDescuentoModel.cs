using System;
using System.ComponentModel.DataAnnotations;

namespace Homer_MVC.Models
{
    public class IngresarDescuentoModel
    {
        [Required(ErrorMessage = "El descuento es obligatorio")]
        [Range(0, 100, ErrorMessage = "El descuento debe estar entre 0 y 100")]
        public int Descuentos { get; set; }

        [Required(ErrorMessage = "La fecha de inicio es obligatoria")]
        public DateTime FechaInicio { get; set; }

        [Required(ErrorMessage = "La fecha de fin es obligatoria")]
        public DateTime FechaFin { get; set; }
    }
}
