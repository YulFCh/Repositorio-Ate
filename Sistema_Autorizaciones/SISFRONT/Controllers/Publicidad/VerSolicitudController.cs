using Microsoft.AspNetCore.Mvc;
using SISFRONT.Services.Publicidad;
using System.Net;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace SISFRONT.Controllers.Publicidad
{
    [Route("Publicidad/VerSolicitud")]
    public class VerSolicitudController : Controller
    {
        private readonly IPublicidadApiService _publicidadService;
        private readonly ILogger<VerSolicitudController> _logger;

        public VerSolicitudController(
            IPublicidadApiService publicidadService,
            ILogger<VerSolicitudController> logger)
        {
            _publicidadService = publicidadService;
            _logger = logger;
        }

        // MOSTRAR VISTA DE SOLICITUDES
        [HttpGet("")]
        public IActionResult Index()
        {
            ViewBag.UsuarioImpresion =
                User.Identity?.Name ?? "Usuario no identificado";

            return View("~/Views/Publicidad/VerSolicitud.cshtml");
        }

        // OBTENER TODAS LAS SOLICITUDES
        [HttpGet("ObtenerSolicitudes")]
        public async Task<IActionResult> ObtenerSolicitudes(
            CancellationToken cancellationToken)
        {
            try
            {
                var resultado = await _publicidadService.ObtenerSolicitudesAsync(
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
                _logger.LogError(ex,
                    "Error al consultar solicitudes en SISLICBACK.");

                return StatusCode(502, new
                {
                    exito = false,
                    mensaje = "No se pudo comunicar con el servicio de solicitudes."
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Error al obtener las solicitudes de publicidad.");

                return StatusCode(500, new
                {
                    exito = false,
                    mensaje = "Error interno al consultar las solicitudes."
                });
            }
        }

        // OBTENER DETALLE DE UNA SOLICITUD
        [HttpGet("ObtenerSolicitud/{idSolicitudPub:int}")]
        public async Task<IActionResult> ObtenerSolicitud(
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

                var resultado = await _publicidadService.ObtenerSolicitudAsync(
                    idSolicitudPub,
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
                _logger.LogError(ex,
                    "Error al consultar el detalle de la solicitud en SISLICBACK.");

                return StatusCode(502, new
                {
                    exito = false,
                    mensaje = "No se pudo comunicar con el servicio de solicitudes."
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Error al obtener la solicitud {IdSolicitudPub}.",
                    idSolicitudPub);

                return StatusCode(500, new
                {
                    exito = false,
                    mensaje = "Error interno al consultar el detalle de la solicitud."
                });
            }
        }











        // OBTENER DATOS PARA GENERAR RESOLUCIÓN
        [HttpGet("ObtenerDatosParaResolucion/{idSolicitudPub:int}")]
        public async Task<IActionResult> ObtenerDatosParaResolucion(
            int idSolicitudPub,
            CancellationToken cancellationToken)
        {
            try
            {
                var resultado = await _publicidadService.ObtenerDatosParaResolucionAsync(
                    idSolicitudPub,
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
                _logger.LogError(ex,
                    "Error al obtener datos para generar resolución.");

                return StatusCode(502, new
                {
                    exito = false,
                    mensaje = "No se pudo comunicar con el servicio de resoluciones."
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Error al obtener datos para generar resolución.");

                return StatusCode(500, new
                {
                    exito = false,
                    mensaje = "Error interno al obtener los datos de la resolución."
                });
            }
        }




        // REGISTRAR RESOLUCIÓN GENERADA

        // REGISTRAR RESOLUCIÓN Y DESCARGAR WORD
        [HttpPost("RegistrarResolucion")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RegistrarResolucion(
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

                // Obtener usuario autenticado desde la sesión
                var nombreUsuario = User.FindFirst("login")?.Value;

                if (string.IsNullOrWhiteSpace(nombreUsuario))
                    return Unauthorized("No se pudo identificar el login del usuario.");

                if (string.IsNullOrWhiteSpace(nombreUsuario))
                {
                    return Unauthorized(new
                    {
                        exito = false,
                        mensaje = "No se pudo identificar al usuario autenticado."
                    });
                }

                // Convertir JSON recibido a JsonObject
                var datos = JsonNode.Parse(model.GetRawText())?.AsObject();

                if (datos == null)
                {
                    return BadRequest(new
                    {
                        exito = false,
                        mensaje = "No se pudieron interpretar los datos enviados."
                    });
                }

                // Asignar usuario autenticado
                // Asignar usuario autenticado
                datos["UsuarioRegistroPub"] = nombreUsuario.Trim();
                datos["UsuarioGeneracionWordPub"] = nombreUsuario.Trim();

                // Convertir nuevamente a JsonElement
                var json = JsonSerializer.SerializeToElement(datos);

                // Generar y registrar resolución en SISLICBACK
                var resultado = await _publicidadService.RegistrarResolucionWordAsync(
                    json,
                    null,
                    cancellationToken);

                // Si ocurrió un error, devolver el mensaje del backend
                if (resultado.StatusCode != System.Net.HttpStatusCode.OK)
                {
                    return new ContentResult
                    {
                        StatusCode = (int)resultado.StatusCode,
                        Content = resultado.Content,
                        ContentType = "application/json"
                    };
                }

                // Devolver el archivo Word al navegador
                return File(
                    resultado.Archivo!,
                    "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
                    resultado.NombreArchivo
                );
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex,
                    "Error al generar resolución en SISLICBACK.");

                return StatusCode(502, new
                {
                    exito = false,
                    mensaje = "No se pudo comunicar con el servicio de resoluciones."
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Error al generar y registrar resolución.");

                return StatusCode(500, new
                {
                    exito = false,
                    mensaje = "Error interno al generar la resolución."
                });
            }
        }






        // CONSULTAR RESOLUCIÓN POR SOLICITUD
        [HttpGet("ObtenerResolucionPorSolicitud/{idSolicitudPub:int}")]
        public async Task<IActionResult> ObtenerResolucionPorSolicitud(
            int idSolicitudPub,
            CancellationToken cancellationToken)
        {
            try
            {
                var resultado = await _publicidadService.ObtenerResolucionPorSolicitudAsync(
                    idSolicitudPub,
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
                _logger.LogError(ex,
                    "Error al consultar resolución en SISLICBACK.");

                return StatusCode(502, new
                {
                    exito = false,
                    mensaje = "No se pudo comunicar con el servicio de resoluciones."
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Error al consultar resolución.");

                return StatusCode(500, new
                {
                    exito = false,
                    mensaje = "Error interno al consultar la resolución."
                });
            }
        }




        // ==========================================
        // MODIFICAR RESOLUCIÓN Y DESCARGAR NUEVO WORD
        // ==========================================
        [HttpPut("ModificarResolucion")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ModificarResolucion(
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

                // Obtener usuario autenticado
                var nombreUsuario = User.FindFirst("login")?.Value;

                if (string.IsNullOrWhiteSpace(nombreUsuario))
                    return Unauthorized("No se pudo identificar el login del usuario.");

                if (string.IsNullOrWhiteSpace(nombreUsuario))
                {
                    return Unauthorized(new
                    {
                        exito = false,
                        mensaje = "No se pudo identificar al usuario autenticado."
                    });
                }

                // Convertir JSON recibido a JsonObject
                var datos = JsonNode.Parse(model.GetRawText())?.AsObject();

                if (datos == null)
                {
                    return BadRequest(new
                    {
                        exito = false,
                        mensaje = "No se pudieron interpretar los datos enviados."
                    });
                }

                // Asignar usuario autenticado que realiza la modificación
                datos["UsuarioModificacionPub"] = nombreUsuario.Trim();

                // Convertir nuevamente a JsonElement
                var json = JsonSerializer.SerializeToElement(datos);

                // Modificar resolución y generar nuevo Word en SISLICBACK
                var resultado = await _publicidadService.ModificarResolucionWordAsync(
                    json,
                    null,
                    cancellationToken);

                // Si ocurrió un error, devolver el mensaje del backend
                if (resultado.StatusCode != System.Net.HttpStatusCode.OK)
                {
                    return new ContentResult
                    {
                        StatusCode = (int)resultado.StatusCode,
                        Content = resultado.Content,
                        ContentType = "application/json"
                    };
                }

                // Devolver el nuevo documento Word al navegador
                return File(
                    resultado.Archivo!,
                    "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
                    resultado.NombreArchivo
                );
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex,
                    "Error al modificar resolución en SISLICBACK.");

                return StatusCode(502, new
                {
                    exito = false,
                    mensaje = "No se pudo comunicar con el servicio de resoluciones."
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Error al modificar y generar resolución.");

                return StatusCode(500, new
                {
                    exito = false,
                    mensaje = "Error interno al modificar la resolución."
                });
            }
        }



        [HttpGet("DescargarWordResolucion/{idSolicitudPub:int}")]
        public async Task<IActionResult> DescargarWordResolucion(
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

                var resultado = await _publicidadService.DescargarWordResolucionAsync(
                    idSolicitudPub,
                    null,
                    cancellationToken);

                if (resultado.StatusCode != HttpStatusCode.OK)
                {
                    return new ContentResult
                    {
                        StatusCode = (int)resultado.StatusCode,
                        Content = resultado.Content,
                        ContentType = "application/json"
                    };
                }

                return File(
                    resultado.Archivo!,
                    "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
                    resultado.NombreArchivo
                );
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Error al descargar nuevamente la resolución {IdSolicitudPub}.",
                    idSolicitudPub);

                return StatusCode(500, new
                {
                    exito = false,
                    mensaje = "Ocurrió un error al descargar la resolución."
                });
            }
        }

        // ==========================================
        // ADJUNTAR PDF OFICIAL DE LA RESOLUCIÓN
        // ==========================================
        // ==========================================
        // ADJUNTAR PDF OFICIAL DE LA RESOLUCIÓN
        // ==========================================
        [HttpPost("AdjuntarPdfResolucion")]
        [ValidateAntiForgeryToken]
        [RequestSizeLimit(20 * 1024 * 1024)]
        public async Task<IActionResult> AdjuntarPdfResolucion(
            [FromForm] int idSolicitudPub,
            [FromForm] string numeroResolucionPub,
            [FromForm] string fechaResolucionPub,
            [FromForm] IFormFile? archivoPdf,
            CancellationToken cancellationToken)
        {
            try
            {
                // VALIDAR IDENTIFICADOR
                if (idSolicitudPub <= 0)
                {
                    return BadRequest(new
                    {
                        exito = false,
                        mensaje = "El identificador de la solicitud no es válido."
                    });
                }

                // VALIDAR NÚMERO DE RESOLUCIÓN
                if (string.IsNullOrWhiteSpace(numeroResolucionPub))
                {
                    return BadRequest(new
                    {
                        exito = false,
                        mensaje = "Debe ingresar el número de resolución."
                    });
                }

                // VALIDAR FECHA DE RESOLUCIÓN
                if (string.IsNullOrWhiteSpace(fechaResolucionPub) ||
                    !DateTime.TryParseExact(
                        fechaResolucionPub,
                        "yyyy-MM-dd",
                        System.Globalization.CultureInfo.InvariantCulture,
                        System.Globalization.DateTimeStyles.None,
                        out _))
                {
                    return BadRequest(new
                    {
                        exito = false,
                        mensaje = "Debe ingresar una fecha de resolución válida."
                    });
                }

                // VALIDAR ARCHIVO
                if (archivoPdf == null || archivoPdf.Length == 0)
                {
                    return BadRequest(new
                    {
                        exito = false,
                        mensaje = "Debe seleccionar un archivo PDF."
                    });
                }

                // VALIDAR TAMAÑO MÁXIMO: 20 MB
                const long tamanioMaximo = 20 * 1024 * 1024;

                if (archivoPdf.Length > tamanioMaximo)
                {
                    return BadRequest(new
                    {
                        exito = false,
                        mensaje = "El archivo PDF no puede superar los 20 MB."
                    });
                }

                // VALIDAR EXTENSIÓN
                if (!string.Equals(
                    Path.GetExtension(archivoPdf.FileName),
                    ".pdf",
                    StringComparison.OrdinalIgnoreCase))
                {
                    return BadRequest(new
                    {
                        exito = false,
                        mensaje = "El archivo seleccionado debe tener formato PDF."
                    });
                }

                // OBTENER USUARIO AUTENTICADO
                var nombreUsuario = User.FindFirst("login")?.Value;

                if (string.IsNullOrWhiteSpace(nombreUsuario))
                    return Unauthorized("No se pudo identificar el login del usuario.");

                if (string.IsNullOrWhiteSpace(nombreUsuario))
                {
                    return Unauthorized(new
                    {
                        exito = false,
                        mensaje = "No se pudo identificar al usuario autenticado."
                    });
                }

                // LEER ARCHIVO
                byte[] archivoBytes;

                await using (var memoria = new MemoryStream())
                {
                    await archivoPdf.CopyToAsync(memoria, cancellationToken);
                    archivoBytes = memoria.ToArray();
                }

                // ENVIAR DATOS A SISLICBACK
                var resultado = await _publicidadService.AdjuntarPdfResolucionAsync(
                    idSolicitudPub,
                    numeroResolucionPub.Trim(),
                    fechaResolucionPub,
                    archivoBytes,
                    Path.GetFileName(archivoPdf.FileName),
                    nombreUsuario.Trim(),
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
                    "Error al comunicarse con SISLICBACK al adjuntar PDF. Solicitud: {IdSolicitudPub}.",
                    idSolicitudPub);

                return StatusCode(502, new
                {
                    exito = false,
                    mensaje = "No se pudo comunicar con el servicio de resoluciones."
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Error al adjuntar PDF de resolución. Solicitud: {IdSolicitudPub}.",
                    idSolicitudPub);

                return StatusCode(500, new
                {
                    exito = false,
                    mensaje = "Error interno al adjuntar el PDF de la resolución."
                });
            }
        }

        [HttpGet("VerPdfResolucion/{idSolicitudPub:int}")]
        public async Task<IActionResult> VerPdfResolucion(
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

                var resultado = await _publicidadService.VerPdfResolucionAsync(
                    idSolicitudPub,
                    null,
                    cancellationToken);

                if (resultado.StatusCode != HttpStatusCode.OK ||
                    resultado.ArchivoPdf == null ||
                    resultado.ArchivoPdf.Length == 0)
                {
                    return StatusCode(
                        (int)resultado.StatusCode,
                        new
                        {
                            exito = false,
                            mensaje = resultado.Content ??
                                "No se pudo obtener el PDF de la resolución."
                        });
                }

                return File(
                    resultado.ArchivoPdf,
                    "application/pdf"
                );
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    exito = false,
                    mensaje = "Ocurrió un error al visualizar el PDF."
                });
            }
        }


        // ==========================================
        // ANULAR TRÁMITE DE SOLICITUD DE PUBLICIDAD
        // ==========================================

        [HttpPut("AnularSolicitud/{idSolicitudPub:int}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AnularSolicitud(
     int idSolicitudPub,
     [FromBody] JsonElement model,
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

                string? motivo = null;

                if (model.ValueKind == JsonValueKind.Object &&
                    model.TryGetProperty("MotivoAnulacionPub", out var propiedad))
                {
                    motivo = propiedad.GetString();
                }

                if (string.IsNullOrWhiteSpace(motivo))
                {
                    return BadRequest(new
                    {
                        exito = false,
                        mensaje = "Debe indicar el motivo de la anulación."
                    });
                }

                var usuario = User.FindFirst("login")?.Value;

                if (string.IsNullOrWhiteSpace(usuario))
                {
                    return Unauthorized(new
                    {
                        exito = false,
                        mensaje = "No se pudo identificar al usuario autenticado."
                    });
                }

                var resultado = await _publicidadService.AnularSolicitudAsync(
                    idSolicitudPub,
                    motivo.Trim(),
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
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex,
                    "Error al comunicarse con SISLICBACK al anular la solicitud {IdSolicitudPub}.",
                    idSolicitudPub);

                return StatusCode(502, new
                {
                    exito = false,
                    mensaje = "No se pudo comunicar con el servicio de solicitudes."
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Error al anular la solicitud {IdSolicitudPub}.",
                    idSolicitudPub);

                return StatusCode(500, new
                {
                    exito = false,
                    mensaje = "Ocurrió un error interno al anular la solicitud."
                });
            }
        }








    }
}