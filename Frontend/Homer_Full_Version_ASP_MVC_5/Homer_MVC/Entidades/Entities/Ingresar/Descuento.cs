using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Homer_MVC.Entidades.Entities
{
    public class Descuento
    {
        public int Descuentos { get; set; }
        public DateTime FechaInicio { get; set; }
        public DateTime FechaFin { get; set; }
    }
}