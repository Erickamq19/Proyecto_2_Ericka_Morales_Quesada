using Microsoft.AspNetCore.Mvc;
using Proyecto_2_MVC.Models;
using Proyecto_2_MVC.Servicios_API;
using System.Threading.Tasks;

namespace Proyecto_2_MVC.Controllers
{
    public class UsuarioController : Controller
    {
        private readonly C_API _api;
        public UsuarioController(C_API api)
        {
            _api = api;
        }
        //------------------------------------------------------------
        //MOSTRAR CRUD
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            string? token = HttpContext.Session.GetString("Token");
            if (string.IsNullOrEmpty(token))
            {
                return RedirectToAction("Index", "InicioSesion");
            }

            _api.Agregar_T(token);
            var modelo = new Index_Usuario();

            modelo.Proyectos = await _api.Consultar_P() ?? new();

            modelo.Tareas = await _api.Consultar_T() ?? new ();

            modelo.Estados = await _api.Consultar_Estados() ?? new ();

            modelo.Prioridades = await _api.Consultar_Prioridades() ?? new ();

            return View(modelo);
        }


        [HttpGet]
        public async Task<IActionResult> Consultar_T(int id)
        {
            string? token = HttpContext.Session.GetString("Token");
            if (string.IsNullOrEmpty(token))
            {
                return Unauthorized(new { success = false, mensaje = "La sesión a expirado" });
            }

            _api.Agregar_T(token);
            var tareas = await _api.Consultar_T_ID(id);
            if (tareas == null)
            {
                return NotFound();
            }
            return Json(tareas);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Crear_T(Tarea_M tarea_M)
        {
            string? token = HttpContext.Session.GetString("Token");
            if (string.IsNullOrEmpty(token))
            {
                return Unauthorized(new { success = false, mensaje = "La sesión a expirado" });
            }
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            _api.Agregar_T(token);
            bool tareas = await _api.Crear_T(tarea_M);
            if (!tareas)
            {
                return BadRequest("No se pudo completar el proceso de registro de la tarea");
            }
            return Ok(new { mensaje = "La tarea se registró correctamente" });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Actu_T(Tarea_M tarea_M, int id)
        {
            string? token = HttpContext.Session.GetString("Token");
            if (string.IsNullOrEmpty(token))
            {
                return Unauthorized(new { success = false, mensaje = "La sesión a expirado" });
            }
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            _api.Agregar_T(token);
            bool tareas = await _api.Actu_T(id, tarea_M);
            if (!tareas)
            {
                return BadRequest("No se pudo completar el proceso de actualización de la tarea");
            }
            return Ok(new { mensaje = "La tarea se actualizó correctamente" });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Eliminar_T(int id)
        {
            string? token = HttpContext.Session.GetString("Token");
            if (string.IsNullOrEmpty(token))
            {
                return Unauthorized(new { success = false, mensaje = "La sesión a expirado" });
            }
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            _api.Agregar_T(token);
            bool tareas = await _api.Eliminar_T(id);
            if (!tareas)
            {
                return BadRequest("No se pudo completar el proceso de eliminación de la tarea");
            }
            return Ok(new { mensaje = "La tarea se eliminó correctamente" });
        }
        [HttpGet]
        public async Task<IActionResult> Consultar_P(int id)
        {
            string? token = HttpContext.Session.GetString("Token");

            if (string.IsNullOrEmpty(token))
                return Unauthorized();

            _api.Agregar_T(token);

            var participantes = await _api.Consultar_P(id);

            return Json(participantes ?? new List<Usuario_M>());
        }
    }
}
