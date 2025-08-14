using Homer_MVC.Entidades;
using Homer_MVC.Entidades.Entities;
using Homer_MVC.Entidades.Request;
using Homer_MVC.Entidades.Response;
using Homer_MVC.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Homer_MVC.Controllers
{
    public class UsuarioController : Controller
    {
        [HttpGet]
        public ActionResult Registrar()
        {
            return View();
        }

        [HttpPost]
        public async Task<ActionResult> Registrar(IngresarUsuarioModel.Registrar model)
        {
            string laURL = "https://localhost:44379/";


            if (ModelState.IsValid)
            {
                ReqRegistrar req = new ReqRegistrar();
                req.cliente = new Cliente();
                req.cliente.Nombre = model.Nombre;
                req.cliente.Apellidos = model.Apellidos;
                req.cliente.CorreoElectronico = model.CorreoElectronico;
                req.cliente.Password = model.Password;
                req.cliente.TipoUsuario = 2;

                var jsonContent = new StringContent(JsonConvert.SerializeObject(req), System.Text.Encoding.UTF8, "application/json");

                HttpClient httpClient = new HttpClient();

                try
                {
                    var response = await httpClient.PostAsync(laURL + "APITienda/Cliente/IngresarCliente", jsonContent);

                    if (response.IsSuccessStatusCode)
                    {
                        var responseContent = await response.Content.ReadAsStringAsync();

                        ResIngresarUsuario res = new ResIngresarUsuario();
                        res = JsonConvert.DeserializeObject<ResIngresarUsuario>(responseContent);

                        if (res.resultado)
                        {
                            //Todo bien!!!!
                            return RedirectToAction("Login", "CommonViews");
                        }
                        else
                        {
                            if (res.listaDeErrores != null && res.listaDeErrores.Any())
                            {
                                foreach (var error in res.listaDeErrores)
                                {
                                    ModelState.AddModelError("", error);
                                }
                            }
                        }
                    }
                    else
                    {
                        RedirectToAction("Error_One", "CommonViews");
                    }

                }
                catch (Exception ex)
                {
                    RedirectToAction("Error_One", "CommonViews");
                }

            }
            return View(model);
        }

        [HttpGet]
        public ActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<ActionResult> Login(IngresarUsuarioModel.Login model)
        {
            string laURL = "https://localhost:44379/";

            if (ModelState.IsValid)
            {
               
                ReqLogin req = new ReqLogin
                {
                    login = new Login() // Inicializa el objeto login
                };
                req.login.CorreoElectronico =  model.correoElectronico;
                req.login.Password = model.password;

                var jsonContent = new StringContent(JsonConvert.SerializeObject(req), System.Text.Encoding.UTF8, "application/json");

                HttpClient httpClient = new HttpClient();

                try
                {
                    var response = await httpClient.PostAsync(laURL + "APITienda/Cliente/Login", jsonContent);

                    if (response.IsSuccessStatusCode)
                    {
                        var responseContent = await response.Content.ReadAsStringAsync();

                        ResLogin res = new ResLogin();
                        res = JsonConvert.DeserializeObject<ResLogin>(responseContent);

                        if (res.resultado)
                        {
                            //Creo la sesion

                            UserSesion.idCliente = res.IdCliente;
                            UserSesion.nombre = res.nombre;
                            UserSesion.apellidos = res.apellido;
                            UserSesion.correoElectronico = model.correoElectronico;


                            return RedirectToAction("Home", "Index");
                        }
                        else
                        {

                            ModelState.AddModelError("", "Correo o contraseña invalido.");

                        }
                    }
                    else
                    {
                        RedirectToAction("Error_One", "CommonViews");
                    }

                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "Correo o contraseña invalido.");
                }

            }
            return View(model);
        }

        [HttpGet]
        public ActionResult logout()
        {
            UserSesion.cerrarSesion();
            return RedirectToAction("Login", "Usuario");
        }
    }
}

