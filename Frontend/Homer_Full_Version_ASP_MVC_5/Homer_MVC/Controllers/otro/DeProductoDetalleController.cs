using Homer_MVC.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Homer_MVC.Controllers.otro
{
    public class DeProductoDetalleController : Controller
    {
        public ObjetoUnicoModel SeleccionarModel { get; set; }

        public List<ImagenesProductoModel.Obtener> imagenesModel = new List<ImagenesProductoModel.Obtener>();

        public UserSesionModel sesionModel { get; set; }

        public ProductoModel.Obtener productosModel { get; set; }

        public List<ImagenesProductoModel.Obtener> imagenesMasModel = new List<ImagenesProductoModel.Obtener>();



    }
}
