using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tienda.Modelos
{
    public class ObtenerPedidos
    {
        public string CodigoPedido { get; set; }
        public decimal Total { get; set; }
        public string NombreCliente { get; set; }
        public string ApellidosCliente { get; set; }
        public string CorreoElectronicoCliente { get; set; }
        public string Provincia { get; set; }
        public string Canton { get; set; }
        public string Direccion { get; set; }
    }
}
