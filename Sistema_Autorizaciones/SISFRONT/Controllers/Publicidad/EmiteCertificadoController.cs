
using Microsoft.AspNetCore.Mvc;
using SISFRONT.Services.Publicidad;

using System.Security.Claims;

namespace SISFRONT.Controllers.Publicidad
{
    [Route("Publicidad/EmiteCertificado")]
    public class EmiteCertificadoController : Controller
    {
        private readonly IPublicidadApiService _publicidadService;
        private readonly ILogger<EmiteCertificadoController> _logger;

        public EmiteCertificadoController(
            IPublicidadApiService publicidadService,
            ILogger<EmiteCertificadoController> logger)
        {
            _publicidadService = publicidadService;
            _logger = logger;
        }

        // MOSTRAR VISTA DE EMISIÓN DE CERTIFICADOS
        [HttpGet("")]
        public IActionResult Index()
        {
            return View("~/Views/Publicidad/EmiteCertificado.cshtml");
        }

        // GENERAR Y VISUALIZAR CERTIFICADO PDF
        [HttpGet("GenerarCertificado/{idSolicitudPub}")]
        public async Task<IActionResult> GenerarCertificado(
            int idSolicitudPub,
            CancellationToken cancellationToken)
        {
            try
            {
                if (idSolicitudPub <= 0)
                {
                    return BadRequest(new
                    {
                        exito = false,
                        mensaje = "El identificador de la solicitud no es válido."
                    });
                }

                var resultado = await _publicidadService.GenerarCertificadoAsync(
                    idSolicitudPub,
                    null,
                    cancellationToken);

                if (resultado.ArchivoPdf == null)
                {
                    return new ContentResult
                    {
                        StatusCode = (int)resultado.StatusCode,
                        Content = resultado.Content,
                        ContentType = "application/json"
                    };
                }

                return File(
                    resultado.ArchivoPdf,
                    "application/pdf"
                );
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Error al generar certificado. Solicitud: {IdSolicitudPub}",
                    idSolicitudPub);

                return StatusCode(500, new
                {
                    exito = false,
                    mensaje = "Error interno al generar el certificado."
                });
            }
        }

