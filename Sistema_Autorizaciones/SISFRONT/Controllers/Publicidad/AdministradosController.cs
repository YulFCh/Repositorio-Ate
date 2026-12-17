using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authentication;
using SISFRONT.Services.Publicidad;
using System.Text.Json;

namespace SISFRONT.Controllers.Publicidad
{
    [Route("Publicidad")]
    public class AdministradosController : Controller
    {
        private readonly IPublicidadApiService _publicidadService;
        private readonly ILogger<AdministradosController> _logger;

        public AdministradosController(
            IPublicidadApiService publicidadService,
            ILogger<AdministradosController> logger)
        {
            _publicidadService = publicidadService;
            _logger = logger;
        }

        // ==========================================
        // VISTA
        // ==========================================
        [HttpGet("Administrados")]
        public IActionResult Administrados()
        {
            return View("~/Views/Publicidad/Administrados.cshtml");
        }

        // ==========================================
        // REGISTRAR PERSONA
        // ==========================================

        [HttpPost("RegistrarPersona")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RegistrarPersona(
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

                var resultado = await _publicidadService.RegistrarPersonaAsync(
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
                _logger.LogError(ex, "Error al comunicarse con SISLICBACK.");

                return StatusCode(502, new
                {
                    exito = false,
                    mensaje = "No se pudo comunicar con el servicio de registro."
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al registrar persona.");

                return StatusCode(500, new
                {
                    exito = false,
                    mensaje = "Error interno al registrar la persona."
                });
            }
        }

        // ==========================================
        // LISTAR TIPOS DE PERSONA
        // ==========================================
        [HttpGet("ListarTipoPersona")]
        public async Task<IActionResult> ListarTipoPersona(
      CancellationToken cancellationToken)
        {
            try
            {
                var resultado = await _publicidadService.ListarTipoPersonaAsync(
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
                _logger.LogError(ex, "Error al consultar tipos de persona.");

                return StatusCode(502, new
                {
                    exito = false,
                    mensaje = "No se pudo comunicar con SISLICBACK."
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al listar tipos de persona.");

                return StatusCode(500, new
                {
                    exito = false,
                    mensaje = "Error interno al consultar tipos de persona."
                });
            }
        }

        // ==========================================
        // LISTAR TIPOS DE DOCUMENTO
        // ==========================================
        [HttpGet("ListarTipoDocumento")]
        public async Task<IActionResult> ListarTipoDocumento(
    CancellationToken cancellationToken)
        {
            try
            {
                var resultado = await _publicidadService.ListarTipoDocumentoAsync(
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
                _logger.LogError(ex, "Error al consultar tipos de documento.");

                return StatusCode(502, new
                {
                    exito = false,
                    mensaje = "No se pudo comunicar con SISLICBACK."
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al listar tipos de documento.");

                return StatusCode(500, new
                {
                    exito = false,
                    mensaje = "Error interno al consultar tipos de documento."
                });
            }
        }




        // ==========================================
        // CONSULTAR DNI
        // ==========================================

        [HttpGet("ConsultarDni")]
        public async Task<IActionResult> ConsultarDni(
    string dni,
    CancellationToken cancellationToken)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(dni) ||
                    dni.Length != 8 ||
                    !dni.All(char.IsDigit))
                {
                    return BadRequest(new
                    {
                        exito = false,
                        mensaje = "El DNI debe contener 8 dígitos."
                    });
                }

                var resultado = await _publicidadService.ConsultarDniAsync(
                    dni,
                    null,
                    cancellationToken);

                return new ContentResult
                {
                    StatusCode = (int)resultado.StatusCode,
                    Content = resultado.Content,
                    ContentType = "application/json"
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al consultar DNI.");

                return StatusCode(500, new
                {
                    exito = false,
                    mensaje = "Error interno al consultar DNI."
                });
            }
        }
        // ==========================================
        // CONSULTAR RUC
        // ==========================================
        // ==========================================
        // CONSULTAR RUC - SUNAT
        // ==========================================
        [HttpGet("ConsultarRuc")]
        public async Task<IActionResult> ConsultarRuc(
            string ruc,
            CancellationToken cancellationToken)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(ruc) ||
                    ruc.Length != 11 ||
                    !ruc.All(char.IsDigit))
                {
                    return BadRequest(new
                    {
                        exito = false,
                        mensaje = "El RUC debe contener 11 dígitos."
                    });
                }

                var resultado = await _publicidadService.ConsultarRucAsync(
                    ruc,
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
                _logger.LogError(ex, "Error al consultar RUC.");

                return StatusCode(502, new
                {
                    exito = false,
                    mensaje = "No se pudo comunicar con SISLICBACK."
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error interno al consultar RUC.");

                return StatusCode(500, new
                {
                    exito = false,
                    mensaje = "Error interno al consultar RUC."
                });
            }
        }




        // ==========================================
        // LISTAR REGISTROS DE PERSONAS
        // ==========================================

        [HttpGet("ListarRegistros")]
        public async Task<IActionResult> ListarRegistros(
            CancellationToken cancellationToken)
        {
            try
            {
                var resultado = await _publicidadService.ListarRegistrosAsync(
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
                _logger.LogError(ex, "Error al consultar registros en SISLICBACK.");

                return StatusCode(502, new
                {
                    exito = false,
                    mensaje = "No se pudo comunicar con el servicio de consulta."
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al listar registros.");

                return StatusCode(500, new
                {
                    exito = false,
                    mensaje = "Error interno al consultar los registros."
                });
            }
        }


        // ==========================================
        // BUSCAR REGISTROS DE PERSONAS
        // ==========================================

        [HttpGet("BuscarRegistros")]
        public async Task<IActionResult> BuscarRegistros(
            string? dni,
            string? ruc,
            string? nombrePersona,
            string? nombreEmpresa,
            CancellationToken cancellationToken)
        {
            try
            {
                var resultado = await _publicidadService.BuscarRegistrosAsync(
                    dni,
                    ruc,
                    nombrePersona,
                    nombreEmpresa,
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
                _logger.LogError(ex, "Error al buscar registros en SISLICBACK.");

                return StatusCode(502, new
                {
                    exito = false,
                    mensaje = "No se pudo comunicar con el servicio de búsqueda."
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al buscar registros.");

                return StatusCode(500, new
                {
                    exito = false,
                    mensaje = "Error interno al buscar los registros."
                });
            }
        }



    }
}