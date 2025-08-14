using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Homer_MVC.Entidades.Entities.Obtener
{
    public class ObtenerProducto
    {
        public int IdProducto { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public int Stock { get; set; }
        public decimal Precio { get; set; }
        public string ProveedorNombre { get; set; }
        public string CategoriaNombre { get; set; }
        public int Descuento { get; set; }
    }
}