
using Microsoft.AspNetCore.Mvc;
using SISFRONT.Services.Publicidad;
using System.Net;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace SISFRONT.Controllers.Publicidad
{
    [Route("Publicidad")]
    public class SolicitudController : Controller
    {
        private readonly IPublicidadApiService _publicidadService;
        private readonly ILogger<SolicitudController> _logger;

        public SolicitudController(
            IPublicidadApiService publicidadService,
            ILogger<SolicitudController> logger)
        {
            _publicidadService = publicidadService;
            _logger = logger;
        }

        // MOSTRAR FORMULARIO DE SOLICITUD
        [HttpGet("Solicitud")]
        public IActionResult Index()
        {
            return View("~/Views/Publicidad/Solicitud.cshtml");
        }

        // REGISTRAR SOLICITUD DE PUBLICIDAD
        [HttpPost("RegistrarSolicitud")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RegistrarSolicitud(
            [FromBody] JsonElement model,
            CancellationToken cancellationToken)
        {
            try
            {
                if (model.ValueKind != JsonValueKind.Object)
                {
                    return BadRequest(new
                    {
                        exito = false,
                        mensaje = "Los datos enviados no son válidos."
                    });
                }

                var resultado = await _publicidadService.RegistrarSolicitudAsync(
                    model,
                    null,
                    cancellationToken);

                return new ContentResult
                {
                    StatusCode = (int)resultado.StatusCode,
                    Content = resultado.Content,
                    ContentType = "application/json"
                };
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(
                    ex,
                    "Error al comunicarse con SISLICBACK al registrar solicitud.");

                return StatusCode(502, new
                {
                    exito = false,
                    mensaje = "No se pudo comunicar con el servicio de registro de solicitudes."
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Error al registrar solicitud de publicidad.");

                return StatusCode(500, new
                {
                    exito = false,
                    mensaje = "Error interno al registrar la solicitud."
                });
            }
        }


        // LISTAR REQUISITOS DEL CATÁLOGO DE PUBLICIDAD
        [HttpGet("ListarRequisitos")]
        public async Task<IActionResult> ListarRequisitos(
            CancellationToken cancellationToken)
        {
            try
            {
                var resultado = await _publicidadService.ListarRequisitosAsync(
                               null,
                               cancellationToken);

                return new ContentResult
                {
                    StatusCode = (int)resultado.StatusCode,
                    Content = resultado.Content,
                    ContentType = "application/json"
                };
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(
                    ex,
                    "Error al comunicarse con SISLICBACK al consultar requisitos.");

                return StatusCode(502, new
                {
                    exito = false,
                    mensaje = "No se pudo comunicar con el catálogo de requisitos."
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Error al consultar los requisitos del catálogo.");

                return StatusCode(500, new
                {
                    exito = false,
                    mensaje = "Error interno al consultar los requisitos."
                });
            }
        }














    }
}
