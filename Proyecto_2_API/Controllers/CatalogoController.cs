using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Proyecto_2_API.Modelos;
using Proyecto_2_API.DB;

namespace Proyecto_2_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CatalogoController : ControllerBase
    {
        private readonly conexion_DB _context;

        public CatalogoController(conexion_DB context)
        {
            _context = context;
        }


        [HttpGet("Estados")]
        public async Task<IActionResult> Consultar_Estados()
        {
            var estados = await _context.Estados
                .Select(e => new
                {
                    e.Id,
                    e.Nombre
                })
                .ToListAsync();

            return Ok(estados);
        }

        [HttpGet("Prioridades")]
        public async Task<IActionResult> Consultar_Prioridades()
        {
            var prioridades = await _context.Prioridades
                .Select(p => new
                {
                    p.Id,
                    p.Nombre
                })
                .ToListAsync();

            return Ok(prioridades);
        }

        [HttpGet("Roles")]
        public async Task<IActionResult> Consultar_Roles()
        {
            var roles = await _context.Roles
                .Select(r => new
                {
                    r.Id,
                    r.Nombre
                })
                .ToListAsync();

            return Ok(roles);
        }


    }

}

