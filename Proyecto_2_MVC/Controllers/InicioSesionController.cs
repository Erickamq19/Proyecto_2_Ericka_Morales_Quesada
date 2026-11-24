using Microsoft.AspNetCore.Mvc;
using Proyecto_2_MVC.Models;
using Proyecto_2_MVC.Servicios_API;
using System.Net.Http.Json;

namespace Proyecto_2_MVC.Controllers
{
    public class InicioSesionController : Controller
    {
        private readonly C_API c_API;
        public InicioSesionController(C_API api)
        {
            c_API = api;

        }
        [HttpGet]
        // GET: InicioSesionController
        public IActionResult Index()
        {
            return View();
        }


        // POST: InicioSesionController/Create
        [HttpPost]
        public async Task<IActionResult> Index(Inicio_Sesion_M inicio_Sesion_M)
        {
            if (!ModelState.IsValid)
            {
                return View(inicio_Sesion_M);

            }

            var respuesta = await c_API.Inicio_sesion(inicio_Sesion_M);
            if (respuesta == null) 
            {
                ViewBag.Error = "El correo o contraseña son incorrectos";
                return View(inicio_Sesion_M);
            }

            HttpContext.Session.SetString("Token", respuesta.Token);
            HttpContext.Session.SetString("Mensaje", respuesta.Mensaje);

            return RedirectToAction("Index", "Home");
        }

        
    }
}
