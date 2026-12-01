using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Proyecto_2_API.DB;
using Proyecto_2_API.Interfaces;
using Proyecto_2_API.Modelos;
using System.Security.Claims;

namespace Proyecto_2_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Usuario")]
    public class UController : ControllerBase
    {
        private readonly conexion_DB _context;
        private readonly Interface_U _U;
        public UController(conexion_DB context, Interface_U u)
        {
            _context = context;
            _U = u;
        }

        [HttpPost]
        public async Task<IActionResult> Registrar_Usuarios([FromBody] Registro_U registro_U)
        {
            var resultado = await _U.RegistroAsync(registro_U);
            if (!resultado.Exito)
            {
                return BadRequest(new { mensaje = resultado.Mensaje });

            }

            return Ok(new { mensaje = resultado.Mensaje });
        }


        [HttpGet]
        public async Task<IActionResult> Consultar_P(int id)
        {
            var proyecto = await _context.Proyectos
                .FirstOrDefaultAsync(p => p.Id == id && p.Activo);

            if (proyecto == null)
                return NotFound(new { mensaje = "Proyecto no encontrado." });

            int idUsuario = int.Parse(
                User.FindFirstValue(ClaimTypes.NameIdentifier)!
            );

            bool tieneTarea = await _context.Tareas.AnyAsync(t =>
            t.IdProyecto == id &&
            t.IdUsuarioAsignado == idUsuario
            );

            if (proyecto.IdUsuarioCreador != idUsuario &&
                proyecto.IdResponsable != idUsuario &&
                !tieneTarea)
            {
                return Forbid();
            }

            var par = await _context.Usuarios
            .Where(u => u.Activo)
            .Select(u => new
            {
                u.Id,
                u.Nombre,
                u.Email,
                u.Activo
            })
            .OrderBy(u => u.Nombre)
            .ToListAsync();

            return Ok(par);
        }

    }
}
