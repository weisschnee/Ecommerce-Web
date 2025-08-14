using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Homer_MVC.Entidades
{
	public class Usuario
	{
		public int idCliente { get; set; }
		public string nombre { get; set; }
		public string apellidos {  get; set; }
		public string correoElectronico { get; set; }
		public string password { get; set; }
        public int TipoUsuario { get; set; }
    }
}