using System;
using System.ComponentModel.DataAnnotations;

namespace Homer_MVC.Models
{
    public class IngresarPedidoModel
    {
        [Required(ErrorMessage = "El ID del cliente es obligatorio")]
        public int IdCliente { get; set; }

        [Required(ErrorMessage = "El ID del domicilio es obligatorio")]
        public int IdDomicilio { get; set; }

        [Required(ErrorMessage = "El código del pedido es obligatorio")]
        [StringLength(50, ErrorMessage = "El código no puede ser más de 50 caracteres")]
        public string CodigoPedido { get; set; }

        [Required(ErrorMessage = "El total es obligatorio")]
        [Range(0.01, double.MaxValue, ErrorMessage = "El total debe ser mayor a 0")]
        public decimal Total { get; set; }
    }
}
