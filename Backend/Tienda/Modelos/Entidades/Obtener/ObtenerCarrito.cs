using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tienda.Modelos.Entidades.Obtener
{
    public class ObtenerCarrito
    {

        public class Carrito
        {


            public int? IdCarrito { get; set; }
            public int? IdCliente { get; set; }
            public int? IdProducto { get; set; }
            public string Nombre { get; set; }
            public int? Cantidad { get; set; }

        }


        public class Obtener
        {

            public int? IdCliente { get; set; }

        }

    }
}
