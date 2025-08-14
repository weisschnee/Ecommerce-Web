using System;
using System.ComponentModel.DataAnnotations;

namespace Homer_MVC.Models
{
    public class DescuentoModel
    {
        public class Obtener
        {
            [Required(ErrorMessage = "El ID del descuento es obligatorio")]
            public int IdDescuento { get; set; }

            [Required(ErrorMessage = "Ingrese la fecha de inicio")]
            public DateTime FechaInicio { get; set; }

            [Required(ErrorMessage = "Ingrese la fecha de fin")]
            [CompareDate("FechaInicio", ErrorMessage = "La fecha de fin debe ser posterior a la fecha de inicio")]
            public DateTime FechaFin { get; set; }
        }
    }

    public class CompareDateAttribute : ValidationAttribute
    {
        private readonly string _otherPropertyName;

        public CompareDateAttribute(string otherPropertyName)
        {
            _otherPropertyName = otherPropertyName;
        }

        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            var otherProperty = validationContext.ObjectType.GetProperty(_otherPropertyName);
            if (otherProperty == null)
                return new ValidationResult($"Property '{_otherPropertyName}' not found.");

            var otherDate = (DateTime)otherProperty.GetValue(validationContext.ObjectInstance);

            if ((DateTime)value > otherDate)
                return ValidationResult.Success;
            else
                return new ValidationResult(ErrorMessage);
        }
    }
}
