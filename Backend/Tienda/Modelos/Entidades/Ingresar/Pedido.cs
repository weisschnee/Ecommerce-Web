using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tienda.Modelos
{
    public class Pedido
    {
        public int IdCliente { get; set; }
        public int IdDomicilio { get; set; }
        public string CodigoPedido { get; set; }
        public decimal Total { get; set; }
    }
}
