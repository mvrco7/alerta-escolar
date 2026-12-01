
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AlertaEscolar.Api.Data;
using AlertaEscolar.Shared.Models;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace AlertaEscolar.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class CasosController : ControllerBase
    {
        private readonly AlertaEscolarPostgreSqlDbContext _context;

        public CasosController(
            AlertaEscolarPostgreSqlDbContext context)
        {
            _context = context;
        }

        // OBTENER EL USUARIO AUTENTICADO
        private async Task<int?> ObtenerUsuarioAutenticadoAsync()
        {
            string? identificador =
                User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!int.TryParse(identificador, out int usuarioId) ||
                usuarioId <= 0)
            {
                return null;
            }

            bool usuarioActivo = await _context.Usuarios
                .AnyAsync(u => u.Id == usuarioId && u.Activo);

            return usuarioActivo ? usuarioId : null;
        }

        // CONSULTAR TODOS LOS CASOS
        [HttpGet]
        public async Task<ActionResult<List<Caso>>> ObtenerCasos()
        {
            if (await ObtenerUsuarioAutenticadoAsync() == null)
            {
                return Forbid();
            }

            var casos = await _context.Casos
                .AsNoTracking()
                .ToListAsync();

            return Ok(casos);
        }

        // CONSULTAR UN CASO POR ID
        [HttpGet("{id}")]
        public async Task<ActionResult<Caso>> ObtenerCaso(int id)
        {
            if (await ObtenerUsuarioAutenticadoAsync() == null)
            {
                return Forbid();
            }

            var caso = await _context.Casos.FindAsync(id);

            if (caso == null)
            {
                return NotFound("Caso no encontrado.");
            }

            return Ok(caso);
        }

        // REGISTRAR UN NUEVO CASO
        [HttpPost]
        public async Task<ActionResult<Caso>> RegistrarCaso(
            Caso nuevoCaso)
        {
            int? usuarioId =
                await ObtenerUsuarioAutenticadoAsync();

            if (usuarioId == null)
            {
                return Forbid();
            }

            // VALIDAR CAMPOS OBLIGATORIOS
            if (string.IsNullOrWhiteSpace(nuevoCaso.Titulo) ||
                string.IsNullOrWhiteSpace(nuevoCaso.NombreEstudiante) ||
                string.IsNullOrWhiteSpace(nuevoCaso.PrimerApellidoEstudiante) ||
                string.IsNullOrWhiteSpace(nuevoCaso.Descripcion))
            {
                return BadRequest(
                    "El título, el nombre del estudiante, " +
                    "el primer apellido y la descripción " +
                    "son obligatorios.");
            }

            // NORMALIZAR LOS DATOS INGRESADOS
            nuevoCaso.Titulo =
                nuevoCaso.Titulo.Trim();

            nuevoCaso.NombreEstudiante =
                nuevoCaso.NombreEstudiante.Trim();

            nuevoCaso.PrimerApellidoEstudiante =
                nuevoCaso.PrimerApellidoEstudiante.Trim();

            nuevoCaso.SegundoApellidoEstudiante =
                nuevoCaso.SegundoApellidoEstudiante?.Trim()
                ?? string.Empty;

            nuevoCaso.Descripcion =
                nuevoCaso.Descripcion.Trim();

            // VALIDAR LONGITUD DE TITULO Y DESCRIPCION
            if (nuevoCaso.Titulo.Length > 150 ||
                nuevoCaso.Descripcion.Length > 2000)
            {
                return BadRequest(
                    "El título admite hasta 150 caracteres y " +
                    "la descripción hasta 2000 caracteres.");
            }

            // VALIDAR LONGITUD DE LOS DATOS DEL ESTUDIANTE
            if (nuevoCaso.NombreEstudiante.Length > 100 ||
                nuevoCaso.PrimerApellidoEstudiante.Length > 100 ||
                nuevoCaso.SegundoApellidoEstudiante.Length > 100)
            {
                return BadRequest(
                    "El nombre y cada apellido del estudiante " +
                    "admiten hasta 100 caracteres.");
            }

            nuevoCaso.Id = 0;
            nuevoCaso.FechaRegistro = DateTime.UtcNow;
            nuevoCaso.Estado = "Pendiente";

            // IDENTIFICAR AL RESPONSABLE MEDIANTE JWT
            nuevoCaso.UsuarioResponsableId = usuarioId.Value;

            _context.Casos.Add(nuevoCaso);

            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(ObtenerCaso),
                new { id = nuevoCaso.Id },
                nuevoCaso);
        }

        // ACTUALIZAR EL ESTADO DE UN CASO
        [HttpPut("{id}/estado")]
        public async Task<IActionResult> ActualizarEstado(
            int id,
            [FromBody] ActualizarEstadoRequest solicitud)
        {
            int? usuarioId =
                await ObtenerUsuarioAutenticadoAsync();

            if (usuarioId == null)
            {
                return Forbid();
            }

            var caso = await _context.Casos.FindAsync(id);

            if (caso == null)
            {
                return NotFound("Caso no encontrado.");
            }

            string[] estadosPermitidos =
            {
                "Pendiente",
                "En seguimiento",
                "Cerrado"
            };

            if (solicitud == null ||
                string.IsNullOrWhiteSpace(solicitud.Estado) ||
                !estadosPermitidos.Contains(solicitud.Estado))
            {
                return BadRequest(
                    "Estado no válido. Utilice Pendiente, " +
                    "En seguimiento o Cerrado.");
            }

            if (caso.Estado == solicitud.Estado)
            {
                return Ok(caso);
            }

            string estadoAnterior = caso.Estado;

            caso.Estado = solicitud.Estado;

            // REGISTRAR AL USUARIO QUE REALIZA LA ACCION
            var historial = new HistorialCaso
            {
                CasoId = caso.Id,
                UsuarioId = usuarioId.Value,
                Fecha = DateTime.UtcNow,
                DescripcionAccion =
                    $"Cambio de estado: {estadoAnterior} a {solicitud.Estado}",
                Estado = solicitud.Estado
            };

            _context.HistorialCasos.Add(historial);

            await _context.SaveChangesAsync();

            return Ok(caso);
        }

        // CONSULTAR EL HISTORIAL DE UN CASO
        [HttpGet("{id}/historial")]
        public async Task<ActionResult<List<HistorialCaso>>>
            ObtenerHistorial(int id)
        {
            if (await ObtenerUsuarioAutenticadoAsync() == null)
            {
                return Forbid();
            }

            var caso = await _context.Casos.FindAsync(id);

            if (caso == null)
            {
                return NotFound("Caso no encontrado.");
            }

            var historial = await _context.HistorialCasos
                .AsNoTracking()
                .Where(h => h.CasoId == id)
                .OrderBy(h => h.Fecha)
                .ToListAsync();

            return Ok(historial);
        }

        // CONSULTAR EL HISTORIAL GENERAL
        [HttpGet("historial")]
        public async Task<ActionResult<List<HistorialCaso>>>
            ObtenerHistorialGeneral()
        {
            if (await ObtenerUsuarioAutenticadoAsync() == null)
            {
                return Forbid();
            }

            var historial = await _context.HistorialCasos
                .AsNoTracking()
                .OrderByDescending(h => h.Fecha)
                .ToListAsync();

            return Ok(historial);
        }

        // MODELO PARA ACTUALIZAR ESTADOS
        public class ActualizarEstadoRequest
        {
            public string Estado { get; set; } = string.Empty;
        }
    }
}
