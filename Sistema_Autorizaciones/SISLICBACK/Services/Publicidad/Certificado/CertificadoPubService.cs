
using Microsoft.AspNetCore.Hosting;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using SISLICBACK.Model.Publicidad.Certificado;
using SISLICBACK.Services.Publicidad.Resolucion;
using System.Data;

namespace SISLICBACK.Services.Publicidad.Certificado
{
    public class CertificadoPubService
    {
        private readonly ResolucionPubService _resolucionPubService;
        private readonly IWebHostEnvironment _environment;
        private readonly ILogger<CertificadoPubService> _logger;
        private readonly IConfiguration _configuration;

        public CertificadoPubService(
            ResolucionPubService resolucionPubService,
            IWebHostEnvironment environment,
            ILogger<CertificadoPubService> logger, IConfiguration configuration)
        {
            _resolucionPubService = resolucionPubService;
            _environment = environment;
            _logger = logger;
            _configuration = configuration;
        }

        // =========================================================
        // GENERAR CERTIFICADO PDF
        // =========================================================
        public async Task<(bool Exito, string Mensaje, byte[]? ArchivoPdf)>
            GenerarCertificado(int idSolicitudPub)
        {
            try
            {
                if (idSolicitudPub <= 0)
                {
                    return (false, "El identificador de la solicitud no es válido.", null);
                }

                // OBTENER DATOS DE LA RESOLUCIÓN
                var resolucion = await _resolucionPubService
                    .ObtenerResolucionPorSolicitud(idSolicitudPub);

                if (resolucion == null)
                {
                    return (false, "No se encontró la resolución de esta solicitud.", null);
                }

                // VALIDAR ESTADO DE LA RESOLUCIÓN
                if (!string.Equals(
                    resolucion.TipoResolucionPub,
                    "PROCEDENTE",
                    StringComparison.OrdinalIgnoreCase))
                {
                    return (false, "Solo se pueden generar certificados para resoluciones procedentes.", null);
                }

                if (!string.Equals(
                    resolucion.EstadoResolucionPub,
                    "ATENDIDO",
                    StringComparison.OrdinalIgnoreCase))
                {
                    return (false, "La resolución todavía no se encuentra atendida.", null);
                }

                if (string.IsNullOrWhiteSpace(resolucion.NumeroAutorizacionPub))
                {
                    return (false, "La resolución no tiene un número de autorización asignado.", null);
                }

                // OBTENER DATOS DE LA SOLICITUD
                var datos = await _resolucionPubService
                    .ObtenerDatosParaResolucion(idSolicitudPub);

                if (datos == null)
                {
                    return (false, "No se encontraron los datos de la solicitud.", null);
                }

                // UBICACIÓN DE LA PLANTILLA PNG
                string rutaPlantilla = Path.Combine(
                    _environment.ContentRootPath,
                    "document",
                    "Publicidad",
                    "Certificados",
                    "marco_certificado.png"
                );

                if (!File.Exists(rutaPlantilla))
                {
                    return (false, "No se encontró la plantilla PNG del certificado.", null);
                }

                byte[] imagenFondo = await File.ReadAllBytesAsync(rutaPlantilla);



                // PREPARAR DATOS DEL CERTIFICADO
                var modelo = new MostrarDatosPubModel
                {
                    NumeroAutorizacionPub =
                        resolucion.NumeroAutorizacionPub,

                    NumeroResolucionPub =
                        resolucion.NumeroResolucionPub ?? string.Empty,

                    NumeroExpedientePub =
                        datos.NumeroExpedientePub,

                    NombreTitular =
                        !string.IsNullOrWhiteSpace(datos.EmpresaDenominacion)
                            ? datos.EmpresaDenominacion
                            : datos.Nombre,

                    TipoDocumento =
                        !string.IsNullOrWhiteSpace(datos.NroRuc)
                            ? "RUC"
                            : "DNI",

                    NumeroDocumento =
                        !string.IsNullOrWhiteSpace(datos.NroRuc)
                            ? datos.NroRuc
                            : datos.NroDni,

                    DireccionGeograficaPub =
                        datos.DireccionGeograficaPub,

                    LeyendaPub =
                        datos.LeyendaPub,

                    UbicacionFisicaPub =
                        datos.UbicacionFisicaPub,

                    TipologiaPublicidadPub =
                        datos.TipologiaPublicidadPub,

                    ClasificacionTecnicaPub =
                        datos.ClasificacionTecnicaPub,

                    MaterialPredominantePub =
                        datos.MaterialPredominantePub,

                    MedidaBasePub =
                        datos.MedidaBasePub,

                    MedidaAlturaPub =
                        datos.MedidaAlturaPub,

                    MedidaAreaPub =
                        datos.MedidaAreaPub,

                    NumeroCarasPub =
                        datos.NumeroCarasPub,

                    TipoTemporalidadPub =
                        datos.TipoTemporalidadPub,

                    FechaInicioTemporalidadPub =
                        datos.FechaInicioTemporalidadPub,

                    FechaFinalTemporalidadPub =
                        datos.FechaFinalTemporalidadPub,

                    FechaEmisionSistemaPub =
                        resolucion.FechaEmisionSistemaPub?.ToString("dd/MM/yyyy")
                        ?? string.Empty
                };


                // GENERAR PDF
                byte[] archivoPdf = Document.Create(document =>
                {
                    document.Page(page =>
                    {
                        page.Size(PageSizes.A4.Landscape());
                        page.Margin(0);
                        page.PageColor(Colors.White);

                        // PLANTILLA GRÁFICA COMO FONDO
                        page.Background()
                            .Image(imagenFondo)
                            .FitArea();

                        // CONTENIDO DEL CERTIFICADO
                        page.Content()
                            .PaddingHorizontal(65)
                            .PaddingTop(10)
                            .PaddingBottom(45)
                            .Column(column =>
                            {
                                // ESPACIADO GENERAL
                                column.Spacing(5);

                                // ENCABEZADO INSTITUCIONAL CON LOGOTIPO
                                // ENCABEZADO: RECUADRO DE AUTORIZACIÓN
                                column.Item()
                                    .Height(125)
                                    .AlignRight()
                                    .AlignTop()
                                    .PaddingTop(50)
                                    .Width(155)
                                    .Border(1)
                                    .BorderColor(Colors.Blue.Medium)
                                    .Padding(5)
                                    .Column(datos =>
                                    {
                                        datos.Spacing(3);

                                        datos.Item()
                                            .AlignCenter()
                                            .Text("AUTORIZACIÓN")
                                            .FontSize(15)
                                            .Bold();

                                        datos.Item()
                                            .AlignCenter()
                                            .Text($"N.° {modelo.NumeroAutorizacionPub}")
                                            .FontSize(11)
                                            .Bold();

                                        datos.Item()
                                            .AlignCenter()
                                            .Text($"RES. N.° {modelo.NumeroResolucionPub}")
                                            .FontSize(8);

                                        datos.Item()
                                            .AlignCenter()
                                            .Text($"EXP. N.° {modelo.NumeroExpedientePub}")
                                            .FontSize(8);
                                    });



                                column.Item().PaddingTop(8);


                                // TEXTO INTRODUCTORIO DEL CERTIFICADO
                                column.Item()
                                    .PaddingTop(60)
                                    .PaddingHorizontal(15)
                                    .AlignCenter()
                                    .Text(text =>
                                    {
                                        text.DefaultTextStyle(x => x.FontSize(12));

                                        text.Span("Habiendo cumplido con los requisitos para obtener la ");

                                        text.Span("AUTORIZACIÓN DE INSTALACIÓN DEL ELEMENTO DE PUBLICIDAD EXTERIOR")
                                            .Bold();

                                        text.Span(", de acuerdo a la Ord. Municipal N° 2682-MML, Ord. 642-MDA, Ley 27972, se concede el presente certificado a:");
                                    });

                                column.Item().PaddingTop(5);

                                // NOMBRE DEL TITULAR
                                column.Item()
                                    .PaddingBottom(15) // Antes 12
                                    .AlignCenter()
                                    .Text(modelo.NombreTitular?.ToUpperInvariant() ?? "")
                                    .FontFamily("Times New Roman")
                                    .FontSize(15)
                                    .Bold();

                                // UBICACIÓN GEOGRÁFICA
                                column.Item()
                                    .PaddingBottom(3)
                                    .Text(text =>
                                    {
                                        text.DefaultTextStyle(x => x.FontSize(10));
                                        text.Span("UBICACIÓN GEOGRÁFICA: ").Bold();
                                        text.Span(modelo.DireccionGeograficaPub ?? "");
                                    });

                                // DOCUMENTO Y UBICACIÓN FÍSICA EN UNA MISMA FILA
                                column.Item()
                                    .PaddingBottom(3)
                                    .Row(row =>
                                    {
                                        row.RelativeItem().Text(text =>
                                        {
                                            text.DefaultTextStyle(x => x.FontSize(10));
                                            text.Span($"{modelo.TipoDocumento}: ").Bold();
                                            text.Span(modelo.NumeroDocumento ?? "");
                                        });

                                        row.RelativeItem().Text(text =>
                                        {
                                            text.DefaultTextStyle(x => x.FontSize(10));
                                            text.Span("UBICACIÓN FÍSICA: ").Bold();
                                            text.Span(modelo.UbicacionFisicaPub ?? "");
                                        });
                                    });

                                // LEYENDA
                                column.Item()
                                    .PaddingBottom(3)
                                    .Text(text =>
                                    {
                                        text.DefaultTextStyle(x => x.FontSize(10));
                                        text.Span("LEYENDA: ").Bold();
                                        text.Span(modelo.LeyendaPub ?? "");
                                    });

                                // CLASIFICACIÓN, TIPO Y MATERIAL EN UNA MISMA FILA
                                column.Item()
                                    .PaddingBottom(3)
                                    .Row(row =>
                                    {
                                        row.RelativeItem().Text(text =>
                                        {
                                            text.DefaultTextStyle(x => x.FontSize(10));
                                            text.Span("CLASIFICACIÓN: ").Bold();
                                            text.Span(modelo.ClasificacionTecnicaPub ?? "");
                                        });

                                        row.RelativeItem().Text(text =>
                                        {
                                            text.DefaultTextStyle(x => x.FontSize(10));
                                            text.Span("TIPO: ").Bold();
                                            text.Span(modelo.TipologiaPublicidadPub ?? "");
                                        });

                                        row.RelativeItem().Text(text =>
                                        {
                                            text.DefaultTextStyle(x => x.FontSize(10));
                                            text.Span("MATERIAL: ").Bold();
                                            text.Span(modelo.MaterialPredominantePub ?? "");
                                        });
                                    });

                                // DIMENSIONES Y NÚMERO DE CARAS EN UNA MISMA FILA
                                column.Item()
                                    .Row(row =>
                                    {
                                        row.RelativeItem().Text(text =>
                                        {
                                            text.DefaultTextStyle(x => x.FontSize(10));
                                            text.Span("DIMENSIONES: ").Bold();
                                            text.Span($"{modelo.MedidaBasePub} x {modelo.MedidaAlturaPub} = {modelo.MedidaAreaPub} m²");
                                        });

                                        row.RelativeItem().Text(text =>
                                        {
                                            text.DefaultTextStyle(x => x.FontSize(10));
                                            text.Span("CARA (S): ").Bold();
                                            text.Span($"{modelo.NumeroCarasPub}");
                                        });
                                    });

                                column.Item().PaddingTop(25);

                                // VIGENCIA
                                column.Item()
                                    .Row(row =>
                                    {
                                        row.ConstantItem(55)
                                            .Text("VIGENCIA")
                                            .FontSize(10)
                                            .Bold();

                                        row.ConstantItem(12)
                                            .Text(":")
                                            .FontSize(10)
                                            .Bold();

                                        row.RelativeItem()
                                            .Text(modelo.TipoTemporalidadPub ?? "")
                                            .FontSize(10);
                                    });

                                // FECHA DE INICIO
                                string fechaInicio = "";

                                if (modelo.TipoTemporalidadPub == "INDEFINIDO")
                                {
                                    fechaInicio = DateTime.Parse(modelo.FechaEmisionSistemaPub!)
                                        .ToString("dd 'de' MMMM 'de' yyyy",
                                            new System.Globalization.CultureInfo("es-PE"));
                                }
                                else if (!string.IsNullOrWhiteSpace(modelo.FechaInicioTemporalidadPub))
                                {
                                    fechaInicio = DateTime.Parse(modelo.FechaInicioTemporalidadPub)
                                        .ToString("dd 'de' MMMM 'de' yyyy",
                                            new System.Globalization.CultureInfo("es-PE"));
                                }

                                if (!string.IsNullOrWhiteSpace(fechaInicio))
                                {
                                    column.Item()
                                        .Row(row =>
                                        {
                                            row.ConstantItem(55)
                                                .Text("F. INICIO")
                                                .FontSize(10)
                                                .Bold();

                                            row.ConstantItem(12)
                                                .Text(":")
                                                .FontSize(10)
                                                .Bold();

                                            row.RelativeItem()
                                                .Text(fechaInicio)
                                                .FontSize(10);
                                        });
                                }

                                // FECHA DE FINALIZACIÓN Y FECHA DE EMISIÓN
                                column.Item()
                                    .Row(row =>
                                    {
                                        // FECHA DE FINALIZACIÓN
                                        row.ConstantItem(55)
                                            .Text(text =>
                                            {
                                                text.DefaultTextStyle(x => x.FontSize(10));

                                                if (!string.IsNullOrWhiteSpace(modelo.FechaFinalTemporalidadPub))
                                                {
                                                    text.Span("F. FIN").Bold();
                                                }
                                            });

                                        row.ConstantItem(12)
                                            .Text(text =>
                                            {
                                                text.DefaultTextStyle(x => x.FontSize(10));

                                                if (!string.IsNullOrWhiteSpace(modelo.FechaFinalTemporalidadPub))
                                                {
                                                    text.Span(":").Bold();
                                                }
                                            });

                                        row.RelativeItem()
                                            .Text(text =>
                                            {
                                                text.DefaultTextStyle(x => x.FontSize(10));

                                                if (!string.IsNullOrWhiteSpace(modelo.FechaFinalTemporalidadPub))
                                                {
                                                    text.Span(DateTime.Parse(modelo.FechaFinalTemporalidadPub)
                                                        .ToString("dd 'de' MMMM 'de' yyyy",
                                                            new System.Globalization.CultureInfo("es-PE")));
                                                }
                                            });

                                        // FECHA DE EMISIÓN (EXTREMO DERECHO)
                                        row.AutoItem()
                                            .AlignRight()
                                            .TranslateX(-35)
                                            .Text($"Ate, {DateTime.Parse(modelo.FechaEmisionSistemaPub!).ToString("dd 'de' MMMM 'de' yyyy", new System.Globalization.CultureInfo("es-PE"))}")
                                            .FontSize(10)
                                            .Bold();
                                    });



                            });

                    });
                }).GeneratePdf();


                return (
                    true,
                    "El certificado se generó correctamente.",
                    archivoPdf
                );
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Error al generar el certificado de la solicitud {IdSolicitudPub}",
                    idSolicitudPub
                );

                return (
                    false,
                    "Ocurrió un error al generar el certificado.",
                    null
                );
            }
        }



