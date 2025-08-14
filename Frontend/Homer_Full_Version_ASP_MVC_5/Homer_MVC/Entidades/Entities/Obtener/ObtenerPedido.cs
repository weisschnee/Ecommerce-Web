using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Homer_MVC.Entidades.Entities.Obtener
{
    public class ObtenerPedido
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