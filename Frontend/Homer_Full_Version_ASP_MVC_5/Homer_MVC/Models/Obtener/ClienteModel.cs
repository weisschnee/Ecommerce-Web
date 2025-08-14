using System;
using System.ComponentModel.DataAnnotations;

namespace Homer_MVC.Models
{
    public class ClienteModel
    {
        public class Obtener
        {
            [Required(ErrorMessage = "El ID del cliente es obligatorio")]
            public int IdCliente { get; set; }

            [Required(ErrorMessage = "Ingrese el nombre del cliente")]
            [StringLength(100, ErrorMessage = "El nombre no puede ser más de 100 caracteres")]
            public string Nombre { get; set; }

            [Required(ErrorMessage = "Ingrese los apellidos del cliente")]
            [StringLength(100, ErrorMessage = "Los apellidos no pueden ser más de 100 caracteres")]
            public string Apellidos { get; set; }

            [Required(ErrorMessage = "Ingrese el correo electrónico")]
            [EmailAddress(ErrorMessage = "Ingrese un correo válido")]
            public string CorreoElectronico { get; set; }

            [Required(ErrorMessage = "Ingrese el tipo de usuario")]
            [Range(1, int.MaxValue, ErrorMessage = "El tipo de usuario debe ser un número positivo")]
            public int TipoUsuario { get; set; }
        }
    }
}
