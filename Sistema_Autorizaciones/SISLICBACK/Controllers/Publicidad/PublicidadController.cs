
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using SISLICBACK.Model.Publicidad;
using SISLICBACK.Model.Publicidad.Resolucion;
using SISLICBACK.Model.Publicidad.Solicitud;
using SISLICBACK.Services.Publicidad;
using SISLICBACK.Services.Publicidad.Certificado;
using SISLICBACK.Services.Publicidad.Resolucion;
using SISLICBACK.Services.Publicidad.Solicitud;
using System.Security.Claims;
using SISLICBACK.Model.Publicidad.Certificado;


namespace SISLICBACK.Controllers.Publicidad
{
    [ApiController]
    [Route("api/[controller]")]
    public class PublicidadController : ControllerBase
    {
        private readonly PersonaService _personaService;
        private readonly CatalogosService _catalogosService;
        private readonly SolicitudPubService _solicitudPubService;
        private readonly ResolucionPubService _resolucionPubService;
        private readonly CertificadoPubService _certificadoPubService;
        private readonly ILogger<PublicidadController> _logger;

        public PublicidadController(
            PersonaService personaService,
            CatalogosService catalogosService, SolicitudPubService solicitudPubService, ResolucionPubService resolucionPubService, CertificadoPubService certificadoPubService,
            ILogger<PublicidadController> logger)
        {
            _personaService = personaService;
            _catalogosService = catalogosService;
            _solicitudPubService = solicitudPubService;
            _resolucionPubService = resolucionPubService;
            _certificadoPubService = certificadoPubService;
            _logger = logger;
        }


