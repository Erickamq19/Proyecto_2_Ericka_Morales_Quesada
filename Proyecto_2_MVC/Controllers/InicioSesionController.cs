using Microsoft.AspNetCore.Mvc;
using Proyecto_2_MVC.Models;
using Proyecto_2_MVC.Servicios_API;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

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

            HttpContext.Session.SetString("Mensaje", respuesta.Mensaje);
            var handler = new JwtSecurityTokenHandler();
            var token = respuesta.Token;
            var jwt = handler.ReadJwtToken(token);
            var nombre = jwt.Claims.FirstOrDefault(l => l.Type == ClaimTypes.Name)?.Value;
            var rol = jwt.Claims.FirstOrDefault(f => f.Type == ClaimTypes.Role)?.Value;
            HttpContext.Session.SetString("Token", token);
            HttpContext.Session.SetString("Nombre_Usuario", nombre ?? "");
            HttpContext.Session.SetString("Rol_Usuario", rol ?? "");
            if (rol == "Administrador")
            {
                return RedirectToAction("Index", "Admin");
                
            }else if (rol == "Usuario")
            {
                return RedirectToAction("Index", "Usuario");
            }


                return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Log_out()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "InicioSesion");
        }




    }
}
