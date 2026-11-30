
using AlertaEscolar.Api.Data;
using AlertaEscolar.Shared.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.RateLimiting;
using System.Net.Mail;
using System.Data;

namespace AlertaEscolar.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsuariosController : ControllerBase
    {
        private readonly AlertaEscolarPostgreSqlDbContext _context;
        private readonly IConfiguration _configuration;
        private readonly PasswordHasher<Usuario> _passwordHasher = new();

        public UsuariosController(
            AlertaEscolarPostgreSqlDbContext context,
            IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        // VERIFICAR ADMINISTRADOR ACTIVO
        private async Task<bool> EsAdministradorActivoAsync()
        {
            string? identificador =
                User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!int.TryParse(identificador, out int usuarioId) ||
                usuarioId <= 0)
            {
                return false;
            }

            return await _context.Usuarios.AnyAsync(u =>
                u.Id == usuarioId &&
                u.Activo &&
                u.Rol == "Administrador");
        }

        // CONSULTAR TODOS LOS USUARIOS
        [Authorize(Roles = "Administrador")]
        [HttpGet]
        public async Task<IActionResult> ObtenerUsuarios()
        {
            if (!await EsAdministradorActivoAsync())
            {
                return Forbid();
            }

            var usuarios = await _context.Usuarios
                .AsNoTracking()
                .OrderBy(u => u.Id)
                .Select(u => new
                {
                    u.Id,
                    u.Nombre,
                    u.Correo,
                    u.Rol,
                    u.Activo
                })
                .ToListAsync();

            return Ok(usuarios);
        }

        // REGISTRAR UN USUARIO
        [Authorize(Roles = "Administrador")]
        [HttpPost("registrar")]
        public async Task<IActionResult> Registrar(
            [FromBody] RegistrarUsuarioRequest solicitud)
        {
            if (!await EsAdministradorActivoAsync())
            {
                return Forbid();
            }

            if (solicitud == null ||
                string.IsNullOrWhiteSpace(solicitud.Nombre) ||
                string.IsNullOrWhiteSpace(solicitud.Correo) ||
                string.IsNullOrWhiteSpace(solicitud.Password) ||
                solicitud.Password.Length < 12 ||
                solicitud.Password.Length > 256)
            {
                return BadRequest(
                    "Nombre, correo y contraseña son obligatorios. " +
                    "La contraseña debe tener entre 12 y 256 caracteres.");
            }

            string nombre = solicitud.Nombre.Trim();

            string correo = solicitud.Correo
                .Trim()
                .ToLowerInvariant();

            if (nombre.Length > 150 ||
                correo.Length > 254 ||
                !MailAddress.TryCreate(correo, out var direccion) ||
                direccion.Address != correo)
            {
                return BadRequest(
                    "El nombre o el correo electrónico no son válidos.");
            }

            bool existe = await _context.Usuarios
                .AnyAsync(u => u.Correo == correo);

            if (existe)
            {
                return Conflict("El correo ya está registrado.");
            }

            var usuario = new Usuario
            {
                Nombre = nombre,
                Correo = correo,
                Rol = "Encargado de Convivencia Escolar",
                Activo = true
            };

            usuario.PasswordHash =
                _passwordHasher.HashPassword(
                    usuario,
                    solicitud.Password);

            _context.Usuarios.Add(usuario);

            await _context.SaveChangesAsync();

            return StatusCode(201, new
            {
                usuario.Id,
                usuario.Nombre,
                usuario.Correo,
                usuario.Rol
            });
        }

        // ELIMINACION LOGICA DE UN USUARIO
        [Authorize(Roles = "Administrador")]
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> EliminarUsuario(int id)
        {
            if (id <= 0)
            {
                return BadRequest(
                    "El identificador del usuario no es válido.");
            }

            // OBTENER IDENTIDAD DEL ADMINISTRADOR
            string? identificador =
                User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!int.TryParse(
                    identificador, out int administradorId))
            {
                return Unauthorized();
            }

            // IMPEDIR LA ELIMINACION DE LA PROPIA CUENTA
            if (id == administradorId)
            {
                return BadRequest(
                    "No puede eliminar su propia cuenta.");
            }

            try
            {
                // PROTEGER OPERACIONES SIMULTANEAS
                await using var transaccion =
                    await _context.Database.BeginTransactionAsync(
                        IsolationLevel.Serializable);

                // VERIFICAR ADMINISTRADOR ACTIVO
                if (!await EsAdministradorActivoAsync())
                {
                    return Forbid();
                }

                // BUSCAR USUARIO SELECCIONADO
                var usuario = await _context.Usuarios
                    .FirstOrDefaultAsync(u => u.Id == id);

                if (usuario == null)
                {
                    return NotFound(
                        "El usuario seleccionado no existe.");
                }

                // VERIFICAR ESTADO ACTUAL
                if (!usuario.Activo)
                {
                    return Conflict(
                        "El usuario ya se encuentra inactivo.");
                }

                // PROTEGER AL ULTIMO ADMINISTRADOR ACTIVO
                if (usuario.Rol == "Administrador")
                {
                    int administradoresActivos =
                        await _context.Usuarios.CountAsync(u =>
                            u.Activo &&
                            u.Rol == "Administrador");

                    if (administradoresActivos <= 1)
                    {
                        return Conflict(
                            "No puede eliminar al último " +
                            "administrador activo.");
                    }
                }

                // DESACTIVAR SIN BORRAR EL REGISTRO
                usuario.Activo = false;

                await _context.SaveChangesAsync();

                await transaccion.CommitAsync();

                return Ok(new
                {
                    Mensaje = "Usuario eliminado correctamente.",
                    usuario.Id,
                    usuario.Nombre,
                    usuario.Activo
                });
            }
            catch (Exception ex) when (
                ex is Npgsql.PostgresException
                {
                    SqlState: "40001"
                } ||
                ex is DbUpdateException
                {
                    InnerException: Npgsql.PostgresException
                    {
                        SqlState: "40001"
                    }
                })
            {
                return Conflict(
                    "Se produjo una modificación simultánea. " +
                    "Actualice el listado e inténtelo nuevamente.");
            }
        }

        // INICIAR SESION Y GENERAR TOKEN JWT
        [AllowAnonymous]
        [EnableRateLimiting("login")]
        [HttpPost("login")]
        public async Task<IActionResult> Login(
            [FromBody] LoginUsuarioRequest solicitud)
        {
            if (solicitud == null ||
                string.IsNullOrWhiteSpace(solicitud.Correo) ||
                string.IsNullOrWhiteSpace(solicitud.Password))
            {
                return BadRequest(
                    "Correo y contraseña son obligatorios.");
            }

            string correo = solicitud.Correo
                .Trim()
                .ToLowerInvariant();

            if (correo.Length > 254 ||
                solicitud.Password.Length > 256)
            {
                return Unauthorized(
                    "Correo o contraseña incorrectos.");
            }

            var usuario = await _context.Usuarios
                .FirstOrDefaultAsync(u => u.Correo == correo);

            if (usuario == null || !usuario.Activo)
            {
                return Unauthorized(
                    "Correo o contraseña incorrectos.");
            }

            var resultado =
                _passwordHasher.VerifyHashedPassword(
                    usuario,
                    usuario.PasswordHash,
                    solicitud.Password);

            if (resultado == PasswordVerificationResult.Failed)
            {
                return Unauthorized(
                    "Correo o contraseña incorrectos.");
            }

            // ACTUALIZAR HASH SI ES NECESARIO
            if (resultado ==
                PasswordVerificationResult.SuccessRehashNeeded)
            {
                usuario.PasswordHash =
                    _passwordHasher.HashPassword(
                        usuario,
                        solicitud.Password);

                await _context.SaveChangesAsync();
            }

            // OBTENER CONFIGURACION JWT
            string jwtKey = _configuration["Jwt:Key"]
                ?? throw new InvalidOperationException(
                    "No se encontro la clave JWT.");

            string jwtIssuer = _configuration["Jwt:Issuer"]
                ?? throw new InvalidOperationException(
                    "No se encontro el emisor JWT.");

            string jwtAudience = _configuration["Jwt:Audience"]
                ?? throw new InvalidOperationException(
                    "No se encontro la audiencia JWT.");

            // CREAR IDENTIDAD DEL USUARIO
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier,
                    usuario.Id.ToString()),

                new Claim(ClaimTypes.Name,
                    usuario.Nombre),

                new Claim(ClaimTypes.Email,
                    usuario.Correo),

                new Claim(ClaimTypes.Role,
                    usuario.Rol)
            };

            // FIRMAR EL TOKEN
            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(jwtKey));

            var credentials = new SigningCredentials(
                key,
                SecurityAlgorithms.HmacSha256);

            // GENERAR TOKEN CON DURACION DE 1 HORA
            var token = new JwtSecurityToken(
                issuer: jwtIssuer,
                audience: jwtAudience,
                claims: claims,
                expires: DateTime.UtcNow.AddHours(1),
                signingCredentials: credentials
            );

            string tokenGenerado =
                new JwtSecurityTokenHandler()
                    .WriteToken(token);

            return Ok(new
            {
                Mensaje = "Inicio de sesion exitoso.",
                Token = tokenGenerado,
                ExpiraEnMinutos = 60,
                usuario.Id,
                usuario.Nombre,
                usuario.Correo,
                usuario.Rol
            });
        }
    }

    // DATOS PARA REGISTRAR USUARIOS
    public class RegistrarUsuarioRequest
    {
        public string Nombre { get; set; } = string.Empty;
        public string Correo { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }

    // DATOS PARA INICIAR SESION
    public class LoginUsuarioRequest
    {
        public string Correo { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
}