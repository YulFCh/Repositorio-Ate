
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace SISFRONT.Services.Publicidad
{
    public class PublicidadApiService : IPublicidadApiService
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<PublicidadApiService> _logger;

        public PublicidadApiService(
            HttpClient httpClient,
            ILogger<PublicidadApiService> logger)
        {
            _httpClient = httpClient;
            _logger = logger;
        }

        // REGISTRAR PERSONA
        public Task<(HttpStatusCode StatusCode, string Content)>
            RegistrarPersonaAsync(
                JsonElement model,
                string? accessToken,
                CancellationToken cancellationToken = default)
        {
            return EnviarSolicitudAsync(
                HttpMethod.Post,
                "api/Publicidad/RegistrarPersona",
                model,
                accessToken,
                cancellationToken);
        }

        // EDITAR PERSONA
        public Task<(HttpStatusCode StatusCode, string Content)>
            EditarPersonaAsync(
                int idSolicitante,
                JsonElement model,
                string? accessToken,
                CancellationToken cancellationToken = default)
        {
            return EnviarSolicitudAsync(
                HttpMethod.Put,
                $"api/Publicidad/EditarPersona/{idSolicitante}",
                model,
                accessToken,
                cancellationToken);
        }

        // ELIMINAR PERSONA
        public Task<(HttpStatusCode StatusCode, string Content)>
            EliminarPersonaAsync(
                int idSolicitante,
                string? accessToken,
                CancellationToken cancellationToken = default)
        {
            return EnviarSolicitudAsync(
                HttpMethod.Delete,
                $"api/Publicidad/EliminarPersona/{idSolicitante}",
                null,
                accessToken,
                cancellationToken);
        }

        // MÉTODO CENTRALIZADO PARA LAS SOLICITUDES HTTP
        private async Task<(HttpStatusCode StatusCode, string Content)>
            EnviarSolicitudAsync(
                HttpMethod method,
                string endpoint,
                JsonElement? model,
                string? accessToken,
                CancellationToken cancellationToken)
        {
            using var request = new HttpRequestMessage(method, endpoint);

            if (model.HasValue)
            {
                request.Content = JsonContent.Create(model.Value);
            }

            if (!string.IsNullOrWhiteSpace(accessToken))
            {
                request.Headers.Authorization =
                    new AuthenticationHeaderValue("Bearer", accessToken);
            }

            using var response = await _httpClient.SendAsync(
                request,
                cancellationToken);

            string contenido = await response.Content.ReadAsStringAsync(
                cancellationToken);


            if (string.IsNullOrWhiteSpace(contenido))
            {
                contenido = JsonSerializer.Serialize(new
                {
                    exito = false,
                    mensaje = "El servicio devolvió una respuesta vacía."
                });

                return (HttpStatusCode.BadGateway, contenido);
            }

            _logger.LogInformation(
                "Solicitud {Method} a SISLICBACK. Endpoint: {Endpoint}. Estado: {StatusCode}",
                method,
                endpoint,
                (int)response.StatusCode);

            return (response.StatusCode, contenido);
        }



        // LISTAR TIPOS DE PERSONA
        public Task<(HttpStatusCode StatusCode, string Content)>
            ListarTipoPersonaAsync(
                string? accessToken,
                CancellationToken cancellationToken = default)
        {
            return EnviarSolicitudAsync(
                HttpMethod.Get,
                "api/Publicidad/ListarTipoPersona",
                null,
                accessToken,
                cancellationToken);
        }

        // LISTAR TIPOS DE DOCUMENTO
        public Task<(HttpStatusCode StatusCode, string Content)>
            ListarTipoDocumentoAsync(
                string? accessToken,
                CancellationToken cancellationToken = default)
        {
            return EnviarSolicitudAsync(
                HttpMethod.Get,
                "api/Publicidad/ListarTipoDocumento",
                null,
                accessToken,
                cancellationToken);
        }



        // ==========================================
        // CONSULTAR DNI - RENIEC
        // ==========================================
        public Task<(HttpStatusCode StatusCode, string Content)>
            ConsultarDniAsync(
                string dni,
                string? accessToken,
                CancellationToken cancellationToken = default)
        {
            return EnviarSolicitudAsync(
                HttpMethod.Get,
                $"api/Publicidad/ConsultarDni/{Uri.EscapeDataString(dni)}",
                null,
                accessToken,
                cancellationToken);
        }

        // ==========================================
        // CONSULTAR RUC - SUNAT
        // ==========================================
        public Task<(HttpStatusCode StatusCode, string Content)>
            ConsultarRucAsync(
                string ruc,
                string? accessToken,
                CancellationToken cancellationToken = default)
        {
            return EnviarSolicitudAsync(
                HttpMethod.Get,
                $"api/Publicidad/ConsultarRuc/{Uri.EscapeDataString(ruc)}",
                null,
                accessToken,
                cancellationToken);
        }


        // ==========================================
        // LISTAR REGISTROS DE PERSONAS
        // ==========================================
        public Task<(HttpStatusCode StatusCode, string Content)>
            ListarRegistrosAsync(
                string? accessToken,
                CancellationToken cancellationToken = default)
        {
            return EnviarSolicitudAsync(
                HttpMethod.Get,
                "api/Publicidad/ListarRegistros",
                null,
                accessToken,
                cancellationToken);
        }


        // ==========================================
        // BUSCAR REGISTROS DE PERSONAS
        // ==========================================
        public Task<(HttpStatusCode StatusCode, string Content)>
            BuscarRegistrosAsync(
                string? dni,
                string? ruc,
                string? nombrePersona,
                string? nombreEmpresa,
                string? accessToken,
                CancellationToken cancellationToken = default)
        {
            var parametros = new Dictionary<string, string>();

            if (!string.IsNullOrWhiteSpace(dni))
                parametros.Add("dni", dni.Trim());

            if (!string.IsNullOrWhiteSpace(ruc))
                parametros.Add("ruc", ruc.Trim());

            if (!string.IsNullOrWhiteSpace(nombrePersona))
                parametros.Add("nombrePersona", nombrePersona.Trim());

            if (!string.IsNullOrWhiteSpace(nombreEmpresa))
                parametros.Add("nombreEmpresa", nombreEmpresa.Trim());

            string query = string.Join("&",
                parametros.Select(p =>
                    $"{Uri.EscapeDataString(p.Key)}={Uri.EscapeDataString(p.Value)}"));

            string endpoint = "api/Publicidad/BuscarRegistros";

            if (!string.IsNullOrEmpty(query))
                endpoint += $"?{query}";

            return EnviarSolicitudAsync(
                HttpMethod.Get,
                endpoint,
                null,
                accessToken,
                cancellationToken);
        }

        // REGISTRAR SOLICITUD DE PUBLICIDAD
        public Task<(HttpStatusCode StatusCode, string Content)>
            RegistrarSolicitudAsync(
                JsonElement model,
                string? accessToken,
                CancellationToken cancellationToken = default)
        {
            return EnviarSolicitudAsync(
                HttpMethod.Post,
                "api/Publicidad/RegistrarSolicitud",
                model,
                accessToken,
                cancellationToken);
        }


        // ==========================================
        // LISTAR REQUISITOS DEL CATÁLOGO DE PUBLICIDAD
        // ==========================================
        public Task<(HttpStatusCode StatusCode, string Content)>
            ListarRequisitosAsync(
                string? accessToken,
                CancellationToken cancellationToken = default)
        {
            return EnviarSolicitudAsync(
                HttpMethod.Get,
                "api/Publicidad/ListarCatalogoRequisitos",
                null,
                accessToken,
                cancellationToken);
        }


        // ==========================================
        // LISTAR SOLICITUDES DE PUBLICIDAD
        // ==========================================
        public Task<(HttpStatusCode StatusCode, string Content)>
            ObtenerSolicitudesAsync(
                string? accessToken,
                CancellationToken cancellationToken = default)
        {
            return EnviarSolicitudAsync(
                HttpMethod.Get,
                "api/Publicidad/ObtenerSolicitudes",
                null,
                accessToken,
                cancellationToken);
        }


        // ==========================================
        // OBTENER DETALLE DE UNA SOLICITUD
        // ==========================================
        public Task<(HttpStatusCode StatusCode, string Content)>
            ObtenerSolicitudAsync(
                int idSolicitudPub,
                string? accessToken,
                CancellationToken cancellationToken = default)
        {
            return EnviarSolicitudAsync(
                HttpMethod.Get,
                $"api/Publicidad/ObtenerSolicitud/{idSolicitudPub}",
                null,
                accessToken,
                cancellationToken);
        }











        // ==========================================
        // OBTENER DATOS PARA GENERAR RESOLUCIÓN
        // ==========================================
        public Task<(HttpStatusCode StatusCode, string Content)>
            ObtenerDatosParaResolucionAsync(
                int idSolicitudPub,
                string? accessToken,
                CancellationToken cancellationToken = default)
        {
            return EnviarSolicitudAsync(
                HttpMethod.Get,
                $"api/Publicidad/ObtenerDatosParaResolucion/{idSolicitudPub}",
                null,
                accessToken,
                cancellationToken);
        }

        // ==========================================
        // REGISTRAR RESOLUCIÓN GENERADA
        // ==========================================
        public Task<(HttpStatusCode StatusCode, string Content)>
            RegistrarResolucionAsync(
                JsonElement model,
                string? accessToken,
                CancellationToken cancellationToken = default)
        {
            return EnviarSolicitudAsync(
                HttpMethod.Post,
                "api/Publicidad/RegistrarResolucion",
                model,
                accessToken,
                cancellationToken);
        }

        // ==========================================
        // CONSULTAR RESOLUCIÓN POR SOLICITUD
        // ==========================================
        public Task<(HttpStatusCode StatusCode, string Content)>
            ObtenerResolucionPorSolicitudAsync(
                int idSolicitudPub,
                string? accessToken,
                CancellationToken cancellationToken = default)
        {
            return EnviarSolicitudAsync(
                HttpMethod.Get,
                $"api/Publicidad/ObtenerResolucionPorSolicitud/{idSolicitudPub}",
                null,
                accessToken,
                cancellationToken);
        }






        // ==========================================
        // REGISTRAR RESOLUCIÓN Y RECIBIR WORD
        // ==========================================
        public async Task<(
            HttpStatusCode StatusCode,
            byte[]? Archivo,
            string NombreArchivo,
            string Content)> RegistrarResolucionWordAsync(
                JsonElement model,
                string? accessToken,
                CancellationToken cancellationToken = default)
        {
            const string endpoint = "api/Publicidad/RegistrarResolucion";

            using var request = new HttpRequestMessage(HttpMethod.Post, endpoint);

            request.Content = JsonContent.Create(model);

            if (!string.IsNullOrWhiteSpace(accessToken))
            {
                request.Headers.Authorization =
                    new AuthenticationHeaderValue("Bearer", accessToken);
            }

            using var response = await _httpClient.SendAsync(
                request,
                cancellationToken);

            // Si el backend devuelve un error, leer el JSON como texto
            if (!response.IsSuccessStatusCode)
            {
                string contenido = await response.Content.ReadAsStringAsync(
                    cancellationToken);

                _logger.LogWarning(
                    "Error al generar resolución. Estado: {StatusCode}. Respuesta: {Content}",
                    (int)response.StatusCode,
                    contenido);

                return (
                    response.StatusCode,
                    null,
                    string.Empty,
                    contenido
                );
            }

            // Recibir los bytes del documento Word
            byte[] archivo = await response.Content.ReadAsByteArrayAsync(
                cancellationToken);

            if (archivo.Length == 0)
            {
                return (
                    HttpStatusCode.BadGateway,
                    null,
                    string.Empty,
                    "El servicio devolvió un documento vacío."
                );
            }

            // Obtener el nombre enviado por SISLICBACK
            string nombreArchivo =
                response.Content.Headers.ContentDisposition?.FileNameStar
                ?? response.Content.Headers.ContentDisposition?.FileName
                ?? "Resolucion_Publicidad.docx";

            nombreArchivo = nombreArchivo.Trim('"');

            _logger.LogInformation(
                "Resolución Word recibida correctamente. Archivo: {NombreArchivo}",
                nombreArchivo);

            return (
                response.StatusCode,
                archivo,
                nombreArchivo,
                string.Empty
            );
        }





        // ==========================================
        // MODIFICAR RESOLUCIÓN Y RECIBIR NUEVO WORD
        // ==========================================
        public async Task<(
            HttpStatusCode StatusCode,
            byte[]? Archivo,
            string NombreArchivo,
            string Content)> ModificarResolucionWordAsync(
                JsonElement model,
                string? accessToken,
                CancellationToken cancellationToken = default)
        {
            const string endpoint = "api/Publicidad/ModificarResolucion";

            using var request = new HttpRequestMessage(HttpMethod.Put, endpoint);

            request.Content = JsonContent.Create(model);

            if (!string.IsNullOrWhiteSpace(accessToken))
            {
                request.Headers.Authorization =
                    new AuthenticationHeaderValue("Bearer", accessToken);
            }

            using var response = await _httpClient.SendAsync(
                request,
                cancellationToken);

            // SI EL BACKEND DEVUELVE UN ERROR
            if (!response.IsSuccessStatusCode)
            {
                string contenido = await response.Content.ReadAsStringAsync(
                    cancellationToken);

                _logger.LogWarning(
                    "Error al modificar resolución. Estado: {StatusCode}. Respuesta: {Content}",
                    (int)response.StatusCode,
                    contenido);

                return (
                    response.StatusCode,
                    null,
                    string.Empty,
                    contenido
                );
            }

            // RECIBIR LOS BYTES DEL DOCUMENTO WORD
            byte[] archivo = await response.Content.ReadAsByteArrayAsync(
                cancellationToken);

            if (archivo.Length == 0)
            {
                return (
                    HttpStatusCode.BadGateway,
                    null,
                    string.Empty,
                    "El servicio devolvió un documento vacío."
                );
            }

            // OBTENER NOMBRE DEL ARCHIVO
            string nombreArchivo =
                response.Content.Headers.ContentDisposition?.FileNameStar
                ?? response.Content.Headers.ContentDisposition?.FileName
                ?? "Resolucion_Publicidad.docx";

            nombreArchivo = nombreArchivo.Trim('"');

            _logger.LogInformation(
                "Resolución modificada y Word recibido correctamente. Archivo: {NombreArchivo}",
                nombreArchivo);

            return (
                response.StatusCode,
                archivo,
                nombreArchivo,
                string.Empty
            );
        }


        public async Task<(
            HttpStatusCode StatusCode,
            byte[]? Archivo,
            string NombreArchivo,
            string Content)> DescargarWordResolucionAsync(
                int idSolicitudPub,
                string? accessToken,
                CancellationToken cancellationToken = default)
        {
            try
            {
                using var request = new HttpRequestMessage(
                    HttpMethod.Get,
                    $"api/Publicidad/DescargarWordResolucion/{idSolicitudPub}");

                if (!string.IsNullOrWhiteSpace(accessToken))
                {
                    request.Headers.Authorization =
                        new AuthenticationHeaderValue("Bearer", accessToken);
                }

                using var response = await _httpClient.SendAsync(
                    request,
                    HttpCompletionOption.ResponseHeadersRead,
                    cancellationToken);

                if (!response.IsSuccessStatusCode)
                {
                    var contenido = await response.Content.ReadAsStringAsync(
                        cancellationToken);

                    return (
                        response.StatusCode,
                        null,
                        string.Empty,
                        contenido
                    );
                }

                var archivo = await response.Content.ReadAsByteArrayAsync(
                    cancellationToken);

                if (archivo.Length == 0)
                {
                    return (
                        HttpStatusCode.InternalServerError,
                        null,
                        string.Empty,
                        "El documento Word recibido está vacío."
                    );
                }

                var nombreArchivo =
                    response.Content.Headers.ContentDisposition?.FileNameStar ??
                    response.Content.Headers.ContentDisposition?.FileName ??
                    $"Resolucion_{idSolicitudPub}.docx";

                nombreArchivo = nombreArchivo.Trim('"');

                return (
                    response.StatusCode,
                    archivo,
                    nombreArchivo,
                    string.Empty
                );
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                return (
                    HttpStatusCode.InternalServerError,
                    null,
                    string.Empty,
                    ex.Message
                );
            }
        }



        // ==========================================
        // ADJUNTAR PDF OFICIAL DE LA RESOLUCIÓN
        // ==========================================
        // ==========================================
        // ADJUNTAR PDF OFICIAL DE LA RESOLUCIÓN
        // ==========================================
        public async Task<(HttpStatusCode StatusCode, string Content)>
            AdjuntarPdfResolucionAsync(
                int idSolicitudPub,
                string numeroResolucionPub,
                string fechaResolucionPub,
                byte[] archivoPdf,
                string nombreArchivo,
                string usuarioEmision,
                string? accessToken,
                CancellationToken cancellationToken = default)
        {
            const string endpoint = "api/Publicidad/AdjuntarPdfResolucion";

            try
            {
                using var contenido = new MultipartFormDataContent();

                // IDENTIFICADOR DE LA SOLICITUD
                contenido.Add(
                    new StringContent(idSolicitudPub.ToString()),
                    "idSolicitudPub");

                // NÚMERO DE RESOLUCIÓN
                contenido.Add(
                    new StringContent(numeroResolucionPub),
                    "numeroResolucionPub");

                // FECHA DE RESOLUCIÓN
                contenido.Add(
                    new StringContent(fechaResolucionPub),
                    "fechaResolucionPub");

                // USUARIO QUE REALIZA LA EMISIÓN
                contenido.Add(
                    new StringContent(usuarioEmision),
                    "usuarioEmision");

                // ARCHIVO PDF
                var archivoContenido = new ByteArrayContent(archivoPdf);

                archivoContenido.Headers.ContentType =
                    new MediaTypeHeaderValue("application/pdf");

                contenido.Add(
                    archivoContenido,
                    "archivoPdf",
                    nombreArchivo);

                using var request = new HttpRequestMessage(
                    HttpMethod.Post,
                    endpoint);

                request.Content = contenido;

                if (!string.IsNullOrWhiteSpace(accessToken))
                {
                    request.Headers.Authorization =
                        new AuthenticationHeaderValue("Bearer", accessToken);
                }

                using var response = await _httpClient.SendAsync(
                    request,
                    cancellationToken);

                string respuesta = await response.Content.ReadAsStringAsync(
                    cancellationToken);

                _logger.LogInformation(
                    "Adjuntar PDF de resolución. Solicitud: {IdSolicitudPub}. Estado: {StatusCode}",
                    idSolicitudPub,
                    (int)response.StatusCode);

                return (response.StatusCode, respuesta);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                _logger.LogError(
                    ex,
                    "Error al enviar el PDF de la resolución. Solicitud: {IdSolicitudPub}",
                    idSolicitudPub);

                return (
                    HttpStatusCode.InternalServerError,
                    JsonSerializer.Serialize(new
                    {
                        exito = false,
                        mensaje = "Ocurrió un error al enviar el PDF de la resolución."
                    })
                );
            }
        }


        // ==========================================
        // VISUALIZAR PDF OFICIAL DE LA RESOLUCIÓN
        // ==========================================
        public async Task<(
            HttpStatusCode StatusCode,
            byte[]? ArchivoPdf,
            string? Content)> VerPdfResolucionAsync(
                int idSolicitudPub,
                string? accessToken,
                CancellationToken cancellationToken = default)
        {
            try
            {
                using var request = new HttpRequestMessage(
                    HttpMethod.Get,
                    $"api/Publicidad/VerPdfResolucion/{idSolicitudPub}");

                if (!string.IsNullOrWhiteSpace(accessToken))
                {
                    request.Headers.Authorization =
                        new AuthenticationHeaderValue("Bearer", accessToken);
                }

                _logger.LogInformation(
     "Consultando PDF de resolución. URL: {Url}",
     new Uri(_httpClient.BaseAddress!, request.RequestUri!).ToString());

                using var response = await _httpClient.SendAsync(
                    request,
                    HttpCompletionOption.ResponseHeadersRead,
                    cancellationToken);

                if (!response.IsSuccessStatusCode)
                {
                    string contenido = await response.Content.ReadAsStringAsync(
                        cancellationToken);

                    _logger.LogWarning(
                        "Error al obtener PDF. URL: {Url}. Estado: {StatusCode}. Respuesta: {Content}",
                        response.RequestMessage?.RequestUri,
                        (int)response.StatusCode,
                        contenido);

                    return (
                        response.StatusCode,
                        null,
                        contenido
                    );
                }

                byte[] archivoPdf = await response.Content.ReadAsByteArrayAsync(
                    cancellationToken);

                if (archivoPdf.Length == 0)
                {
                    return (
                        HttpStatusCode.BadGateway,
                        null,
                        "El PDF recibido está vacío."
                    );
                }

                return (
                    response.StatusCode,
                    archivoPdf,
                    null
                );
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                _logger.LogError(
                    ex,
                    "Error al obtener el PDF de la resolución. Solicitud: {IdSolicitudPub}",
                    idSolicitudPub);

                return (
                    HttpStatusCode.InternalServerError,
                    null,
                    ex.Message
                );
            }
        }




        // ==========================================
        // ANULAR TRÁMITE DE SOLICITUD DE PUBLICIDAD
        // ==========================================
        public Task<(HttpStatusCode StatusCode, string Content)>
            AnularSolicitudAsync(
                int idSolicitudPub,
                string motivoAnulacionPub,
                string usuarioAnulacionPub,
                string? accessToken,
                CancellationToken cancellationToken = default)
        {
            var model = JsonSerializer.SerializeToElement(new
            {
                MotivoAnulacionPub = motivoAnulacionPub,
                UsuarioAnulacionPub = usuarioAnulacionPub
            });

            return EnviarSolicitudAsync(
                HttpMethod.Put,
                $"api/Publicidad/AnularSolicitud/{idSolicitudPub}",
                model,
                accessToken,
                cancellationToken);
        }



        // ==========================================
        // GENERAR Y VISUALIZAR CERTIFICADO DE PUBLICIDAD
        // ==========================================
        public async Task<(
            HttpStatusCode StatusCode,
            byte[]? ArchivoPdf,
            string? Content)> GenerarCertificadoAsync(
                int idSolicitudPub,
                string? accessToken,
                CancellationToken cancellationToken = default)
        {
            try
            {
                using var request = new HttpRequestMessage(
                    HttpMethod.Get,
                    $"api/Publicidad/GenerarCertificado/{idSolicitudPub}");

                if (!string.IsNullOrWhiteSpace(accessToken))
                {
                    request.Headers.Authorization =
                        new AuthenticationHeaderValue("Bearer", accessToken);
                }

                using var response = await _httpClient.SendAsync(
                    request,
                    HttpCompletionOption.ResponseHeadersRead,
                    cancellationToken);

                if (!response.IsSuccessStatusCode)
                {
                    string contenido = await response.Content.ReadAsStringAsync(
                        cancellationToken);

                    _logger.LogWarning(
                        "Error al generar certificado. Solicitud: {IdSolicitudPub}. Estado: {StatusCode}. Respuesta: {Content}",
                        idSolicitudPub,
                        (int)response.StatusCode,
                        contenido);

                    return (
                        response.StatusCode,
                        null,
                        contenido
                    );
                }

                byte[] archivoPdf = await response.Content.ReadAsByteArrayAsync(
                    cancellationToken);

                if (archivoPdf.Length == 0)
                {
                    return (
                        HttpStatusCode.BadGateway,
                        null,
                        "El certificado PDF recibido está vacío."
                    );
                }

                return (
                    response.StatusCode,
                    archivoPdf,
                    null
                );
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                _logger.LogError(
                    ex,
                    "Error al generar el certificado. Solicitud: {IdSolicitudPub}",
                    idSolicitudPub);

                return (
                    HttpStatusCode.InternalServerError,
                    null,
                    "Ocurrió un error al generar el certificado."
                );
            }
        }


        // ==========================================
        // EMITIR CERTIFICADO FIRMADO Y REGISTRAR PAGO
        // ==========================================
        public async Task<(HttpStatusCode StatusCode, string Content)>
            EmitirCertificadoAsync(
                int idSolicitudPub,
                IFormFile archivoCertificadoFirmadoPub,
                IFormFile? archivoReciboPagoPub,
                string numeroReciboPub,
                decimal montoPagoPub,
                DateTime fechaPagoPub,
                string usuarioEmisionPub,
                string? accessToken,
                CancellationToken cancellationToken = default)
        {
            const string endpoint = "api/Publicidad/EmitirCertificado";

            try
            {
                using var contenido = new MultipartFormDataContent();

                // IDENTIFICADOR DE LA SOLICITUD
                contenido.Add(
                    new StringContent(idSolicitudPub.ToString()),
                    "IdSolicitudPub");

                // NÚMERO DE RECIBO
                contenido.Add(
                    new StringContent(numeroReciboPub),
                    "NumeroReciboPub");

                // MONTO DEL PAGO
                contenido.Add(
                    new StringContent(
                        montoPagoPub.ToString(
                            System.Globalization.CultureInfo.InvariantCulture)),
                    "MontoPagoPub");

                // FECHA DEL PAGO
                contenido.Add(
                    new StringContent(fechaPagoPub.ToString("yyyy-MM-dd")),
                    "FechaPagoPub");

                // USUARIO QUE REALIZA LA EMISIÓN
                contenido.Add(
                    new StringContent(usuarioEmisionPub),
                    "UsuarioEmisionPub");

                // CERTIFICADO FIRMADO
                var certificadoContenido = new StreamContent(
                    archivoCertificadoFirmadoPub.OpenReadStream());

                certificadoContenido.Headers.ContentType =
                    new MediaTypeHeaderValue("application/pdf");

                contenido.Add(
                    certificadoContenido,
                    "ArchivoCertificadoFirmadoPub",
                    archivoCertificadoFirmadoPub.FileName);

                // RECIBO DE PAGO (OPCIONAL)
                if (archivoReciboPagoPub != null &&
                    archivoReciboPagoPub.Length > 0)
                {
                    var reciboContenido = new StreamContent(
                        archivoReciboPagoPub.OpenReadStream());

                    reciboContenido.Headers.ContentType =
                        new MediaTypeHeaderValue("application/pdf");

                    contenido.Add(
                        reciboContenido,
                        "ArchivoReciboPagoPub",
                        archivoReciboPagoPub.FileName);
                }

                // CREAR SOLICITUD HTTP
                using var request = new HttpRequestMessage(
                    HttpMethod.Post,
                    endpoint);

                request.Content = contenido;

                if (!string.IsNullOrWhiteSpace(accessToken))
                {
                    request.Headers.Authorization =
                        new AuthenticationHeaderValue("Bearer", accessToken);
                }

                // ENVIAR A SISLICBACK
                using var response = await _httpClient.SendAsync(
                    request,
                    cancellationToken);

                string respuesta = await response.Content.ReadAsStringAsync(
                    cancellationToken);

                _logger.LogInformation(
                    "Emisión de certificado. Solicitud: {IdSolicitudPub}. Estado: {StatusCode}",
                    idSolicitudPub,
                    (int)response.StatusCode);

                return (response.StatusCode, respuesta);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                _logger.LogError(
                    ex,
                    "Error al enviar certificado firmado y recibo de pago. Solicitud: {IdSolicitudPub}",
                    idSolicitudPub);

                return (
                    HttpStatusCode.InternalServerError,
                    JsonSerializer.Serialize(new
                    {
                        exito = false,
                        mensaje = "Ocurrió un error al enviar los archivos para emitir el certificado."
                    })
                );
            }
        }


        // ==========================================
        // VISUALIZAR DOCUMENTOS DEL CERTIFICADO EMITIDO
        // ==========================================
        public async Task<(
            HttpStatusCode StatusCode,
            byte[]? ArchivoPdf,
            string? Content)> VerDocumentoCertificadoAsync(
                int idSolicitudPub,
                string tipoDocumento,
                string? accessToken,
                CancellationToken cancellationToken = default)
        {
            try
            {
                using var request = new HttpRequestMessage(
                    HttpMethod.Get,
                    $"api/Publicidad/VerDocumentoCertificado/{idSolicitudPub}/{Uri.EscapeDataString(tipoDocumento)}");

                if (!string.IsNullOrWhiteSpace(accessToken))
                {
                    request.Headers.Authorization =
                        new AuthenticationHeaderValue("Bearer", accessToken);
                }

                using var response = await _httpClient.SendAsync(
                    request,
                    HttpCompletionOption.ResponseHeadersRead,
                    cancellationToken);

                if (!response.IsSuccessStatusCode)
                {
                    string contenido = await response.Content.ReadAsStringAsync(
                        cancellationToken);

                    _logger.LogWarning(
                        "Error al obtener documento del certificado. Solicitud: {IdSolicitudPub}. Tipo: {TipoDocumento}. Estado: {StatusCode}. Respuesta: {Content}",
                        idSolicitudPub,
                        tipoDocumento,
                        (int)response.StatusCode,
                        contenido);

                    return (
                        response.StatusCode,
                        null,
                        contenido
                    );
                }

                byte[] archivoPdf = await response.Content.ReadAsByteArrayAsync(
                    cancellationToken);

                if (archivoPdf.Length == 0)
                {
                    return (
                        HttpStatusCode.BadGateway,
                        null,
                        "El documento PDF recibido está vacío."
                    );
                }

                return (
                    response.StatusCode,
                    archivoPdf,
                    null
                );
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                _logger.LogError(
                    ex,
                    "Error al visualizar documento del certificado. Solicitud: {IdSolicitudPub}. Tipo: {TipoDocumento}",
                    idSolicitudPub,
                    tipoDocumento);

                return (
                    HttpStatusCode.InternalServerError,
                    null,
                    "Ocurrió un error al obtener el documento."
                );
            }
        }

        // ==========================================
        // ANULAR CERTIFICADO DE PUBLICIDAD
        // ==========================================
        public Task<(HttpStatusCode StatusCode, string Content)>
            AnularCertificadoAsync(
                int idSolicitudPub,
                string motivoAnulacion,
                string usuarioAnulacion,
                string? accessToken,
                CancellationToken cancellationToken = default)
        {
            var model = JsonSerializer.SerializeToElement(new
            {
                IdSolicitudPub = idSolicitudPub,
                UsuarioAnulacion = usuarioAnulacion,
                MotivoAnulacion = motivoAnulacion
            });

            return EnviarSolicitudAsync(
                HttpMethod.Post,
                "api/Publicidad/AnularCertificado",
                model,
                accessToken,
                cancellationToken);
        }

    }
}
