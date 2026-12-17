using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.Http;

namespace SISFRONT.Services.Publicidad
{
    public interface IPublicidadApiService
    {
        // REGISTRAR
        Task<(HttpStatusCode StatusCode, string Content)>
            RegistrarPersonaAsync(
                JsonElement model,
                string? accessToken,
                CancellationToken cancellationToken = default);

        // EDITAR
        Task<(HttpStatusCode StatusCode, string Content)>
            EditarPersonaAsync(
                int idSolicitante,
                JsonElement model,
                string? accessToken,
                CancellationToken cancellationToken = default);

        // ELIMINAR
        Task<(HttpStatusCode StatusCode, string Content)>
            EliminarPersonaAsync(
                int idSolicitante,
                string? accessToken,
                CancellationToken cancellationToken = default);


        Task<(HttpStatusCode StatusCode, string Content)>
    ListarTipoPersonaAsync(
        string? accessToken,
        CancellationToken cancellationToken = default);

        Task<(HttpStatusCode StatusCode, string Content)>
            ListarTipoDocumentoAsync(
                string? accessToken,
                CancellationToken cancellationToken = default);

        // CONSULTAR DNI
        Task<(HttpStatusCode StatusCode, string Content)>
            ConsultarDniAsync(
                string dni,
                string? accessToken,
                CancellationToken cancellationToken = default);

        // CONSULTAR RUC
        Task<(HttpStatusCode StatusCode, string Content)>
            ConsultarRucAsync(
                string ruc,
                string? accessToken,
                CancellationToken cancellationToken = default);


        // LISTAR REGISTROS
        Task<(HttpStatusCode StatusCode, string Content)>
            ListarRegistrosAsync(
                string? accessToken,
                CancellationToken cancellationToken = default);

        // BUSCAR REGISTROS
        Task<(HttpStatusCode StatusCode, string Content)>
            BuscarRegistrosAsync(
                string? dni,
                string? ruc,
                string? nombrePersona,
                string? nombreEmpresa,
                string? accessToken,
                CancellationToken cancellationToken = default);

        // REGISTRAR SOLICITUD DE PUBLICIDAD
        Task<(HttpStatusCode StatusCode, string Content)>
            RegistrarSolicitudAsync(
                JsonElement model,
                string? accessToken,
                CancellationToken cancellationToken = default);


        // LISTAR REQUISITOS DEL CATÁLOGO DE PUBLICIDAD
        Task<(HttpStatusCode StatusCode, string Content)>
            ListarRequisitosAsync(
                string? accessToken,
                CancellationToken cancellationToken = default);


        // ==========================================
        // LISTAR SOLICITUDES DE PUBLICIDAD
        // ==========================================
        Task<(HttpStatusCode StatusCode, string Content)>
            ObtenerSolicitudesAsync(
                string? accessToken,
                CancellationToken cancellationToken = default);

        // ==========================================
        // OBTENER DETALLE DE UNA SOLICITUD
        // ==========================================
        Task<(HttpStatusCode StatusCode, string Content)>
            ObtenerSolicitudAsync(
                int idSolicitudPub,
                string? accessToken,
                CancellationToken cancellationToken = default);










        // ==========================================
        // OBTENER DATOS PARA GENERAR RESOLUCIÓN
        // ==========================================
        Task<(HttpStatusCode StatusCode, string Content)>
            ObtenerDatosParaResolucionAsync(
                int idSolicitudPub,
                string? accessToken,
                CancellationToken cancellationToken = default);

        // ==========================================
        // REGISTRAR RESOLUCIÓN GENERADA
        // ==========================================
        Task<(HttpStatusCode StatusCode, string Content)>
            RegistrarResolucionAsync(
                JsonElement model,
                string? accessToken,
                CancellationToken cancellationToken = default);

