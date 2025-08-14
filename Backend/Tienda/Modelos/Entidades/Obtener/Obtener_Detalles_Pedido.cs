using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tienda.Modelos.Entidades.Obtener
{
    public class Obtener_Detalles_Pedido
    {
        public int Cantidad { get; set; }
        public string Variante { get; set; }
        public decimal Precio { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }   
    }
}
