using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Homer_MVC.Entidades
{
	public class ResBase
	{
		public bool resultado {  get; set; }
		public List<string> listaDeErrores {  get; set; }

        public string error { get; set; }
    }
}