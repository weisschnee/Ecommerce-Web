using System;
using System.ComponentModel.DataAnnotations;

namespace Homer_MVC.Models
{

    public class IngresarUsuarioModel
    {
    
    public class Registrar
    {

        [Required(ErrorMessage = "El nombre es obligatorio")]
        [StringLength(100, ErrorMessage = "El nombre no puede ser más de 100 caracteres")]
        public string Nombre { get; set; }

        [Required(ErrorMessage = "Los apellidos son obligatorios")]
        [StringLength(100, ErrorMessage = "Los apellidos no pueden ser más de 100 caracteres")]
        public string Apellidos { get; set; }

        [Required(ErrorMessage = "El correo electrónico es obligatorio")]
        [EmailAddress(ErrorMessage = "Ingrese un correo electrónico válido")]
        public string CorreoElectronico { get; set; }

        [Required(ErrorMessage = "La contraseña es obligatoria")]
        [StringLength(100, ErrorMessage = "La contraseña no puede ser más de 100 caracteres")]
        public string Password { get; set; }
        public string confirmarPassword { get; set; }
    }
        public class Login
        {
            [Required(ErrorMessage = "Ingrese el correo electrónico")]
            [EmailAddress(ErrorMessage = "Ingrese un correo válido")]
            public string correoElectronico { get; set; }

            [Required(ErrorMessage = "Ingrese el password")]
            //[StringLength(100, MinimumLength = 6, ErrorMessage = "La contraseña debe tener al menos 6 caracteres")]
            public string password { get; set; }


        }

    }

}
