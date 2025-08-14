using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Homer_MVC.Entidades.Entities.Obtener
{
    public class ObtenerImagenesProducto
    {
        public int IdImagen { get; set; }

        public int? IdProducto { get; set; }

        public string ImagenNombre { get; set; }

        public byte [] ImagenUrl { get; set; }
    }
}