        [HttpPost("RegistrarPersona")]
        public async Task<IActionResult> RegistrarPersona(
    [FromBody] RegistroPersonaModel model)
        {
            try
            {
                string operador = model.operador?.Trim() ?? "";

                if (string.IsNullOrWhiteSpace(operador))
                {
                    return BadRequest(new
                    {
                        exito = false,
                        mensaje = "No se pudo identificar al usuario que realiza el registro."
                    });
                }

                var resultado = await _personaService.RegistrarPersona(
                    model, operador);

                if (!resultado.Exito)
                {
                    if (resultado.Mensaje.Contains(
                        "ya se encuentra registrado",
                        StringComparison.OrdinalIgnoreCase))
                    {
                        return Conflict(new
                        {
                            exito = false,
                            mensaje = resultado.Mensaje
                        });
                    }

                    return BadRequest(new
                    {
                        exito = false,
                        mensaje = resultado.Mensaje
                    });
                }

                return Ok(new
                {
                    exito = true,
                    idSolicitante = resultado.Id,
                    mensaje = resultado.Mensaje
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al registrar solicitante.");

                return StatusCode(500, new
                {
                    exito = false,
                    mensaje = "Ocurrió un error interno al registrar el solicitante."
                });
            }
        }

        [HttpGet("ListarTipoPersona")]
        public async Task<IActionResult> ListarTipoPersona()
        {
            try
            {
                var resultado = await _catalogosService.ListarTipoPersona();

                return Ok(new
                {
                    exito = true,
                    data = resultado
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al listar tipos de persona.");

                return StatusCode(500, new
                {
                    exito = false,
                    mensaje = "Error al consultar los tipos de persona."
                });
            }
        }

        [HttpGet("ListarTipoDocumento")]
        public async Task<IActionResult> ListarTipoDocumento()
        {
            try
            {
                var resultado = await _catalogosService.ListarTipoDocumento();

                return Ok(new
                {
                    exito = true,
                    data = resultado
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al listar tipos de documento.");

                return StatusCode(500, new
                {
                    exito = false,
                    mensaje = "Error al consultar los tipos de documento."
                });
            }
        }


        [HttpGet("ConsultarRuc/{ruc}")]
        public async Task<IActionResult> ConsultarRuc(string ruc)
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

                var resultado = await _personaService.ConsultarRuc(ruc);

                return Ok(new
                {
                    exito = true,
                    data = resultado
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al consultar RUC en SUNAT.");

                return StatusCode(500, new
                {
                    exito = false,
                    mensaje = "Error al consultar información del RUC."
                });
            }
        }




        [HttpGet("ConsultarDni/{dni}")]
        public async Task<IActionResult> ConsultarDni(string dni)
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

                var resultado = await _personaService.ConsultarDni(dni);

                return Ok(new
                {
                    exito = true,
                    data = resultado
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al consultar DNI en RENIEC.");

                return StatusCode(500, new
                {
                    exito = false,
                    mensaje = "Error al consultar DNI en RENIEC."
                });
            }
        }



        [HttpGet("ListarRegistros")]
        public async Task<IActionResult> ListarRegistros()
        {
            try
            {
                var registros = await _personaService.ListarRegistros();

                return Ok(new
                {
                    exito = true,
                    data = registros,
                    mensaje = registros.Count > 0
                        ? "Registros obtenidos correctamente."
                        : "No se encontraron registros."
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al listar registros de publicidad.");

                return StatusCode(500, new
                {
                    exito = false,
                    data = new List<VerPersonasModel>(),
                    mensaje = "Ocurrió un error al consultar los registros."
                });
            }
        }


        [HttpGet("BuscarRegistros")]
        public async Task<IActionResult> BuscarRegistros(
            [FromQuery] string? dni,
            [FromQuery] string? ruc,
            [FromQuery] string? nombrePersona,
            [FromQuery] string? nombreEmpresa)
        {
            try
            {
                var registros = await _personaService.BuscarRegistros(
                    dni,
                    ruc,
                    nombrePersona,
                    nombreEmpresa
                );

                return Ok(new
                {
                    exito = true,
                    data = registros,
                    mensaje = registros.Count > 0
                        ? "Búsqueda realizada correctamente."
                        : "No se encontraron registros con los criterios ingresados."
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al buscar registros de publicidad.");

                return StatusCode(500, new
                {
                    exito = false,
                    data = new List<VerPersonasModel>(),
                    mensaje = "Ocurrió un error al buscar los registros."
                });
            }
        }

        ///////SOLICITUD//////////////////////////////////////////////////////////////////////////////////////////////////



        // ==========================================
        // REGISTRAR SOLICITUD DE PUBLICIDAD
        // ==========================================

        [HttpPost("RegistrarSolicitud")]
        public async Task<IActionResult> RegistrarSolicitud(
            [FromBody] RegistroSolicitudModel model)
        {
            try
            {
                string usuario = model.operador?.Trim() ?? "";

                if (string.IsNullOrWhiteSpace(usuario))
                {
                    return BadRequest(new
                    {
                        exito = false,
                        mensaje = "No se pudo identificar al usuario que realiza el registro."
                    });
                }

                var resultado = await _solicitudPubService.RegistrarSolicitud(
                    model, usuario);

                if (!resultado.Exito)
                {
                    return BadRequest(new
                    {
                        exito = false,
                        mensaje = resultado.Mensaje
                    });
                }

                return Ok(new
                {
                    exito = true,
                    idSolicitudPub = resultado.Id,
                    numeroSolicitudPub = resultado.NumeroSolicitud,
                    fechaRegistroPub = resultado.FechaRegistro,
                    mensaje = resultado.Mensaje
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
                    mensaje = "Ocurrió un error interno al registrar la solicitud."
                });
            }
        }



        [HttpGet("ListarCatalogoRequisitos")]
        public async Task<IActionResult> ListarCatalogoRequisitos()
        {
            try
            {
                var resultado = await _solicitudPubService.ListarCatalogoRequisitos();

                return Ok(new
                {
                    exito = true,
                    data = resultado,
                    mensaje = resultado.Count > 0
                        ? "Catálogo de requisitos obtenido correctamente."
                        : "No se encontraron requisitos activos."
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al listar el catálogo de requisitos de publicidad.");

                return StatusCode(500, new
                {
                    exito = false,
                    data = new List<CatalogoRequisitoPubModel>(),
                    mensaje = "Ocurrió un error al consultar el catálogo de requisitos."
                });
            }
        }



        // =====================================================
        // OBTENER TODAS LAS SOLICITUDES DE PUBLICIDAD
        // =====================================================

        [HttpGet("ObtenerSolicitudes")]
        public async Task<IActionResult> ObtenerSolicitudes()
        {
            try
            {
                var solicitudes = await _solicitudPubService.ObtenerSolicitudes();

                return Ok(new
                {
                    exito = true,
                    datos = solicitudes
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener las solicitudes de publicidad.");

                return StatusCode(500, new
                {
                    exito = false,
                    mensaje = "Ocurrió un error al consultar las solicitudes."
                });
            }
        }


        // =====================================================
        // OBTENER UNA SOLICITUD POR ID
        // =====================================================

        [HttpGet("ObtenerSolicitud/{idSolicitudPub:int}")]
        public async Task<IActionResult> ObtenerSolicitud(int idSolicitudPub)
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

                var solicitud = await _solicitudPubService.ObtenerSolicitudPorId(
                    idSolicitudPub);

                if (solicitud == null)
                {
                    return NotFound(new
                    {
                        exito = false,
                        mensaje = "No se encontró la solicitud solicitada."
                    });
                }

                return Ok(new
                {
                    exito = true,
                    datos = solicitud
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
                    mensaje = "Ocurrió un error al consultar el detalle de la solicitud."
                });
            }
        }


        [HttpGet("ObtenerDatosParaResolucion/{idSolicitudPub:int}")]
        public async Task<IActionResult> ObtenerDatosParaResolucion(int idSolicitudPub)
        {
            try
            {
                if (idSolicitudPub <= 0)
                    return BadRequest(new
                    {
                        exito = false,
                        mensaje = "El identificador de la solicitud no es válido."
                    });

                var datos = await _resolucionPubService.ObtenerDatosParaResolucion(
                    idSolicitudPub);

                if (datos == null)
                    return NotFound(new
                    {
                        exito = false,
                        mensaje = "No se encontraron los datos de la solicitud."
                    });

                return Ok(new
                {
                    exito = true,
                    datos
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener datos para generar resolución.");

                return StatusCode(500, new
                {
                    exito = false,
                    mensaje = "Ocurrió un error al obtener los datos de la solicitud."
                });
            }
        }



        [HttpPost("RegistrarResolucion")]
        public async Task<IActionResult> RegistrarResolucion(
            [FromBody] RegistroResolucionPubModel model)
        {
            try
            {
                if (model == null)
                    return BadRequest(new
                    {
                        exito = false,
                        mensaje = "No se recibieron los datos de la resolución."
                    });

                // Generar el Word y registrar la resolución
                var resultado = await _resolucionPubService.GenerarYRegistrarResolucion(model);

                // Devolver el documento Word para su descarga
                return File(
                    resultado.Archivo,
                    "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
                    resultado.NombreArchivo
                );
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new
                {
                    exito = false,
                    mensaje = ex.Message
                });
            }
            catch (SqlException ex) when (ex.Number == 2601 || ex.Number == 2627)
            {
                return Conflict(new
                {
                    exito = false,
                    mensaje = "Esta solicitud ya tiene una resolución registrada. No se permite registrar otra."
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al generar y registrar la resolución.");

                return StatusCode(500, new
                {
                    exito = false,
                    mensaje = "Ocurrió un error interno al generar la resolución."
                });
            }
        }





        [HttpGet("ObtenerResolucionPorSolicitud/{idSolicitudPub:int}")]
        public async Task<IActionResult> ObtenerResolucionPorSolicitud(int idSolicitudPub)
        {
            try
            {
                if (idSolicitudPub <= 0)
                    return BadRequest(new
                    {
                        exito = false,
                        mensaje = "El identificador de la solicitud no es válido."
                    });

                var resolucion = await _resolucionPubService.ObtenerResolucionPorSolicitud(
                    idSolicitudPub);

                if (resolucion == null)
                    return NotFound(new
                    {
                        exito = false,
                        mensaje = "La solicitud todavía no tiene una resolución registrada."
                    });

                return Ok(new
                {
                    exito = true,
                    datos = resolucion
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al consultar la resolución.");

                return StatusCode(500, new
                {
                    exito = false,
                    mensaje = "Ocurrió un error al consultar la resolución."
                });
            }
        }



        // =====================================================
        // MODIFICAR RESOLUCIÓN Y GENERAR NUEVO WORD
        // =====================================================

        [HttpPut("ModificarResolucion")]
        public async Task<IActionResult> ModificarResolucion(
            [FromBody] RegistroResolucionPubModel model)
        {
            try
            {
                if (model == null)
                {
                    return BadRequest(new
                    {
                        exito = false,
                        mensaje = "No se recibieron los datos de la resolución."
                    });
                }

                if (model.IdSolicitudPub <= 0)
                {
                    return BadRequest(new
                    {
                        exito = false,
                        mensaje = "El identificador de la solicitud no es válido."
                    });
                }

                // MODIFICAR LA RESOLUCIÓN, REGISTRAR AUDITORÍA
                // Y GENERAR EL NUEVO DOCUMENTO WORD

                var resultado =
                    await _resolucionPubService.ModificarYGenerarWordResolucion(
                        model);

                // DEVOLVER EL WORD ACTUALIZADO PARA DESCARGA

                return File(
                    resultado.Archivo,
                    "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
                    resultado.NombreArchivo
                );
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new
                {
                    exito = false,
                    mensaje = ex.Message
                });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new
                {
                    exito = false,
                    mensaje = ex.Message
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Error al modificar la resolución de la solicitud {IdSolicitudPub}.",
                    model?.IdSolicitudPub);

                return StatusCode(500, new
                {
                    exito = false,
                    mensaje = "Ocurrió un error interno al modificar la resolución."
                });
            }
        }



        [HttpGet("DescargarWordResolucion/{idSolicitudPub:int}")]
        public async Task<IActionResult> DescargarWordResolucion(
            int idSolicitudPub)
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

                // ==========================================
                // OBTENER LA RESOLUCIÓN REGISTRADA
                // ==========================================

                var resolucion = await _resolucionPubService
                    .ObtenerResolucionPorSolicitud(idSolicitudPub);

                if (resolucion == null)
                {
                    return NotFound(new
                    {
                        exito = false,
                        mensaje = "No existe una resolución registrada para esta solicitud."
                    });
                }

                // ==========================================
                // VALIDAR ESTADO
                // ==========================================

                if (resolucion.EstadoResolucionPub == "ANULADA")
                {
                    return BadRequest(new
                    {
                        exito = false,
                        mensaje = "No se puede generar el Word de una resolución anulada."
                    });
                }

                // ==========================================
                // VALIDAR FECHA DEL INFORME
                // ==========================================

                if (!resolucion.FechaInformeEspecialistaPub.HasValue)
                {
                    return BadRequest(new
                    {
                        exito = false,
                        mensaje = "La fecha del informe del especialista no está registrada."
                    });
                }

                // ==========================================
                // GENERAR WORD CON DATOS GUARDADOS
                // ==========================================

                var resultado = await _resolucionPubService.GenerarWordResolucion(
                    resolucion.IdSolicitudPub,
                    resolucion.TipoResolucionPub,
                    resolucion.NumeroInformeEspecialistaPub,
                    resolucion.FechaInformeEspecialistaPub.Value
                );

                // ==========================================
                // DEVOLVER WORD PARA DESCARGA
                // ==========================================

                return File(
                    resultado.Archivo,
                    "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
                    resultado.NombreArchivo
                );
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "ERROR DETALLADO AL DESCARGAR WORD. Solicitud: {IdSolicitudPub}. Mensaje: {Mensaje}. InnerException: {InnerException}",
                    idSolicitudPub,
                    ex.Message,
                    ex.InnerException?.ToString()
                );

                return StatusCode(500, new
                {
                    exito = false,
                    mensaje = "Error al generar nuevamente el documento Word.",
                    detalle = ex.Message,
                    detalleInterno = ex.InnerException?.Message
                });
            }
        }





        // =====================================================
        // ADJUNTAR PDF OFICIAL DE LA RESOLUCIÓN
        // =====================================================
        // ==========================================
        // ADJUNTAR PDF OFICIAL DE LA RESOLUCIÓN
        // ==========================================
        [HttpPost("AdjuntarPdfResolucion")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> AdjuntarPdfResolucion(
            [FromForm] int idSolicitudPub,
            [FromForm] string numeroResolucionPub,
            [FromForm] string fechaResolucionPub,
            [FromForm] IFormFile? archivoPdf,
            [FromForm] string usuarioEmision)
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
                        out DateTime fechaResolucion))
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
                        mensaje = "Debe seleccionar un archivo PDF válido."
                    });
                }

                // VALIDAR TAMAÑO DEL ARCHIVO: 20 MB
                const long tamanioMaximo = 20 * 1024 * 1024;

                if (archivoPdf.Length > tamanioMaximo)
                {
                    return BadRequest(new
                    {
                        exito = false,
                        mensaje = "El archivo PDF no puede superar los 20 MB."
                    });
                }

                // CONVERTIR EL ARCHIVO A BYTE[]
                byte[] archivoBytes;

                await using (var memoria = new MemoryStream())
                {
                    await archivoPdf.CopyToAsync(memoria);
                    archivoBytes = memoria.ToArray();
                }

                // GUARDAR PDF Y FINALIZAR RESOLUCIÓN
                await _resolucionPubService.AdjuntarPdfResolucion(
                    idSolicitudPub,
                    numeroResolucionPub.Trim(),
                    fechaResolucion,
                    archivoBytes,
                    archivoPdf.FileName,
                    usuarioEmision
                );

                return Ok(new
                {
                    exito = true,
                    mensaje = "El PDF oficial se adjuntó correctamente. La resolución pasó al estado ATENDIDA."
                });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new
                {
                    exito = false,
                    mensaje = ex.Message
                });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new
                {
                    exito = false,
                    mensaje = ex.Message
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Error al adjuntar el PDF de la resolución. Solicitud: {IdSolicitudPub}.",
                    idSolicitudPub
                );

                return StatusCode(500, new
                {
                    exito = false,
                    mensaje = "Ocurrió un error interno al adjuntar el PDF de la resolución."
                });
            }
        }



        [HttpGet("VerPdfResolucion/{idSolicitudPub:int}")]
        public async Task<IActionResult> VerPdfResolucion(int idSolicitudPub)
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

                var resultado =
                    await _resolucionPubService.ObtenerPdfResolucionPorSolicitud(
                        idSolicitudPub);

                if (resultado.ArchivoPdf == null ||
                    resultado.ArchivoPdf.Length == 0)
                {
                    return NotFound(new
                    {
                        exito = false,
                        mensaje = "No se encontró el PDF firmado de esta resolución."
                    });
                }

                // Mostrar el PDF directamente en el navegador.
                return File(
                    resultado.ArchivoPdf,
                    "application/pdf"
                );
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Error al visualizar el PDF de la resolución.");

                return StatusCode(500, new
                {
                    exito = false,
                    mensaje = "Ocurrió un error al obtener el PDF de la resolución."
                });
            }
        }



        // =====================================================
        // ANULAR TRÁMITE DE SOLICITUD DE PUBLICIDAD
        // =====================================================


        [HttpPut("AnularSolicitud/{idSolicitudPub:int}")]
        public async Task<IActionResult> AnularSolicitud(
            int idSolicitudPub,
            [FromBody] AnularSolicitudPubModel model)
        {
            try
            {
                if (model == null)
                {
                    return BadRequest(new
                    {
                        exito = false,
                        mensaje = "Debe proporcionar los datos de anulación."
                    });
                }

                var resultado = await _solicitudPubService.AnularSolicitud(
                    idSolicitudPub,
                    model.MotivoAnulacionPub,
                    model.UsuarioAnulacionPub);

                if (!resultado.Exito)
                {
                    return BadRequest(new
                    {
                        exito = false,
                        mensaje = resultado.Mensaje
                    });
                }

                return Ok(new
                {
                    exito = true,
                    mensaje = resultado.Mensaje
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Error al anular la solicitud {IdSolicitudPub}",
                    idSolicitudPub);

                return StatusCode(500, new
                {
                    exito = false,
                    mensaje = "Ocurrió un error al anular la solicitud."
                });
            }
        }



        // =========================================================
        // GENERAR CERTIFICADO PDF
        // =========================================================
        [HttpGet("GenerarCertificado/{idSolicitudPub}")]
        public async Task<IActionResult> GenerarCertificado(int idSolicitudPub)
        {
            var resultado = await _certificadoPubService
                .GenerarCertificado(idSolicitudPub);

            if (!resultado.Exito)
            {
                return BadRequest(new
                {
                    exito = false,
                    mensaje = resultado.Mensaje
                });
            }

            return File(
    resultado.ArchivoPdf!,
    "application/pdf",
    $"Certificado_Publicidad_{idSolicitudPub}.pdf"
);
        }



        // =========================================================
        // EMITIR CERTIFICADO FIRMADO Y REGISTRAR PAGO
        // =========================================================
        [HttpPost("EmitirCertificado")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> EmitirCertificado(
            [FromForm] EmitirCertificadoPubModel model)
        {
            try
            {
                if (model == null)
                {
                    return BadRequest(new
                    {
                        exito = false,
                        mensaje = "No se recibieron los datos para emitir el certificado."
                    });
                }

                // VALIDAR IDENTIFICADOR
                if (model.IdSolicitudPub <= 0)
                {
                    return BadRequest(new
                    {
                        exito = false,
                        mensaje = "El identificador de la solicitud no es válido."
                    });
                }

                // OBTENER USUARIO AUTENTICADO
                // VALIDAR USUARIO RECIBIDO DESDE SISFRONT
                if (string.IsNullOrWhiteSpace(model.UsuarioEmisionPub))
                {
                    return BadRequest(new
                    {
                        exito = false,
                        mensaje = "No se recibió el usuario que realiza la emisión."
                    });
                }

                // NORMALIZAR USUARIO
                model.UsuarioEmisionPub = model.UsuarioEmisionPub.Trim();

                // REGISTRAR EMISIÓN DEL CERTIFICADO
                var resultado = await _certificadoPubService
                    .RegistrarEmisionCertificado(model);

                if (!resultado.Exito)
                {
                    return BadRequest(new
                    {
                        exito = false,
                        mensaje = resultado.Mensaje
                    });
                }

                return Ok(new
                {
                    exito = true,
                    mensaje = resultado.Mensaje
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Error al emitir el certificado de la solicitud {IdSolicitudPub}.",
                    model?.IdSolicitudPub
                );

                return StatusCode(500, new
                {
                    exito = false,
                    mensaje = "Ocurrió un error interno al emitir el certificado."
                });
            }
        }


        // =========================================================
        // VER DOCUMENTO DEL CERTIFICADO EMITIDO
        // =========================================================
        [HttpGet("VerDocumentoCertificado/{idSolicitudPub}/{tipoDocumento}")]
        public async Task<IActionResult> VerDocumentoCertificado(
            int idSolicitudPub,
            string tipoDocumento)
        {
            var resultado = await _certificadoPubService.ObtenerDocumentoCertificado(
                idSolicitudPub,
                tipoDocumento);

            if (!resultado.Exito)
            {
                return BadRequest(new
                {
                    exito = false,
                    mensaje = resultado.Mensaje
                });
            }

            // DETERMINAR EL TIPO DE ARCHIVO
            string extension = Path.GetExtension(
                resultado.NombreArchivo ?? string.Empty).ToLowerInvariant();

            string contentType = extension switch
            {
                ".pdf" => "application/pdf",
                ".png" => "image/png",
                ".jpg" or ".jpeg" => "image/jpeg",
                ".webp" => "image/webp",
                _ => "application/octet-stream"
            };

            return File(resultado.ArchivoPdf!, contentType);
        }


        // =========================================================
        // ANULAR CERTIFICADO
        // =========================================================
        [HttpPost("AnularCertificado")]
        public async Task<IActionResult> AnularCertificado(
            [FromBody] AnularCertificadoPubModel model)
        {
            try
            {
                if (model == null)
                {
                    return BadRequest(new
                    {
                        exito = false,
                        mensaje = "No se recibieron los datos para anular el certificado."
                    });
                }

                if (model.IdSolicitudPub <= 0)
                {
                    return BadRequest(new
                    {
                        exito = false,
                        mensaje = "El identificador de la solicitud no es válido."
                    });
                }

                if (string.IsNullOrWhiteSpace(model.UsuarioAnulacion))
                {
                    return BadRequest(new
                    {
                        exito = false,
                        mensaje = "No se recibió el usuario que realiza la anulación."
                    });
                }

                if (string.IsNullOrWhiteSpace(model.MotivoAnulacion))
                {
                    return BadRequest(new
                    {
                        exito = false,
                        mensaje = "Debe ingresar el motivo de la anulación."
                    });
                }

                var resultado = await _certificadoPubService.AnularCertificado(
                    model.IdSolicitudPub,
                    model.UsuarioAnulacion.Trim(),
                    model.MotivoAnulacion.Trim()
                );

                if (!resultado.Exito)
                {
                    return BadRequest(new
                    {
                        exito = false,
                        mensaje = resultado.Mensaje
                    });
                }

                return Ok(new
                {
                    exito = true,
                    mensaje = resultado.Mensaje
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Error al anular el certificado de la solicitud {IdSolicitudPub}.",
                    model?.IdSolicitudPub
                );

                return StatusCode(500, new
                {
                    exito = false,
                    mensaje = "Ocurrió un error interno al anular el certificado."
                });
            }
        }

    }
}