        // =========================================================
        // EMITIR CERTIFICADO FIRMADO Y REGISTRAR PAGO
        // =========================================================
        [HttpPost("EmitirCertificado")]
        [Consumes("multipart/form-data")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EmitirCertificado(
            [FromForm] int idSolicitudPub,
            [FromForm] IFormFile archivoCertificadoFirmadoPub,
            [FromForm] IFormFile? archivoReciboPagoPub,
            [FromForm] string numeroReciboPub,
            [FromForm] decimal montoPagoPub,
            [FromForm] DateTime fechaPagoPub,
            CancellationToken cancellationToken)
        {
            try
            {
                if (idSolicitudPub <= 0)
                {
                    return BadRequest(new
                    {
                        exito = false,
                        mensaje = "El identificador de la solicitud no es válido."
                    });
                }

                if (archivoCertificadoFirmadoPub == null ||
                    archivoCertificadoFirmadoPub.Length == 0)
                {
                    return BadRequest(new
                    {
                        exito = false,
                        mensaje = "Debe adjuntar el certificado firmado."
                    });
                }


                // OBTENER LOGIN DEL USUARIO AUTENTICADO
                string usuario = User.FindFirst("login")?.Value ?? string.Empty;

                if (string.IsNullOrWhiteSpace(usuario))
                {
                    return Unauthorized(new
                    {
                        exito = false,
                        mensaje = "No se pudo identificar al usuario que realiza la emisión."
                    });
                }

                // REENVIAR LOS DATOS AL SERVICIO DE SISLICBACK
                var resultado = await _publicidadService.EmitirCertificadoAsync(
     idSolicitudPub,
     archivoCertificadoFirmadoPub,
     archivoReciboPagoPub,
     numeroReciboPub,
     montoPagoPub,
     fechaPagoPub,
     usuario.Trim(),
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
                _logger.LogError(
                    ex,
                    "Error al emitir certificado. Solicitud: {IdSolicitudPub}",
                    idSolicitudPub);

                return StatusCode(500, new
                {
                    exito = false,
                    mensaje = "Error interno al emitir el certificado."
                });
            }
        }



        // =========================================================
        // VISUALIZAR CERTIFICADO FIRMADO O RECIBO DE PAGO
        // =========================================================

        // =========================================================
        // VISUALIZAR CERTIFICADO FIRMADO O RECIBO DE PAGO
        // =========================================================
        [HttpGet("VerDocumentoCertificado/{idSolicitudPub}/{tipoDocumento}")]
        public async Task<IActionResult> VerDocumentoCertificado(
            int idSolicitudPub,
            string tipoDocumento,
            CancellationToken cancellationToken)
        {
            try
            {
                if (idSolicitudPub <= 0)
                {
                    return BadRequest(new
                    {
                        exito = false,
                        mensaje = "El identificador de la solicitud no es válido."
                    });
                }

                if (string.IsNullOrWhiteSpace(tipoDocumento))
                {
                    return BadRequest(new
                    {
                        exito = false,
                        mensaje = "Debe especificar el tipo de documento."
                    });
                }

                tipoDocumento = tipoDocumento.Trim().ToUpperInvariant();

                if (tipoDocumento != "CERTIFICADO" &&
                    tipoDocumento != "RECIBO")
                {
                    return BadRequest(new
                    {
                        exito = false,
                        mensaje = "El tipo de documento solicitado no es válido."
                    });
                }

                var resultado = await _publicidadService.VerDocumentoCertificadoAsync(
                    idSolicitudPub,
                    tipoDocumento,
                    null,
                    cancellationToken);

                if (resultado.ArchivoPdf == null ||
                    resultado.ArchivoPdf.Length == 0)
                {
                    return new ContentResult
                    {
                        StatusCode = (int)resultado.StatusCode,
                        Content = resultado.Content,
                        ContentType = "application/json"
                    };
                }

                // IDENTIFICAR EL FORMATO REAL DEL ARCHIVO
                string contentType = ObtenerContentType(resultado.ArchivoPdf);

                return File(
                    resultado.ArchivoPdf,
                    contentType);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Error al visualizar documento del certificado. Solicitud: {IdSolicitudPub}. Tipo: {TipoDocumento}",
                    idSolicitudPub,
                    tipoDocumento);

                return StatusCode(500, new
                {
                    exito = false,
                    mensaje = "Error interno al obtener el documento."
                });
            }
        }

        // =========================================================
        // IDENTIFICAR TIPO DE ARCHIVO POR SU FIRMA
        // =========================================================
        private static string ObtenerContentType(byte[] archivo)
        {
            if (archivo.Length >= 5 &&
                archivo[0] == 0x25 &&
                archivo[1] == 0x50 &&
                archivo[2] == 0x44 &&
                archivo[3] == 0x46 &&
                archivo[4] == 0x2D)
            {
                return "application/pdf";
            }

            if (archivo.Length >= 8 &&
                archivo[0] == 0x89 &&
                archivo[1] == 0x50 &&
                archivo[2] == 0x4E &&
                archivo[3] == 0x47 &&
                archivo[4] == 0x0D &&
                archivo[5] == 0x0A &&
                archivo[6] == 0x1A &&
                archivo[7] == 0x0A)
            {
                return "image/png";
            }

            if (archivo.Length >= 3 &&
                archivo[0] == 0xFF &&
                archivo[1] == 0xD8 &&
                archivo[2] == 0xFF)
            {
                return "image/jpeg";
            }

            if (archivo.Length >= 12 &&
                archivo[0] == 0x52 &&
                archivo[1] == 0x49 &&
                archivo[2] == 0x46 &&
                archivo[3] == 0x46 &&
                archivo[8] == 0x57 &&
                archivo[9] == 0x45 &&
                archivo[10] == 0x42 &&
                archivo[11] == 0x50)
            {
                return "image/webp";
            }

            return "application/octet-stream";
        }



        // =========================================================
        // ANULAR CERTIFICADO DE PUBLICIDAD
        // =========================================================
        [HttpPost("AnularCertificado")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AnularCertificado(
            [FromForm] int idSolicitudPub,
            [FromForm] string motivoAnulacion,
            CancellationToken cancellationToken)
        {
            try
            {
                if (idSolicitudPub <= 0)
                {
                    return BadRequest(new
                    {
                        exito = false,
                        mensaje = "El identificador de la solicitud no es válido."
                    });
                }

                if (string.IsNullOrWhiteSpace(motivoAnulacion))
                {
                    return BadRequest(new
                    {
                        exito = false,
                        mensaje = "Debe ingresar el motivo de la anulación."
                    });
                }

                if (motivoAnulacion.Trim().Length > 1000)
                {
                    return BadRequest(new
                    {
                        exito = false,
                        mensaje = "El motivo de anulación no puede superar los 1000 caracteres."
                    });
                }

                // OBTENER USUARIO AUTENTICADO
                string usuario = User.FindFirst("login")?.Value ?? string.Empty;

                if (string.IsNullOrWhiteSpace(usuario))
                {
                    return Unauthorized(new
                    {
                        exito = false,
                        mensaje = "No se pudo identificar al usuario que realiza la anulación."
                    });
                }

                // ENVIAR SOLICITUD A SISLICBACK
                var resultado = await _publicidadService.AnularCertificadoAsync(
                    idSolicitudPub,
                    motivoAnulacion.Trim(),
                    usuario.Trim(),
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
                _logger.LogError(
                    ex,
                    "Error al anular certificado. Solicitud: {IdSolicitudPub}",
                    idSolicitudPub);

                return StatusCode(500, new
                {
                    exito = false,
                    mensaje = "Error interno al anular el certificado."
                });
            }
        }



    }
}
