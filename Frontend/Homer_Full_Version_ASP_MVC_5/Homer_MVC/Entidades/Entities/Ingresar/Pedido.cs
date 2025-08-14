using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Homer_MVC.Entidades.Entities
{
    public class Pedido
    {
        public int IdCliente { get; set; }
        public string CodigoPedido { get; set; }
        public decimal Total { get; set; }
    }
}