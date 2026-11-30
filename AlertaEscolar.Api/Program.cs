
using AlertaEscolar.Api.Data;
using AlertaEscolar.Shared.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.AspNetCore.RateLimiting;
using System.Threading.RateLimiting;
using System.Security.Claims;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// CONFIGURACION DE BASE DE DATOS POSTGRESQL - NEON
var conexionPostgreSQL =
    builder.Configuration.GetConnectionString("ConexionPostgreSQL");

if (string.IsNullOrWhiteSpace(conexionPostgreSQL))
{
    throw new InvalidOperationException(
        "Debes configurar la cadena ConexionPostgreSQL.");
}

builder.Services.AddDbContext<AlertaEscolarPostgreSqlDbContext>(
    options => options.UseNpgsql(conexionPostgreSQL));

// CONFIGURACION JWT
var jwtKey = builder.Configuration["Jwt:Key"];
var jwtIssuer = builder.Configuration["Jwt:Issuer"];
var jwtAudience = builder.Configuration["Jwt:Audience"];

if (string.IsNullOrWhiteSpace(jwtKey) ||
    Encoding.UTF8.GetByteCount(jwtKey) < 32)
{
    throw new InvalidOperationException(
        "Configura Jwt:Key con una clave de al menos 32 bytes.");
}

if (string.IsNullOrWhiteSpace(jwtIssuer) ||
    string.IsNullOrWhiteSpace(jwtAudience))
{
    throw new InvalidOperationException(
        "Debes configurar Jwt:Issuer y Jwt:Audience.");
}

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters =
            new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,

                ValidIssuer = jwtIssuer,
                ValidAudience = jwtAudience,

                IssuerSigningKey = new SymmetricSecurityKey(
                    Encoding.UTF8.GetBytes(jwtKey)),

                ClockSkew = TimeSpan.FromMinutes(1)
            };

        // VERIFICAR QUE EL USUARIO CONTINUA ACTIVO
        options.Events = new JwtBearerEvents
        {
            OnTokenValidated = async contexto =>
            {
                // OBTENER IDENTIDAD DEL TOKEN
                string? identificador = contexto.Principal?
                    .FindFirstValue(ClaimTypes.NameIdentifier);

                string? rolToken = contexto.Principal?
                    .FindFirstValue(ClaimTypes.Role);

                // VALIDAR IDENTIDAD Y ROL
                if (!int.TryParse(
                        identificador, out int usuarioId) ||
                    usuarioId <= 0 ||
                    string.IsNullOrWhiteSpace(rolToken))
                {
                    contexto.Fail(
                        "La identidad del usuario no es válida.");

                    return;
                }

                // OBTENER CONTEXTO DE POSTGRESQL
                var dbContext = contexto.HttpContext
                    .RequestServices
                    .GetRequiredService<
                        AlertaEscolarPostgreSqlDbContext>();

                try
                {
                    // COMPROBAR ESTADO Y ROL ACTUAL
                    bool usuarioAutorizado =
                        await dbContext.Usuarios
                            .AsNoTracking()
                            .AnyAsync(
                                u => u.Id == usuarioId &&
                                     u.Activo &&
                                     u.Rol == rolToken,
                                contexto.HttpContext.RequestAborted);

                    if (!usuarioAutorizado)
                    {
                        contexto.Fail(
                            "El usuario está inactivo, no existe " +
                            "o sus permisos han cambiado.");
                    }
                }
                catch (OperationCanceledException)
                    when (contexto.HttpContext
                        .RequestAborted.IsCancellationRequested)
                {
                    contexto.Fail(
                        "La solicitud fue cancelada.");
                }
                catch (Exception ex)
                {
                    // REGISTRAR ERROR SIN EXPONERLO AL CLIENTE
                    var logger = contexto.HttpContext
                        .RequestServices
                        .GetRequiredService<ILoggerFactory>()
                        .CreateLogger("ValidacionJWT");

                    logger.LogError(
                        ex,
                        "No se pudo verificar el estado del usuario.");

                    // DENEGAR ACCESO SI NO SE PUEDE VALIDAR
                    contexto.Fail(
                        "No se pudo validar la sesión.");
                }
            }
        };
    });

// SERVICIOS DE LA API
builder.Services.AddControllers();
builder.Services.AddOpenApi();

builder.Services.AddAuthorization();

// LIMITAR INTENTOS DE INICIO DE SESION
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode =
        StatusCodes.Status429TooManyRequests;

    options.AddFixedWindowLimiter("login", limiter =>
    {
        limiter.PermitLimit = 10;
        limiter.Window = TimeSpan.FromMinutes(1);
        limiter.QueueLimit = 0;
        limiter.AutoReplenishment = true;
    });
});

var app = builder.Build();

// CREAR ADMINISTRADOR DE DESARROLLO
if (app.Environment.IsDevelopment())
{
    string? adminNombre = app.Configuration["Admin:Nombre"];
    string? adminCorreo = app.Configuration["Admin:Correo"];
    string? adminPassword = app.Configuration["Admin:Password"];

    if (!string.IsNullOrWhiteSpace(adminNombre) &&
        !string.IsNullOrWhiteSpace(adminCorreo) &&
        !string.IsNullOrWhiteSpace(adminPassword) &&
        adminPassword.Length >= 12)
    {
        using var scope = app.Services.CreateScope();

        var context = scope.ServiceProvider
            .GetRequiredService<AlertaEscolarPostgreSqlDbContext>();

        adminCorreo = adminCorreo.Trim().ToLowerInvariant();

        var usuarioExistente = await context.Usuarios
            .FirstOrDefaultAsync(u => u.Correo == adminCorreo);

        if (usuarioExistente == null)
        {
            var administrador = new Usuario
            {
                Nombre = adminNombre.Trim(),
                Correo = adminCorreo,
                Rol = "Administrador",
                Activo = true
            };

            var passwordHasher = new PasswordHasher<Usuario>();

            administrador.PasswordHash =
                passwordHasher.HashPassword(
                    administrador,
                    adminPassword);

            context.Usuarios.Add(administrador);

            await context.SaveChangesAsync();

            app.Logger.LogInformation(
                "Administrador de desarrollo creado correctamente.");
        }
        else if (usuarioExistente.Rol == "Administrador" &&
                 usuarioExistente.Activo)
        {
            app.Logger.LogInformation(
                "La cuenta de administrador ya existe.");
        }
        else
        {
            app.Logger.LogWarning(
                "El correo configurado pertenece a una cuenta " +
                "que no es un administrador activo.");
        }
    }
    else
    {
        app.Logger.LogWarning(
            "Configuracion del administrador de desarrollo " +
            "ausente o incompleta.");
    }
}

// CONFIGURACION HTTP
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// REDIRECCION HTTPS EN DESARROLLO
// En produccion, Render administra HTTPS.
if (app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}

// CONFIGURACION DE RUTAS
app.UseRouting();

// PROTECCION DE INICIO DE SESION
app.UseRateLimiter();

// AUTENTICACION ANTES DE AUTORIZACION
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();