        public async Task<(bool Exito, string Mensaje)> RegistrarEmisionCertificado(
            EmitirCertificadoPubModel model)
        {
            try
            {
                // =====================================================
                // 1. VALIDACIONES GENERALES
                // =====================================================

                if (model == null)
                {
                    return (false, "No se recibieron los datos de emisión.");
                }

                if (model.IdSolicitudPub <= 0)
                {
                    return (false, "El identificador de la solicitud no es válido.");
                }

                if (model.ArchivoCertificadoFirmadoPub == null ||
                    model.ArchivoCertificadoFirmadoPub.Length == 0)
                {
                    return (false, "Debe adjuntar el certificado firmado.");
                }


                if (string.IsNullOrWhiteSpace(model.NumeroReciboPub) ||
                    model.NumeroReciboPub.Trim().Length > 50)
                {
                    return (false, "El número de recibo es obligatorio y no debe superar los 50 caracteres.");
                }

                if (model.MontoPagoPub <= 0 ||
                    model.MontoPagoPub > 99999999.99m ||
                    decimal.Round(model.MontoPagoPub, 2) != model.MontoPagoPub)
                {
                    return (false, "El monto de pago no es válido.");
                }

                if (model.FechaPagoPub == default)
                {
                    return (false, "La fecha de pago es obligatoria.");
                }

                if (string.IsNullOrWhiteSpace(model.UsuarioEmisionPub) ||
                    model.UsuarioEmisionPub.Trim().Length > 200)
                {
                    return (false, "El usuario de emisión no es válido.");
                }

                // =====================================================
                // 2. VALIDAR ARCHIVOS PDF
                // =====================================================


                // =====================================================
                // 2. VALIDAR ARCHIVOS
                // =====================================================

                // CERTIFICADO FIRMADO (OBLIGATORIO)
                var certificado = model.ArchivoCertificadoFirmadoPub!;

                string nombreCertificado =
                    Path.GetFileName(certificado.FileName);

                if (string.IsNullOrWhiteSpace(nombreCertificado) ||
                    nombreCertificado.Length > 255)
                {
                    return (false, "El nombre del certificado no es válido.");
                }

                if (!string.Equals(
                    Path.GetExtension(nombreCertificado),
                    ".pdf",
                    StringComparison.OrdinalIgnoreCase))
                {
                    return (false, "El certificado firmado debe ser un archivo PDF.");
                }

                // RECIBO DE PAGO (OPCIONAL)
                var recibo = model.ArchivoReciboPagoPub;

                string nombreRecibo = string.Empty;
                byte[]? archivoRecibo = null;

                if (recibo != null && recibo.Length > 0)
                {
                    nombreRecibo = Path.GetFileName(recibo.FileName);

                    if (string.IsNullOrWhiteSpace(nombreRecibo) ||
                        nombreRecibo.Length > 255)
                    {
                        return (false, "El nombre del recibo no es válido.");
                    }

                    string extensionRecibo =
                        Path.GetExtension(nombreRecibo).ToLowerInvariant();

                    string[] extensionesPermitidas =
                    {
        ".pdf",
        ".png",
        ".jpg",
        ".jpeg",
        ".webp"
    };

                    if (!extensionesPermitidas.Contains(extensionRecibo))
                    {
                        return (
                            false,
                            "El voucher debe ser PDF, PNG, JPG, JPEG o WEBP."
                        );
                    }

                    using var msRecibo = new MemoryStream();
                    await recibo.CopyToAsync(msRecibo);
                    archivoRecibo = msRecibo.ToArray();

                    bool voucherValido = extensionRecibo switch
                    {
                        ".pdf" =>
                            archivoRecibo.Length >= 5 &&
                            System.Text.Encoding.ASCII.GetString(
                                archivoRecibo, 0, 5) == "%PDF-",

                        ".png" =>
                            archivoRecibo.Length >= 8 &&
                            archivoRecibo[0] == 0x89 &&
                            archivoRecibo[1] == 0x50 &&
                            archivoRecibo[2] == 0x4E &&
                            archivoRecibo[3] == 0x47 &&
                            archivoRecibo[4] == 0x0D &&
                            archivoRecibo[5] == 0x0A &&
                            archivoRecibo[6] == 0x1A &&
                            archivoRecibo[7] == 0x0A,

                        ".jpg" or ".jpeg" =>
                            archivoRecibo.Length >= 3 &&
                            archivoRecibo[0] == 0xFF &&
                            archivoRecibo[1] == 0xD8 &&
                            archivoRecibo[2] == 0xFF,

                        ".webp" =>
                            archivoRecibo.Length >= 12 &&
                            System.Text.Encoding.ASCII.GetString(
                                archivoRecibo, 0, 4) == "RIFF" &&
                            System.Text.Encoding.ASCII.GetString(
                                archivoRecibo, 8, 4) == "WEBP",

                        _ => false
                    };

                    if (!voucherValido)
                    {
                        return (
                            false,
                            "El contenido del voucher no corresponde a un archivo válido del formato seleccionado."
                        );
                    }
                }

                // LEER CERTIFICADO FIRMADO
                byte[] archivoCertificado;

                using (var msCertificado = new MemoryStream())
                {
                    await certificado.CopyToAsync(msCertificado);
                    archivoCertificado = msCertificado.ToArray();
                }

                // VALIDAR FIRMA PDF DEL CERTIFICADO
                if (archivoCertificado.Length < 5 ||
                    System.Text.Encoding.ASCII.GetString(
                        archivoCertificado, 0, 5) != "%PDF-")
                {
                    return (
                        false,
                        "El certificado firmado no contiene un archivo PDF válido."
                    );
                }

                // =====================================================
                // 3. CONEXIÓN SQL
                // =====================================================

                string? cadenaConexion =
                    _configuration["ConexionSQL:Licencia:Conexion"];

                if (string.IsNullOrWhiteSpace(cadenaConexion))
                {
                    return (false, "No se encontró la cadena de conexión.");
                }

                using var conexion = new SqlConnection(cadenaConexion);
                await conexion.OpenAsync();

                using var transaccion =
                    (SqlTransaction)await conexion.BeginTransactionAsync(
                        IsolationLevel.Serializable);

                try
                {
                    // =================================================
                    // 4. CONSULTAR Y BLOQUEAR LA RESOLUCIÓN
                    // =================================================

                    int idResolucionPub;
                    string tipoResolucion;
                    string estadoResolucion;
                    string estadoCertificado;
                    bool yaEmitido;

                    const string sqlConsulta = @"
                SELECT
                    IdResolucionPub,
                    TipoResolucionPub,
                    EstadoResolucionPub,
                    EstadoCertificadoPub,
                    CASE
                        WHEN ArchivoCertificadoFirmadoPub IS NOT NULL
                          OR ArchivoReciboPagoPub IS NOT NULL
                        THEN 1
                        ELSE 0
                    END AS YaEmitido
                FROM Autorizacion.Publicidad_Resoluciones
                    WITH (UPDLOCK, HOLDLOCK)
                WHERE IdSolicitudPub = @IdSolicitudPub;";

                    using (var cmd = new SqlCommand(
                        sqlConsulta, conexion, transaccion))
                    {
                        cmd.Parameters.Add(
                            "@IdSolicitudPub",
                            SqlDbType.Int).Value = model.IdSolicitudPub;

                        using var reader = await cmd.ExecuteReaderAsync();

                        if (!await reader.ReadAsync())
                        {
                            await transaccion.RollbackAsync();

                            return (false, "No se encontró la resolución de esta solicitud.");
                        }

                        idResolucionPub = reader.GetInt32(0);
                        tipoResolucion = reader.GetString(1);
                        estadoResolucion = reader.GetString(2);
                        estadoCertificado = reader.GetString(3);
                        yaEmitido = reader.GetInt32(4) == 1;
                    }

                    // =================================================
                    // 5. VALIDAR RESOLUCIÓN
                    // =================================================

                    if (!string.Equals(
                        tipoResolucion,
                        "PROCEDENTE",
                        StringComparison.OrdinalIgnoreCase))
                    {
                        await transaccion.RollbackAsync();

                        return (false, "Solo se pueden emitir certificados para resoluciones procedentes.");
                    }

                    if (!string.Equals(
                        estadoResolucion,
                        "ATENDIDO",
                        StringComparison.OrdinalIgnoreCase))
                    {
                        await transaccion.RollbackAsync();

                        return (false, "La resolución no se encuentra atendida.");
                    }

                    if (yaEmitido)
                    {
                        await transaccion.RollbackAsync();

                        return (false, "El certificado de esta solicitud ya fue emitido. No se permite una segunda emisión.");
                    }
                    if (!string.Equals(
    estadoCertificado,
    "PENDIENTE",
    StringComparison.OrdinalIgnoreCase))
                    {
                        await transaccion.RollbackAsync();

                        return (false, "El certificado no se encuentra en estado pendiente de emisión.");
                    }

                    // =================================================
                    // 6. REGISTRAR CERTIFICADO Y DATOS DE PAGO
                    // =================================================

                    const string sqlActualizar = @"
    UPDATE Autorizacion.Publicidad_Resoluciones
    SET
        ArchivoCertificadoFirmadoPub = @ArchivoCertificado,
        NombreCertificadoFirmadoPub = @NombreCertificado,
        ArchivoReciboPagoPub = @ArchivoRecibo,
        NombreReciboPagoPub = @NombreRecibo,
        NumeroReciboPub = @NumeroRecibo,
        MontoPagoPub = @MontoPago,
        FechaPagoPub = @FechaPago,
        EstadoCertificadoPub = 'EMITIDO',
        FechaEmisionSistemaPub = SYSDATETIME(),
        UsuarioEmisionPub = @UsuarioEmisionPub,
        FechaModificacionPub = SYSDATETIME(),
        UsuarioModificacionPub = @UsuarioEmisionPub
    WHERE IdSolicitudPub = @IdSolicitudPub
      AND EstadoCertificadoPub = 'PENDIENTE'
      AND ArchivoCertificadoFirmadoPub IS NULL
      AND ArchivoReciboPagoPub IS NULL;";

                    using (var cmd = new SqlCommand(
                        sqlActualizar, conexion, transaccion))
                    {
                        cmd.Parameters.Add(
                            "@ArchivoCertificado",
                            SqlDbType.VarBinary, -1).Value = archivoCertificado;

                        cmd.Parameters.Add(
                            "@NombreCertificado",
                            SqlDbType.NVarChar, 255).Value = nombreCertificado;

                        cmd.Parameters.Add(
    "@ArchivoRecibo",
    SqlDbType.VarBinary, -1).Value =
    archivoRecibo != null
        ? archivoRecibo
        : DBNull.Value;

                        cmd.Parameters.Add(
                            "@NombreRecibo",
                            SqlDbType.NVarChar, 255).Value =
                            !string.IsNullOrWhiteSpace(nombreRecibo)
                                ? nombreRecibo
                                : DBNull.Value;

                        cmd.Parameters.Add(
                            "@NumeroRecibo",
                            SqlDbType.VarChar, 50).Value =
                            model.NumeroReciboPub.Trim();

                        var parametroMonto = cmd.Parameters.Add(
                            "@MontoPago",
                            SqlDbType.Decimal);

                        parametroMonto.Precision = 10;
                        parametroMonto.Scale = 2;
                        parametroMonto.Value = model.MontoPagoPub;

                        cmd.Parameters.Add(
                            "@FechaPago",
                            SqlDbType.Date).Value = model.FechaPagoPub.Date;

                        cmd.Parameters.Add(
    "@UsuarioEmisionPub",
    SqlDbType.NVarChar, 400).Value =
    model.UsuarioEmisionPub.Trim();

                        cmd.Parameters.Add(
                            "@IdSolicitudPub",
                            SqlDbType.Int).Value = model.IdSolicitudPub;

                        int filasActualizadas = await cmd.ExecuteNonQueryAsync();

                        if (filasActualizadas != 1)
                        {
                            await transaccion.RollbackAsync();

                            return (false, "No fue posible registrar la emisión del certificado.");
                        }
                    }

                    // =================================================
                    // 7. REGISTRAR AUDITORÍA
                    // =================================================

                    const string sqlAuditoria = @"
                INSERT INTO Autorizacion.Publicidad_Resoluciones_Auditoria
                (
                    IdResolucionPub,
                    IdSolicitudPub,
                    AccionPub,
                    EstadoAnteriorPub,
                    EstadoNuevoPub,
                    DescripcionPub,
                    UsuarioAuditoriaPub,
                    FechaAuditoriaPub
                )
                VALUES
                (
                    @IdResolucionPub,
                    @IdSolicitudPub,
                    @AccionPub,
                    @EstadoAnteriorPub,
                    @EstadoNuevoPub,
                    @DescripcionPub,
                    @UsuarioAuditoriaPub,
                    SYSDATETIME()
                );";

                    using (var cmd = new SqlCommand(
                        sqlAuditoria, conexion, transaccion))
                    {
                        cmd.Parameters.Add(
                            "@IdResolucionPub",
                            SqlDbType.Int).Value = idResolucionPub;

                        cmd.Parameters.Add(
                            "@IdSolicitudPub",
                            SqlDbType.Int).Value = model.IdSolicitudPub;

                        cmd.Parameters.Add(
                            "@AccionPub",
                            SqlDbType.VarChar, 50).Value = "EMITIR_CERTIFICADO";

                        cmd.Parameters.Add(
                            "@EstadoAnteriorPub",
                            SqlDbType.VarChar, 15).Value = estadoResolucion;

                        cmd.Parameters.Add(
                            "@EstadoNuevoPub",
                            SqlDbType.VarChar, 15).Value = estadoResolucion;

                        cmd.Parameters.Add(
    "@DescripcionPub",
    SqlDbType.NVarChar, 1000).Value =
    $"Emisión de certificado firmado. " +
    $"{(archivoRecibo != null ? "Se adjuntó recibo de pago." : "No se adjuntó recibo de pago.")} " +
    $"Número de recibo: {model.NumeroReciboPub.Trim()}. " +
    $"Monto: {model.MontoPagoPub:F2}. " +
    $"Fecha de pago: {model.FechaPagoPub:dd/MM/yyyy}.";

                        cmd.Parameters.Add(
                            "@UsuarioAuditoriaPub",
                            SqlDbType.NVarChar, 200).Value =
                            model.UsuarioEmisionPub.Trim();

                        await cmd.ExecuteNonQueryAsync();
                    }

                    // =================================================
                    // 8. CONFIRMAR TRANSACCIÓN
                    // =================================================

                    await transaccion.CommitAsync();

                    return (
                        true,
                        "El certificado fue emitido y registrado correctamente."
                    );
                }
                catch
                {
                    await transaccion.RollbackAsync();
                    throw;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Error al registrar la emisión del certificado de la solicitud {IdSolicitudPub}",
                    model?.IdSolicitudPub
                );

                return (
                    false,
                    "Ocurrió un error al registrar la emisión del certificado."
                );
            }
        }


