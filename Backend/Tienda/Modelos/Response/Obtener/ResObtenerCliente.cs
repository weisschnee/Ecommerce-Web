using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tienda.Modelos.Entidades.Obtener;

namespace Tienda.Modelos 
{
    public class ResObtenerCliente : Resbase
    {
        public string nombre { get; set; }
        public string apellido { get; set; }
        public int? tipoUsuario { get; set; }
        public int? Id { get; set; }

    }
}
