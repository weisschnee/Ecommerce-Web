using System;
using System.ComponentModel.DataAnnotations;

namespace Homer_MVC.Models
{
    public class ProveedoresModel
    {
        public class Obtener
        {
            [Required(ErrorMessage = "El ID del proveedor es obligatorio")]
            public int IdProveedor { get; set; }

            [Required(ErrorMessage = "Ingrese el nombre del proveedor")]
            [StringLength(100, ErrorMessage = "El nombre no puede ser más de 100 caracteres")]
            public string NombreProveedor { get; set; }

            [Required(ErrorMessage = "Ingrese el nombre del contacto")]
            [StringLength(100, ErrorMessage = "El nombre no puede ser más de 100 caracteres")]
            public string NombreContacto { get; set; }

            [Required(ErrorMessage = "Ingrese el correo electrónico")]
            [EmailAddress(ErrorMessage = "Ingrese un correo válido")]
            public string CorreoElectronico { get; set; }

            [Required(ErrorMessage = "Ingrese el teléfono")]
            [Phone(ErrorMessage = "Ingrese un número de teléfono válido")]
            public string Telefono { get; set; }
        }
    }
}
