using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using Proyecto_2_API.DB;
using Proyecto_2_API.Modelos;

namespace Proyecto_2_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class DashController : ControllerBase
    {

        private readonly conexion_DB _context;
        public DashController(conexion_DB context)
        {
            _context = context;
        }

        private int Obtener_Usuario()
        {
            return int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        }

        private bool Verif_Rol()
        {
            return User.IsInRole("Administrador");

        }


        //Consultar Dash
        [HttpGet]
        public async Task<IActionResult> DashBoard()
        {
            int idusuario = Obtener_Usuario();
            var proyectos = _context.Proyectos.Where(l => l.Activo);
            var tareas = _context.Tareas.AsQueryable();
            if (!Verif_Rol())
            {
                proyectos = proyectos.Where(l => l.IdUsuarioCreador == idusuario || l.IdResponsable == idusuario);

                tareas = tareas.Where(l => l.IdUsuarioAsignado == idusuario || l.IdUsuarioCreador == idusuario || _context.Proyectos.Any(h => h.Id == l.IdProyecto
                && h.Activo && (h.IdUsuarioCreador == idusuario || h.IdResponsable == idusuario)));

            }

            int proyectos_activos = await proyectos.CountAsync();
            var estados_tarea = await tareas.GroupBy(i => i.IdEstado).Select(k => new { IdEstado = k.Key, cantidad = k.Count() }).ToListAsync();
            var estado = await _context.Estados.Select(e => new { e.Id, e.Nombre }).ToListAsync();
            var cantidad_estados = estado.Select(j => new { Estado = j.Nombre, Cantidad = 
                estados_tarea.Where(d => d.IdEstado == j.Id).Select(d => d.cantidad).FirstOrDefault() }).ToList();
            int tareas_asig = await tareas.CountAsync(m => m.IdUsuarioAsignado == idusuario);

            return Ok(new
            {
                Proyectos_Act = proyectos_activos,
                Tareas_estado = cantidad_estados,
                Tareas_asign = tareas_asig,
            });
        }
    }
}
