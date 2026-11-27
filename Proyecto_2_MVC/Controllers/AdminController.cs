using Microsoft.AspNetCore.Mvc;
using Proyecto_2_MVC.Models;
using Proyecto_2_MVC.Servicios_API;
using System.Threading.Tasks;

namespace Proyecto_2_MVC.Controllers
{
    public class AdminController : Controller
    {
        private readonly C_API _api;
        public AdminController(C_API api) 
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
            var modelo = new Index_Admin();

            modelo.Proyectos = await _api.Consultar_P() ?? new List<Proyecto_M>();

            modelo.Tareas = await _api.Consultar_T() ?? new List<Tarea_M>();

            modelo.Usuarios = await _api.Consultar_U() ?? new List<Usuario_M>();

            modelo.Estados = await _api.Consultar_Estados() ?? new List<Catalogo_M>();

            modelo.Prioridades = await _api.Consultar_Prioridades() ?? new List<Catalogo_M>();

            modelo.Roles = await _api.Consultar_Roles() ?? new List<Catalogo_M>();



            modelo.Dashboard = await _api.Consultar_D();
            if (modelo.Dashboard == null) 
            {
                ViewBag.Error = "No es posibla cargar el dashboard";
            }
            return View(modelo);
        }
        //---------------------------------------------------------------
        //CRUD DE PROYECTOS
        [HttpGet]
        public async Task<IActionResult> Proyectos()
        {
            string? token = HttpContext.Session.GetString("Token");
            if (string.IsNullOrEmpty(token))
            {
                return Unauthorized(new {success = false, mensaje = "La sesión a expirado"});
            }

            _api.Agregar_T(token);
            var proyectos = await _api.Consultar_P();
            if (proyectos == null)
            {
                ViewBag.Error = "No es posibla cargar los proyectos";
                proyectos = new List<Proyecto_M>();
            }
            return View(proyectos);
        }
        
        [HttpGet]
        public async Task<IActionResult> Consultar_P(int id)
        {
            string? token = HttpContext.Session.GetString("Token");
            if (string.IsNullOrEmpty(token))
            {
                return Unauthorized(new { success = false, mensaje = "La sesión a expirado" });
            }

            _api.Agregar_T(token);
            var proyectos = await _api.Consultar_P_ID(id);
            if (proyectos == null)
            {
                return NotFound();
            }
            return Json(proyectos);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Crear_P(Proyecto_M proyecto_M)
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
            bool proyectos = await _api.Crear_P(proyecto_M);
            if (!proyectos)
            {
                return BadRequest("No se pudo completar el proceso de registro del proyecto");
            }
            return Ok(new {mensaje = "El proyecto se registró correctamente"});
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Actu_P(Proyecto_M proyecto_M, int id)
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
            bool proyectos = await _api.Actu_P(id, proyecto_M);
            if (!proyectos)
            {
                return BadRequest("No se pudo completar el proceso de actualización del proyecto");
            }
            return Ok(new { mensaje = "El proyecto se actualizó correctamente" });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Eliminar_P(int id)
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
            bool proyectos = await _api.Eliminar_P(id);
            if (!proyectos)
            {
                return BadRequest("No se pudo completar el proceso de eliminación del proyecto");
            }
            return Ok(new { mensaje = "El proyecto se eliminó correctamente" });
        }
        //---------------------------------------------------------------
        //CRUD DE TAREAS
        [HttpGet]
        public async Task<IActionResult> Tareas()
        {
            string? token = HttpContext.Session.GetString("Token");
            if (string.IsNullOrEmpty(token))
            {
                return RedirectToAction("Index", "InicioSesion");
            }

            _api.Agregar_T(token);
            var tareas = await _api.Consultar_T();
            if (tareas == null)
            {
                ViewBag.Error = "No es posibla cargar las tareas";
                tareas = new List<Tarea_M>();
            }
            return View(tareas);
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
        //----------------------------------------------------------------------------------------------------
        //CRUD USUARIOS
        [HttpGet]
        public async Task<IActionResult> Usuarios()
        {
            string? token = HttpContext.Session.GetString("Token");
            if (string.IsNullOrEmpty(token))
            {
                return Unauthorized(new { success = false, mensaje = "La sesión a expirado" });
            }

            _api.Agregar_T(token);
            var usuarios = await _api.Consultar_U();
            if (usuarios == null)
            {
                ViewBag.Error = "No es posibla cargar las tareas";
                usuarios = new List<Usuario_M>();
            }
            return View(usuarios);
        }

        [HttpGet]
        public async Task<IActionResult> Consultar_U(int id)
        {
            string? token = HttpContext.Session.GetString("Token");
            if (string.IsNullOrEmpty(token))
            {
                return Unauthorized(new { success = false, mensaje = "La sesión a expirado" });
            }

            _api.Agregar_T(token);
            var usuarios = await _api.Consultar_U_ID(id);
            if (usuarios == null)
            {
                return NotFound();
            }
            return Json(usuarios);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Crear_U(Registro_M registro_M)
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
            bool usuarios = await _api.Crear_U(registro_M);
            if (!usuarios)
            {
                return BadRequest("No se pudo completar el proceso de registro");
            }
            return Ok(new { mensaje = "El usuario se registró correctamente" });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Actu_U(Usuario_M usuario_M, int id)
        {
            string? token = HttpContext.Session.GetString("Token");
            if (string.IsNullOrEmpty(token))
            {
                return RedirectToAction("Index", "InicioSesion");
            }
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            _api.Agregar_T(token);
            bool usuarios = await _api.Actu_U(id, usuario_M);
            if (!usuarios)
            {
                return BadRequest("No se pudo completar el proceso de actualización del usuario");
            }
            return Ok(new { mensaje = "El usuario se actualizó correctamente" });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Eliminar_U(int id)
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
            bool usuarios = await _api.Eliminar_U(id);
            if (!usuarios)
            {
                return BadRequest("No se pudo completar el proceso de eliminación del usuario");
            }
            return Ok(new { mensaje = "El usuario se eliminó correctamente" });
        }
        //---------------------------------------------------------------------------------------------------

    }
}
