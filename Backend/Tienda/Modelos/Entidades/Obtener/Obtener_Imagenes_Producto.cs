using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tienda.Modelos.Entidades.Obtener
{
    public class Obtener_Imagenes_Producto
    {
        public int? IdImagen {  get; set; }

        public int? IdProducto { get; set; }

        public string ImagenNombre { get; set; }
        public byte[] ImagenUrl { get; set; }
    }
}
