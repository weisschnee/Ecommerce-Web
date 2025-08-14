using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tienda.Modelos.Entidades.Ingresar
{
    public class Sesion
    {
        public int id { get; set; }
        public Cliente cliente { get; set; }
        public string sesion { get; set; }
        public bool esValido { get; set; }
    }
}