        // =========================================================
        // OBTENER DOCUMENTOS DEL CERTIFICADO EMITIDO
        // =========================================================
        public async Task<(bool Exito, string Mensaje, byte[]? ArchivoPdf, string? NombreArchivo)>
            ObtenerDocumentoCertificado(int idSolicitudPub, string tipoDocumento)
        {
            try
            {
                if (idSolicitudPub <= 0)
                {
                    return (false, "El identificador de la solicitud no es válido.", null, null);
                }

                if (string.IsNullOrWhiteSpace(tipoDocumento))
                {
                    return (false, "Debe especificar el tipo de documento.", null, null);
                }

                string columnaArchivo;
                string columnaNombre;

                switch (tipoDocumento.Trim().ToUpperInvariant())
                {
                    case "CERTIFICADO":
                        columnaArchivo = "ArchivoCertificadoFirmadoPub";
                        columnaNombre = "NombreCertificadoFirmadoPub";
                        break;

                    case "RECIBO":
                        columnaArchivo = "ArchivoReciboPagoPub";
                        columnaNombre = "NombreReciboPagoPub";
                        break;

                    default:
                        return (false, "El tipo de documento solicitado no es válido.", null, null);
                }

                string? cadenaConexion =
                    _configuration["ConexionSQL:Licencia:Conexion"];

                if (string.IsNullOrWhiteSpace(cadenaConexion))
                {
                    return (false, "No se encontró la cadena de conexión.", null, null);
                }

                await using var conexion = new SqlConnection(cadenaConexion);
                await conexion.OpenAsync();

                string sql = $@"
            SELECT
                {columnaArchivo},
                {columnaNombre}
            FROM Autorizacion.Publicidad_Resoluciones
            WHERE IdSolicitudPub = @IdSolicitudPub;";

                await using var cmd = new SqlCommand(sql, conexion);

                cmd.Parameters.Add(
                    "@IdSolicitudPub",
                    SqlDbType.Int).Value = idSolicitudPub;

                await using var reader = await cmd.ExecuteReaderAsync();

                if (!await reader.ReadAsync())
                {
                    return (false, "No se encontró la resolución de esta solicitud.", null, null);
                }

                if (reader.IsDBNull(0))
                {
                    return (false, "El documento solicitado todavía no ha sido registrado.", null, null);
                }

                byte[] archivoPdf = (byte[])reader[0];

                string nombreArchivo = reader.IsDBNull(1)
                    ? $"{tipoDocumento}.pdf"
                    : Path.GetFileName(reader.GetString(1));

                return (
                    true,
                    "Documento obtenido correctamente.",
                    archivoPdf,
                    nombreArchivo
                );
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Error al obtener el documento {TipoDocumento} de la solicitud {IdSolicitudPub}",
                    tipoDocumento,
                    idSolicitudPub
                );

                return (
                    false,
                    "Ocurrió un error al obtener el documento.",
                    null,
                    null
                );
            }
        }



        // =========================================================
        // ANULAR CERTIFICADO
        // =========================================================
        public async Task<(bool Exito, string Mensaje)> AnularCertificado(
            int idSolicitudPub,
            string usuarioAnulacion,
            string motivoAnulacion)
        {
            try
            {
                // 1. VALIDACIONES GENERALES
                if (idSolicitudPub <= 0)
                {
                    return (false, "El identificador de la solicitud no es válido.");
                }

                if (string.IsNullOrWhiteSpace(usuarioAnulacion) ||
                    usuarioAnulacion.Trim().Length > 200)
                {
                    return (false, "El usuario de anulación no es válido.");
                }

                if (string.IsNullOrWhiteSpace(motivoAnulacion) ||
                    motivoAnulacion.Trim().Length > 1000)
                {
                    return (false, "Debe ingresar un motivo de anulación válido (máximo 1000 caracteres).");
                }

                // 2. CONEXIÓN SQL
                string? cadenaConexion =
                    _configuration["ConexionSQL:Licencia:Conexion"];

                if (string.IsNullOrWhiteSpace(cadenaConexion))
                {
                    return (false, "No se encontró la cadena de conexión.");
                }

                using var conexion = new SqlConnection(cadenaConexion);
                await conexion.OpenAsync();

                using var transaccion =
                    (SqlTransaction)await conexion.BeginTransactionAsync(
                        IsolationLevel.Serializable);

                try
                {
                    // 3. CONSULTAR Y BLOQUEAR EL CERTIFICADO
                    int idResolucionPub;
                    string estadoCertificado;

                    const string sqlConsulta = @"
                        SELECT
                            IdResolucionPub,
                            EstadoCertificadoPub
                        FROM Autorizacion.Publicidad_Resoluciones
                            WITH (UPDLOCK, HOLDLOCK)
                        WHERE IdSolicitudPub = @IdSolicitudPub;";

                    using (var cmd = new SqlCommand(
                        sqlConsulta, conexion, transaccion))
                    {
                        cmd.Parameters.Add(
                            "@IdSolicitudPub",
                            SqlDbType.Int).Value = idSolicitudPub;

                        using var reader = await cmd.ExecuteReaderAsync();

                        if (!await reader.ReadAsync())
                        {
                            await reader.CloseAsync();
                            await transaccion.RollbackAsync();

                            return (false, "No se encontró el certificado de esta solicitud.");
                        }

                        idResolucionPub = reader.GetInt32(0);

                        estadoCertificado = reader.IsDBNull(1)
                            ? string.Empty
                            : reader.GetString(1);
                    }

                    // 4. VALIDAR ESTADO DEL CERTIFICADO
                    if (!string.Equals(
                        estadoCertificado,
                        "EMITIDO",
                        StringComparison.OrdinalIgnoreCase))
                    {
                        await transaccion.RollbackAsync();

                        if (string.Equals(
                            estadoCertificado,
                            "ANULADO",
                            StringComparison.OrdinalIgnoreCase))
                        {
                            return (false, "Este certificado ya se encuentra anulado.");
                        }

                        return (false, "Solo se pueden anular certificados que se encuentren emitidos.");
                    }

                    // 5. ACTUALIZAR ESTADO DEL CERTIFICADO
                    const string sqlActualizar = @"
                        UPDATE Autorizacion.Publicidad_Resoluciones
                        SET
                            EstadoCertificadoPub = 'ANULADO',
                            FechaModificacionPub = SYSDATETIME(),
                            UsuarioModificacionPub = @Usuario
                        WHERE IdSolicitudPub = @IdSolicitudPub
                          AND EstadoCertificadoPub = 'EMITIDO';";

                    using (var cmd = new SqlCommand(
                        sqlActualizar, conexion, transaccion))
                    {
                        cmd.Parameters.Add(
                            "@Usuario",
                            SqlDbType.NVarChar, 400).Value =
                            usuarioAnulacion.Trim();

                        cmd.Parameters.Add(
                            "@IdSolicitudPub",
                            SqlDbType.Int).Value = idSolicitudPub;

                        int filasActualizadas =
                            await cmd.ExecuteNonQueryAsync();

                        if (filasActualizadas != 1)
                        {
                            await transaccion.RollbackAsync();

                            return (false, "No fue posible anular el certificado.");
                        }
                    }

                    // 6. REGISTRAR AUDITORÍA
                    const string sqlAuditoria = @"
                        INSERT INTO Autorizacion.Publicidad_Resoluciones_Auditoria
                        (
                            IdResolucionPub,
                            IdSolicitudPub,
                            AccionPub,
                            EstadoAnteriorPub,
                            EstadoNuevoPub,
                            DescripcionPub,
                            UsuarioAuditoriaPub,
                            FechaAuditoriaPub
                        )
                        VALUES
                        (
                            @IdResolucionPub,
                            @IdSolicitudPub,
                            @AccionPub,
                            @EstadoAnteriorPub,
                            @EstadoNuevoPub,
                            @DescripcionPub,
                            @UsuarioAuditoriaPub,
                            SYSDATETIME()
                        );";

                    using (var cmd = new SqlCommand(
                        sqlAuditoria, conexion, transaccion))
                    {
                        cmd.Parameters.Add(
                            "@IdResolucionPub",
                            SqlDbType.Int).Value = idResolucionPub;

                        cmd.Parameters.Add(
                            "@IdSolicitudPub",
                            SqlDbType.Int).Value = idSolicitudPub;

                        cmd.Parameters.Add(
                            "@AccionPub",
                            SqlDbType.VarChar, 50).Value =
                            "ANULAR_CERTIFICADO";

                        cmd.Parameters.Add(
                            "@EstadoAnteriorPub",
                            SqlDbType.VarChar, 15).Value = "EMITIDO";

                        cmd.Parameters.Add(
                            "@EstadoNuevoPub",
                            SqlDbType.VarChar, 15).Value = "ANULADO";

                        cmd.Parameters.Add(
                            "@DescripcionPub",
                            SqlDbType.NVarChar, 1000).Value =
                            $"Anulación del certificado. Motivo: {motivoAnulacion.Trim()}";

                        cmd.Parameters.Add(
                            "@UsuarioAuditoriaPub",
                            SqlDbType.NVarChar, 200).Value =
                            usuarioAnulacion.Trim();

                        await cmd.ExecuteNonQueryAsync();
                    }

                    // 7. CONFIRMAR TRANSACCIÓN
                    await transaccion.CommitAsync();

                    return (
                        true,
                        "El certificado fue anulado correctamente."
                    );
                }
                catch
                {
                    await transaccion.RollbackAsync();
                    throw;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Error al anular el certificado de la solicitud {IdSolicitudPub}",
                    idSolicitudPub
                );

                return (
                    false,
                    "Ocurrió un error al anular el certificado."
                );
            }
        }



    }
}
