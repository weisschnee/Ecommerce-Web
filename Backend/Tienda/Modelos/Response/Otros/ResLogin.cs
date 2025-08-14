using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tienda.Modelos.Response.Otros
{
    public class ResLogin : Resbase
    {
        public string nombre { get; set; }
        public string apellido { get; set; }
        public int? tipoUsuario { get; set; }
        public int? IdCliente { get; set; }
    }
}
