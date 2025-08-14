using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tienda.Modelos
{
    public class Imagen
    {
        public int? IdProducto { get; set; }
        public  string ImagenNombre { get; set; }
        public byte[] imagen { get; set; }

    
    }
}
