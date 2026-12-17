
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using SistemaLicencias.SHARED.DTOs;
using System.Security.Claims;
using System.Text.Json;

namespace SISFRONT.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AutenticacionController : ControllerBase
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ILogger<AutenticacionController> _logger;

        public AutenticacionController(
            IHttpClientFactory httpClientFactory,
            ILogger<AutenticacionController> logger)
        {
            _httpClientFactory = httpClientFactory;
            _logger = logger;
        }

        [AllowAnonymous]
        [HttpPost("IniciarSesion")]
        public async Task<IActionResult> IniciarSesion(
            [FromBody] LoginDTO model)
        {
            try
            {
                if (model == null ||
                    string.IsNullOrWhiteSpace(model.user) ||
                    string.IsNullOrWhiteSpace(model.pass))
                {
                    return BadRequest(new
                    {
                        exito = false,
                        mensaje = "Ingrese usuario y contraseña."
                    });
                }

                var httpClient =
                    _httpClientFactory.CreateClient("SISLICBACK");

                var url = "api/Sesiones/validate" +
                          $"?user={Uri.EscapeDataString(model.user)}" +
                          $"&pass={Uri.EscapeDataString(model.pass)}";

                using var response = await httpClient.PostAsync(url, null);

                if (!response.IsSuccessStatusCode)
                {
                    return Unauthorized(new
                    {
                        exito = false,
                        mensaje = "No se pudo autenticar al usuario."
                    });
                }

                var json = await response.Content.ReadAsStringAsync();

                var usuario = JsonSerializer.Deserialize<rsLogin>(
                    json,
                    new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });

                if (usuario?.id_usuario == null ||
                    string.IsNullOrWhiteSpace(usuario.nombre))
                {
                    return Unauthorized(new
                    {
                        exito = false,
                        mensaje = usuario?.mensaje ??
                                  "Las credenciales no son válidas."
                    });
                }

                var claims = new List<Claim>
                {
                    new Claim(
                        ClaimTypes.NameIdentifier,
                        usuario.id_usuario.ToString()),

                    new Claim(
                        ClaimTypes.Name,
                        usuario.nombre.Trim()),

                    new Claim(
                        "login",
                        usuario.login ?? string.Empty)
                };

                var identity = new ClaimsIdentity(
                    claims,
                    CookieAuthenticationDefaults.AuthenticationScheme);

                var principal = new ClaimsPrincipal(identity);

                await HttpContext.SignInAsync(
                    CookieAuthenticationDefaults.AuthenticationScheme,
                    principal);

                return Ok(usuario);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Error al autenticar al usuario.");

                return StatusCode(500, new
                {
                    exito = false,
                    mensaje = "Ocurrió un error al iniciar sesión."
                });
            }
        }

        [Authorize]
        [HttpPost("CerrarSesion")]
        public async Task<IActionResult> CerrarSesion()
        {
            await HttpContext.SignOutAsync(
                CookieAuthenticationDefaults.AuthenticationScheme);

            return Ok(new
            {
                exito = true,
                mensaje = "Sesión cerrada correctamente."
            });
        }
    }
}
