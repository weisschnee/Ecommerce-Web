using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tienda.Modelos.Response.Otros
{
    public class ResObjetoUnico:Resbase
    {
        public int? IdProducto { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public int? Stock { get; set; }
        public decimal? Precio { get; set; }
        public string ProveedorNombre { get; set; }
        public string CategoriaNombre { get; set; }
        public int? Descuento { get; set; }
    }
}
