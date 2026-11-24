using Microsoft.AspNetCore.Mvc;
using Proyecto_2_MVC.Models;
using Proyecto_2_MVC.Servicios_API;

namespace Proyecto_2_MVC.Controllers
{
    public class RegistroController : Controller
    {
        private readonly C_API _api;
         public RegistroController(C_API aPI) 
         {
            _api = aPI;

         }
        [HttpGet]
        // GET: RegistroController
        public IActionResult Index()
        {
            return View();
        }

        
        // POST: RegistroController/Create
        [HttpPost]
        public async Task<IActionResult> Index(Registro_M registro_M)
        {
            if (!ModelState.IsValid)
            {
                return View(registro_M);

            }

            var respuesta = await _api.Registro(registro_M);
            if (respuesta == null)
            {
                ViewBag.Error = "No fue posible completar la operación, verique la información";
                return View(registro_M);
            }

            TempData["Mensaje"] = respuesta.Mensaje;

            return RedirectToAction("Index", "InicioSesion");
        }


    }
}