        // ==========================================
        // CONSULTAR RESOLUCIÓN POR SOLICITUD
        // ==========================================
        Task<(HttpStatusCode StatusCode, string Content)>
            ObtenerResolucionPorSolicitudAsync(
                int idSolicitudPub,
                string? accessToken,
                CancellationToken cancellationToken = default);




        Task<(
    HttpStatusCode StatusCode,
    byte[]? Archivo,
    string NombreArchivo,
    string Content)> RegistrarResolucionWordAsync(
        JsonElement model,
        string? accessToken,
        CancellationToken cancellationToken = default);



        // ==========================================
        // MODIFICAR RESOLUCIÓN Y RECIBIR NUEVO WORD
        // ==========================================
        Task<(
            HttpStatusCode StatusCode,
            byte[]? Archivo,
            string NombreArchivo,
            string Content)> ModificarResolucionWordAsync(
                JsonElement model,
                string? accessToken,
                CancellationToken cancellationToken = default);


        Task<(
    HttpStatusCode StatusCode,
    byte[]? Archivo,
    string NombreArchivo,
    string Content)> DescargarWordResolucionAsync(
        int idSolicitudPub,
        string? accessToken,
        CancellationToken cancellationToken = default);



        // ==========================================
        // ADJUNTAR PDF OFICIAL DE LA RESOLUCIÓN
        // ==========================================
        Task<(HttpStatusCode StatusCode, string Content)>
    AdjuntarPdfResolucionAsync(
        int idSolicitudPub,
        string numeroResolucionPub,
        string fechaResolucionPub,
        byte[] archivoPdf,
        string nombreArchivo,
        string usuarioEmision,
        string? accessToken,
        CancellationToken cancellationToken = default);



        Task<(HttpStatusCode StatusCode, byte[]? ArchivoPdf, string? Content)>
    VerPdfResolucionAsync(
        int idSolicitudPub,
        string? accessToken,
        CancellationToken cancellationToken = default);


        // ==========================================
        // ANULAR TRÁMITE DE SOLICITUD DE PUBLICIDAD
        // ==========================================
        Task<(HttpStatusCode StatusCode, string Content)>
     AnularSolicitudAsync(
         int idSolicitudPub,
         string motivoAnulacionPub,
         string usuarioAnulacionPub,
         string? accessToken,
         CancellationToken cancellationToken = default);


        // ==========================================
        // GENERAR Y VISUALIZAR CERTIFICADO DE PUBLICIDAD
        // ==========================================
        Task<(
            HttpStatusCode StatusCode,
            byte[]? ArchivoPdf,
            string? Content)> GenerarCertificadoAsync(
                int idSolicitudPub,
                string? accessToken,
                CancellationToken cancellationToken = default);

        // ==========================================
        // EMITIR CERTIFICADO FIRMADO Y REGISTRAR PAGO
        // ==========================================
        Task<(HttpStatusCode StatusCode, string Content)>
            EmitirCertificadoAsync(
                int idSolicitudPub,
                IFormFile archivoCertificadoFirmadoPub,
                IFormFile archivoReciboPagoPub,
                string numeroReciboPub,
                decimal montoPagoPub,
                DateTime fechaPagoPub,
                string usuarioEmisionPub,
                string? accessToken,
                CancellationToken cancellationToken = default);

        // ==========================================
        // VISUALIZAR DOCUMENTOS DEL CERTIFICADO EMITIDO
        // ==========================================
        Task<(
            HttpStatusCode StatusCode,
            byte[]? ArchivoPdf,
            string? Content)> VerDocumentoCertificadoAsync(
                int idSolicitudPub,
                string tipoDocumento,
                string? accessToken,
                CancellationToken cancellationToken = default);


        // ==========================================
        // ANULAR CERTIFICADO DE PUBLICIDAD
        // ==========================================
        Task<(HttpStatusCode StatusCode, string Content)>
            AnularCertificadoAsync(
                int idSolicitudPub,
                string motivoAnulacion,
                string usuarioAnulacion,
                string? accessToken,
                CancellationToken cancellationToken = default);

    }
}