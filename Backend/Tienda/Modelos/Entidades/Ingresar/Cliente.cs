using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tienda.Modelos
{
    public class Cliente
    {
        public int idCliente { get; set; }  
        public string Nombre { get; set; }
        public string Apellidos { get; set; }
        public string CorreoElectronico { get; set; }
        public string Password { get; set; }
        public int TipoUsuario { get; set; }
    }
}
