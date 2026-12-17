
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using Microsoft.Data.SqlClient;
using SISLICBACK.Model.Publicidad.Resolucion;
using System.Data;
using System.IO;

namespace SISLICBACK.Services.Publicidad.Resolucion
{
    public class ResolucionPubService
    {
        private readonly IConfiguration _configuration;
        private readonly ILogger<ResolucionPubService> _logger;

        public ResolucionPubService(
      IConfiguration configuration,
      ILogger<ResolucionPubService> logger)
        {
            _configuration = configuration;
            _logger = logger;
        }

        // =========================================================
        // OBTENER RESOLUCIÓN POR SOLICITUD
        // =========================================================
        public async Task<ResolucionPubModel?> ObtenerResolucionPorSolicitud(int idSolicitudPub)
        {
            string cadena = _configuration["ConexionSQL:Licencia:Conexion"]
                ?? throw new InvalidOperationException("No existe la cadena de conexión ConexionSQL.");

            await using var connection = new SqlConnection(cadena);
            await connection.OpenAsync();

            string consulta = @"
                SELECT
                    IdResolucionPub,
                    IdSolicitudPub,
                    TipoResolucionPub,
                    ModalidadResolucionPub,
                    NumeroInformeEspecialistaPub,
                    FechaInformeEspecialistaPub,
                    NumeroResolucionPub,
                    FechaResolucionPub,
                    NombreArchivoPdfPub,
                    EstadoResolucionPub,
                    UsuarioRegistroPub,
                    FechaRegistroPub,
                    FechaModificacionPub,
                    UsuarioModificacionPub,
                    MotivoModificacionPub,
                    FechaAnulacionPub,
                    UsuarioAnulaPub,
                    MotivoAnulacionPub,
    NumeroAutorizacionPub,
    FechaEmisionSistemaPub
                FROM [Autorizacion].[Publicidad_Resoluciones]
                WHERE IdSolicitudPub = @IdSolicitudPub;";

            await using var comando = new SqlCommand(consulta, connection);

            comando.Parameters.Add("@IdSolicitudPub", SqlDbType.Int).Value =
                idSolicitudPub;

            await using var reader = await comando.ExecuteReaderAsync();

            if (!await reader.ReadAsync())
                return null;

            return new ResolucionPubModel
            {
                IdResolucionPub = reader.GetInt32(reader.GetOrdinal("IdResolucionPub")),
                IdSolicitudPub = reader.GetInt32(reader.GetOrdinal("IdSolicitudPub")),

                TipoResolucionPub = reader.GetString(reader.GetOrdinal("TipoResolucionPub")),
                ModalidadResolucionPub = reader.GetString(reader.GetOrdinal("ModalidadResolucionPub")),

                NumeroInformeEspecialistaPub = reader.GetString(reader.GetOrdinal("NumeroInformeEspecialistaPub")),


                FechaInformeEspecialistaPub = reader.IsDBNull(reader.GetOrdinal("FechaInformeEspecialistaPub"))
    ? null
    : reader.GetDateTime(reader.GetOrdinal("FechaInformeEspecialistaPub")),

                NumeroResolucionPub = reader.IsDBNull(reader.GetOrdinal("NumeroResolucionPub"))
    ? null
    : reader.GetString(reader.GetOrdinal("NumeroResolucionPub")),

                FechaResolucionPub = reader.IsDBNull(reader.GetOrdinal("FechaResolucionPub"))
    ? null
    : reader.GetDateTime(reader.GetOrdinal("FechaResolucionPub")),

                NumeroAutorizacionPub = reader.IsDBNull(reader.GetOrdinal("NumeroAutorizacionPub"))
    ? null
    : reader.GetString(reader.GetOrdinal("NumeroAutorizacionPub")),

                FechaEmisionSistemaPub = reader.IsDBNull(reader.GetOrdinal("FechaEmisionSistemaPub"))
    ? null
    : reader.GetDateTime(reader.GetOrdinal("FechaEmisionSistemaPub")),

                NombreArchivoPdfPub = reader.IsDBNull(reader.GetOrdinal("NombreArchivoPdfPub"))
                    ? null
                    : reader.GetString(reader.GetOrdinal("NombreArchivoPdfPub")),

                EstadoResolucionPub = reader.GetString(reader.GetOrdinal("EstadoResolucionPub")),
                UsuarioRegistroPub = reader.GetString(reader.GetOrdinal("UsuarioRegistroPub")),
                FechaRegistroPub = reader.GetDateTime(reader.GetOrdinal("FechaRegistroPub")),

                FechaModificacionPub = reader.IsDBNull(reader.GetOrdinal("FechaModificacionPub"))
                    ? null
                    : reader.GetDateTime(reader.GetOrdinal("FechaModificacionPub")),

                UsuarioModificacionPub = reader.IsDBNull(reader.GetOrdinal("UsuarioModificacionPub"))
                    ? null
                    : reader.GetString(reader.GetOrdinal("UsuarioModificacionPub")),

                MotivoModificacionPub = reader.IsDBNull(reader.GetOrdinal("MotivoModificacionPub"))
                    ? null
                    : reader.GetString(reader.GetOrdinal("MotivoModificacionPub")),

                FechaAnulacionPub = reader.IsDBNull(reader.GetOrdinal("FechaAnulacionPub"))
                    ? null
                    : reader.GetDateTime(reader.GetOrdinal("FechaAnulacionPub")),

                UsuarioAnulaPub = reader.IsDBNull(reader.GetOrdinal("UsuarioAnulaPub"))
                    ? null
                    : reader.GetString(reader.GetOrdinal("UsuarioAnulaPub")),

                MotivoAnulacionPub = reader.IsDBNull(reader.GetOrdinal("MotivoAnulacionPub"))
                    ? null
                    : reader.GetString(reader.GetOrdinal("MotivoAnulacionPub"))
            };
        }




        // =========================================================
        // OBTENER DATOS PARA GENERAR RESOLUCIÓN
        // =========================================================
        public async Task<DatosResolucionPubModel?> ObtenerDatosParaResolucion(
            int idSolicitudPub)
        {
            if (idSolicitudPub <= 0)
                throw new ArgumentException("La solicitud no es válida.");

            string cadena = _configuration["ConexionSQL:Licencia:Conexion"]
                ?? throw new InvalidOperationException(
                    "No existe la cadena de conexión ConexionSQL.");

            await using var connection = new SqlConnection(cadena);
            await connection.OpenAsync();

            string consulta = @"
        SELECT
            P.NumeroExpedientePub,
            CONVERT(VARCHAR(10), P.FechaExpedientePub, 103) AS FechaExpedientePub,

            S.empresa_denominacion,
            S.nroruc,
            S.nombre,
            S.nrodni,
            S.nropartida_e,
            S.direccion,

            P.DireccionGeograficaPub,
            P.UbicacionFisicaPub,
            P.LeyendaPub,
            P.TipoTemporalidadPub,

            ISNULL(CONVERT(VARCHAR(10), P.FechaInicioTemporalidadPub, 103), '') AS FechaInicioTemporalidadPub,
            ISNULL(CONVERT(VARCHAR(10), P.FechaFinalTemporalidadPub, 103), '') AS FechaFinalTemporalidadPub,
            ISNULL(CONVERT(VARCHAR(50), P.NumeroDiasTemporalidadPub), '') AS NumeroDiasTemporalidadPub,

            P.TipologiaPublicidadPub,
            P.ClasificacionTecnicaPub,
            P.MaterialPredominantePub,

            ISNULL(CONVERT(VARCHAR(50), P.MedidaBasePub), '') AS MedidaBasePub,
            ISNULL(CONVERT(VARCHAR(50), P.MedidaAlturaPub), '') AS MedidaAlturaPub,
            ISNULL(CONVERT(VARCHAR(50), P.MedidaAreaPub), '') AS MedidaAreaPub,
            ISNULL(CONVERT(VARCHAR(50), P.NumeroCarasPub), '') AS NumeroCarasPub

        FROM [Autorizacion].[Publicidad_Solicitud] P

        INNER JOIN [Autorizacion].[Solicitante_AUT] S
            ON P.IdSolicitante = S.idSolicitante

        WHERE P.IdSolicitudPub = @IdSolicitudPub;";

            await using var comando = new SqlCommand(consulta, connection);

            comando.Parameters.Add("@IdSolicitudPub", SqlDbType.Int).Value =
                idSolicitudPub;

            await using var reader = await comando.ExecuteReaderAsync();

            if (!await reader.ReadAsync())
                return null;

            return new DatosResolucionPubModel
            {
                NumeroExpedientePub = reader["NumeroExpedientePub"]?.ToString() ?? "",
                FechaExpedientePub = reader["FechaExpedientePub"]?.ToString() ?? "",

                EmpresaDenominacion = reader["empresa_denominacion"]?.ToString() ?? "",
                NroRuc = reader["nroruc"]?.ToString() ?? "",
                Nombre = reader["nombre"]?.ToString() ?? "",
                NroDni = reader["nrodni"]?.ToString() ?? "",
                NroPartida = reader["nropartida_e"]?.ToString() ?? "",
                Direccion = reader["direccion"]?.ToString() ?? "",

                DireccionGeograficaPub = reader["DireccionGeograficaPub"]?.ToString() ?? "",
                UbicacionFisicaPub = reader["UbicacionFisicaPub"]?.ToString() ?? "",
                LeyendaPub = reader["LeyendaPub"] == DBNull.Value
    ? null
    : reader["LeyendaPub"].ToString(),
                TipoTemporalidadPub = reader["TipoTemporalidadPub"]?.ToString() ?? "",

                FechaInicioTemporalidadPub = reader["FechaInicioTemporalidadPub"]?.ToString() ?? "",
                FechaFinalTemporalidadPub = reader["FechaFinalTemporalidadPub"]?.ToString() ?? "",
                NumeroDiasTemporalidadPub = reader["NumeroDiasTemporalidadPub"]?.ToString() ?? "",

                TipologiaPublicidadPub = reader["TipologiaPublicidadPub"]?.ToString() ?? "",
                ClasificacionTecnicaPub = reader["ClasificacionTecnicaPub"]?.ToString() ?? "",
                MaterialPredominantePub = reader["MaterialPredominantePub"]?.ToString() ?? "",

                MedidaBasePub = reader["MedidaBasePub"]?.ToString() ?? "",
                MedidaAlturaPub = reader["MedidaAlturaPub"]?.ToString() ?? "",
                MedidaAreaPub = reader["MedidaAreaPub"]?.ToString() ?? "",
                NumeroCarasPub = reader["NumeroCarasPub"]?.ToString() ?? ""
            };
        }


        // =========================================================
        // REGISTRAR RESOLUCIÓN Y GENERACIÓN DEL WORD
        // =========================================================
        public async Task<int> RegistrarResolucion(
            RegistroResolucionPubModel model)
        {
            if (model.IdSolicitudPub <= 0)
                throw new ArgumentException("La solicitud no es válida.");

            if (model.TipoResolucionPub != "PROCEDENTE" &&
                model.TipoResolucionPub != "IMPROCEDENTE")
                throw new ArgumentException("El tipo de resolución no es válido.");

            if (string.IsNullOrWhiteSpace(model.NumeroInformeEspecialistaPub))
                throw new ArgumentException("El número del informe técnico es obligatorio.");

            if (model.FechaInformeEspecialistaPub == null ||
    model.FechaInformeEspecialistaPub == default)
            {
                throw new ArgumentException("La fecha del informe técnico es obligatoria.");
            }

            if (model.NumeroInformeEspecialistaPub.Trim().Length > 50)
                throw new ArgumentException("El número del informe técnico no puede superar los 50 caracteres.");

            if (string.IsNullOrWhiteSpace(model.UsuarioRegistroPub))
                throw new ArgumentException("El usuario de registro es obligatorio.");

            if (string.IsNullOrWhiteSpace(model.UsuarioGeneracionWordPub))
                throw new ArgumentException("El usuario que generó el Word es obligatorio.");

            string cadena = _configuration["ConexionSQL:Licencia:Conexion"]
                ?? throw new InvalidOperationException(
                    "No existe la cadena de conexión ConexionSQL.");

            await using var connection = new SqlConnection(cadena);
            await connection.OpenAsync();

            await using var transaction = await connection.BeginTransactionAsync();

            try
            {
                string consulta = @"
            INSERT INTO [Autorizacion].[Publicidad_Resoluciones]
            (
                IdSolicitudPub,
                TipoResolucionPub,
                ModalidadResolucionPub,
                NumeroInformeEspecialistaPub,
                FechaInformeEspecialistaPub,
                EstadoResolucionPub,
                UsuarioRegistroPub,
                FechaGeneracionWordPub,
                UsuarioGeneracionWordPub
            )
            VALUES
            (
                @IdSolicitudPub,
                @TipoResolucionPub,
                'GENERADO',
                @NumeroInformeEspecialistaPub,
                @FechaInformeEspecialistaPub,
                'EN PROCESO',
                @UsuarioRegistroPub,
                SYSDATETIME(),
                @UsuarioGeneracionWordPub
            );

            SELECT CAST(SCOPE_IDENTITY() AS INT);";

                await using var comando = new SqlCommand(
                    consulta, connection, (SqlTransaction)transaction);

                comando.Parameters.Add("@IdSolicitudPub", SqlDbType.Int).Value =
                    model.IdSolicitudPub;

                comando.Parameters.Add("@TipoResolucionPub", SqlDbType.VarChar, 15).Value =
                    model.TipoResolucionPub;

                comando.Parameters.Add("@NumeroInformeEspecialistaPub", SqlDbType.VarChar, 50).Value =
                    model.NumeroInformeEspecialistaPub.Trim();

                comando.Parameters.Add("@FechaInformeEspecialistaPub", SqlDbType.Date).Value =
                    model.FechaInformeEspecialistaPub!.Value.Date;

                comando.Parameters.Add("@UsuarioRegistroPub", SqlDbType.NVarChar, 200).Value =
                    model.UsuarioRegistroPub.Trim();

                comando.Parameters.Add("@UsuarioGeneracionWordPub", SqlDbType.NVarChar, 200).Value =
                    model.UsuarioGeneracionWordPub.Trim();

                int idResolucion = (int)(await comando.ExecuteScalarAsync()
                    ?? throw new InvalidOperationException(
                        "No se pudo registrar la resolución."));

                // REGISTRAR AUDITORÍA
                string consultaAuditoria = @"
            INSERT INTO [Autorizacion].[Publicidad_Resoluciones_Auditoria]
            (
                IdResolucionPub,
                IdSolicitudPub,
                AccionPub,
                EstadoAnteriorPub,
                EstadoNuevoPub,
                DescripcionPub,
                UsuarioAuditoriaPub
            )
            VALUES
            (
                @IdResolucionPub,
                @IdSolicitudPub,
                'GENERAR_WORD',
                NULL,
                'EN PROCESO',
                @DescripcionPub,
                @UsuarioAuditoriaPub
            );";

                await using var comandoAuditoria = new SqlCommand(
                    consultaAuditoria, connection, (SqlTransaction)transaction);

                comandoAuditoria.Parameters.Add("@IdResolucionPub", SqlDbType.Int).Value =
                    idResolucion;

                comandoAuditoria.Parameters.Add("@IdSolicitudPub", SqlDbType.Int).Value =
                    model.IdSolicitudPub;

                comandoAuditoria.Parameters.Add("@DescripcionPub", SqlDbType.NVarChar, 1000).Value =
                    "Se generó el documento Word de la resolución tipo " +
                    model.TipoResolucionPub + ". Número de informe técnico: " +
                    model.NumeroInformeEspecialistaPub.Trim();

                comandoAuditoria.Parameters.Add("@UsuarioAuditoriaPub", SqlDbType.NVarChar, 200).Value =
                    model.UsuarioGeneracionWordPub.Trim();

                await comandoAuditoria.ExecuteNonQueryAsync();

                await transaction.CommitAsync();

                return idResolucion;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }





        // =========================================================
        // MODIFICAR RESOLUCIÓN, REGISTRAR AUDITORÍA Y GENERAR WORD
        // =========================================================
        public async Task<(int IdResolucionPub, byte[] Archivo, string NombreArchivo)>
            ModificarYGenerarWordResolucion(RegistroResolucionPubModel model)
        {
            // 1. VALIDACIONES
            if (model.IdSolicitudPub <= 0)
                throw new ArgumentException("La solicitud no es válida.");

            if (model.TipoResolucionPub != "PROCEDENTE" &&
                model.TipoResolucionPub != "IMPROCEDENTE")
                throw new ArgumentException("El tipo de resolución no es válido.");

            if (string.IsNullOrWhiteSpace(model.NumeroInformeEspecialistaPub))
                throw new ArgumentException("El número del informe técnico es obligatorio.");

            if (model.NumeroInformeEspecialistaPub.Trim().Length > 50)
                throw new ArgumentException(
                    "El número del informe técnico no puede superar los 50 caracteres.");

            if (model.FechaInformeEspecialistaPub == null ||
                model.FechaInformeEspecialistaPub == default)
                throw new ArgumentException(
                    "La fecha del informe técnico es obligatoria.");

            if (string.IsNullOrWhiteSpace(model.UsuarioModificacionPub))
                throw new ArgumentException(
                    "El usuario que realiza la modificación es obligatorio.");

            if (model.UsuarioModificacionPub.Trim().Length > 200)
                throw new ArgumentException(
                    "El usuario no puede superar los 200 caracteres.");

            if (string.IsNullOrWhiteSpace(model.MotivoModificacionPub))
                throw new ArgumentException(
                    "El motivo de la modificación es obligatorio.");

            if (model.MotivoModificacionPub.Trim().Length > 1000)
                throw new ArgumentException(
                    "El motivo de modificación no puede superar los 1000 caracteres.");

            // 2. GENERAR PRIMERO EL NUEVO WORD EN MEMORIA
            // Si falla la generación, no se modifica la base de datos.

            var documento = await GenerarWordResolucion(
                model.IdSolicitudPub,
                model.TipoResolucionPub,
                model.NumeroInformeEspecialistaPub,
                model.FechaInformeEspecialistaPub.Value
            );

            // 3. CONEXIÓN Y TRANSACCIÓN SQL
            string cadena = _configuration["ConexionSQL:Licencia:Conexion"]
                ?? throw new InvalidOperationException(
                    "No existe la cadena de conexión ConexionSQL.");

            await using var connection = new SqlConnection(cadena);
            await connection.OpenAsync();

            await using var transaction = await connection.BeginTransactionAsync();

            try
            {
                // 4. RECUPERAR LOS DATOS ANTERIORES Y BLOQUEAR EL REGISTRO
                string consultaAnterior = @"
            SELECT
                IdResolucionPub,
                TipoResolucionPub,
                NumeroInformeEspecialistaPub,
                FechaInformeEspecialistaPub,
                EstadoResolucionPub
            FROM [Autorizacion].[Publicidad_Resoluciones]
                WITH (UPDLOCK, HOLDLOCK)
            WHERE IdSolicitudPub = @IdSolicitudPub;";

                int idResolucion;
                string tipoAnterior;
                string numeroInformeAnterior;
                DateTime? fechaInformeAnterior;
                string estadoActual;

                await using (var comandoAnterior = new SqlCommand(
                    consultaAnterior, connection, (SqlTransaction)transaction))
                {
                    comandoAnterior.Parameters.Add(
                        "@IdSolicitudPub", SqlDbType.Int).Value =
                        model.IdSolicitudPub;

                    await using var reader =
                        await comandoAnterior.ExecuteReaderAsync();

                    if (!await reader.ReadAsync())
                        throw new InvalidOperationException(
                            "No existe una resolución registrada para esta solicitud.");

                    idResolucion = reader.GetInt32(
                        reader.GetOrdinal("IdResolucionPub"));

                    tipoAnterior = reader.GetString(
                        reader.GetOrdinal("TipoResolucionPub"));

                    numeroInformeAnterior = reader.GetString(
                        reader.GetOrdinal("NumeroInformeEspecialistaPub"));

                    fechaInformeAnterior = reader.IsDBNull(
                        reader.GetOrdinal("FechaInformeEspecialistaPub"))
                        ? null
                        : reader.GetDateTime(
                            reader.GetOrdinal("FechaInformeEspecialistaPub"));

                    estadoActual = reader.GetString(
                        reader.GetOrdinal("EstadoResolucionPub"));
                }

                // 5. ACTUALIZAR LA RESOLUCIÓN EXISTENTE
                // No se crea una nueva fila ni se modifica su estado.

                string consultaActualizar = @"
            UPDATE [Autorizacion].[Publicidad_Resoluciones]
            SET
                TipoResolucionPub = @TipoResolucionPub,
                NumeroInformeEspecialistaPub = @NumeroInformeEspecialistaPub,
                FechaInformeEspecialistaPub = @FechaInformeEspecialistaPub,

                FechaModificacionPub = SYSDATETIME(),
                UsuarioModificacionPub = @UsuarioModificacionPub,
                MotivoModificacionPub = @MotivoModificacionPub,

                FechaGeneracionWordPub = SYSDATETIME(),
                UsuarioGeneracionWordPub = @UsuarioGeneracionWordPub

            WHERE IdResolucionPub = @IdResolucionPub;";

                await using (var comandoActualizar = new SqlCommand(
                    consultaActualizar, connection, (SqlTransaction)transaction))
                {
                    comandoActualizar.Parameters.Add(
                        "@TipoResolucionPub", SqlDbType.VarChar, 15).Value =
                        model.TipoResolucionPub;

                    comandoActualizar.Parameters.Add(
                        "@NumeroInformeEspecialistaPub", SqlDbType.VarChar, 50).Value =
                        model.NumeroInformeEspecialistaPub.Trim();

                    comandoActualizar.Parameters.Add(
                        "@FechaInformeEspecialistaPub", SqlDbType.Date).Value =
                        model.FechaInformeEspecialistaPub.Value.Date;

                    comandoActualizar.Parameters.Add(
                        "@UsuarioModificacionPub", SqlDbType.NVarChar, 200).Value =
                        model.UsuarioModificacionPub.Trim();

                    comandoActualizar.Parameters.Add(
                        "@MotivoModificacionPub", SqlDbType.NVarChar, 1000).Value =
                        model.MotivoModificacionPub.Trim();

                    comandoActualizar.Parameters.Add(
                        "@UsuarioGeneracionWordPub", SqlDbType.NVarChar, 200).Value =
                        model.UsuarioModificacionPub.Trim();

                    comandoActualizar.Parameters.Add(
                        "@IdResolucionPub", SqlDbType.Int).Value =
                        idResolucion;

                    int filasActualizadas =
                        await comandoActualizar.ExecuteNonQueryAsync();

                    if (filasActualizadas != 1)
                        throw new InvalidOperationException(
                            "No se pudo actualizar la resolución.");
                }

                // 6. INSERTAR NUEVA FILA DE AUDITORÍA
                // Se conservan los valores anteriores y los nuevos.

                string consultaAuditoria = @"
            INSERT INTO [Autorizacion].[Publicidad_Resoluciones_Auditoria]
            (
                IdResolucionPub,
                IdSolicitudPub,
                AccionPub,
                EstadoAnteriorPub,
                EstadoNuevoPub,
                DescripcionPub,
                UsuarioAuditoriaPub,

                NumeroInformeAnteriorPub,
                NumeroInformeNuevoPub,
                FechaInformeAnteriorPub,
                FechaInformeNuevaPub,
                TipoResolucionAnteriorPub,
                TipoResolucionNuevoPub,
                MotivoModificacionPub,
                FechaAuditoriaPub
            )
            VALUES
            (
                @IdResolucionPub,
                @IdSolicitudPub,
                'MODIFICACION',
                @EstadoAnteriorPub,
                @EstadoNuevoPub,
                @DescripcionPub,
                @UsuarioAuditoriaPub,

                @NumeroInformeAnteriorPub,
                @NumeroInformeNuevoPub,
                @FechaInformeAnteriorPub,
                @FechaInformeNuevaPub,
                @TipoResolucionAnteriorPub,
                @TipoResolucionNuevoPub,
                @MotivoModificacionPub,
                SYSDATETIME()
            );";

                await using (var comandoAuditoria = new SqlCommand(
                    consultaAuditoria, connection, (SqlTransaction)transaction))
                {
                    comandoAuditoria.Parameters.Add(
                        "@IdResolucionPub", SqlDbType.Int).Value =
                        idResolucion;

                    comandoAuditoria.Parameters.Add(
                        "@IdSolicitudPub", SqlDbType.Int).Value =
                        model.IdSolicitudPub;

                    comandoAuditoria.Parameters.Add(
                        "@EstadoAnteriorPub", SqlDbType.VarChar, 15).Value =
                        estadoActual;

                    comandoAuditoria.Parameters.Add(
                        "@EstadoNuevoPub", SqlDbType.VarChar, 15).Value =
                        estadoActual;

                    comandoAuditoria.Parameters.Add(
                        "@DescripcionPub", SqlDbType.NVarChar, 1000).Value =
                        "Se modificó la resolución. Tipo anterior: " +
                        tipoAnterior +
                        ". Tipo nuevo: " +
                        model.TipoResolucionPub +
                        ". Informe anterior: " +
                        numeroInformeAnterior +
                        ". Informe nuevo: " +
                        model.NumeroInformeEspecialistaPub.Trim();

                    comandoAuditoria.Parameters.Add(
                        "@UsuarioAuditoriaPub", SqlDbType.NVarChar, 200).Value =
                        model.UsuarioModificacionPub.Trim();

                    comandoAuditoria.Parameters.Add(
                        "@NumeroInformeAnteriorPub", SqlDbType.VarChar, 50).Value =
                        numeroInformeAnterior;

                    comandoAuditoria.Parameters.Add(
                        "@NumeroInformeNuevoPub", SqlDbType.VarChar, 50).Value =
                        model.NumeroInformeEspecialistaPub.Trim();

                    comandoAuditoria.Parameters.Add(
                        "@FechaInformeAnteriorPub", SqlDbType.Date).Value =
                        fechaInformeAnterior.HasValue
                            ? fechaInformeAnterior.Value.Date
                            : DBNull.Value;

                    comandoAuditoria.Parameters.Add(
                        "@FechaInformeNuevaPub", SqlDbType.Date).Value =
                        model.FechaInformeEspecialistaPub.Value.Date;

                    comandoAuditoria.Parameters.Add(
                        "@TipoResolucionAnteriorPub", SqlDbType.VarChar, 15).Value =
                        tipoAnterior;

                    comandoAuditoria.Parameters.Add(
                        "@TipoResolucionNuevoPub", SqlDbType.VarChar, 15).Value =
                        model.TipoResolucionPub;

                    comandoAuditoria.Parameters.Add(
                        "@MotivoModificacionPub", SqlDbType.NVarChar, 1000).Value =
                        model.MotivoModificacionPub.Trim();

                    await comandoAuditoria.ExecuteNonQueryAsync();
                }

                // 7. CONFIRMAR TRANSACCIÓN
                await transaction.CommitAsync();

                // 8. DEVOLVER EL WORD ACTUALIZADO
                return (
                    idResolucion,
                    documento.Archivo,
                    documento.NombreArchivo
                );
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }


        // =========================================================
        // GENERAR DOCUMENTO WORD DE LA RESOLUCIÓN
        // =========================================================

        public async Task<(byte[] Archivo, string NombreArchivo)> GenerarWordResolucion(
            int idSolicitudPub,
            string tipoResolucionPub,
            string numeroInformeEspecialistaPub,
            DateTime fechaInformeEspecialistaPub)
        {
            if (idSolicitudPub <= 0)
                throw new ArgumentException("La solicitud no es válida.");

            if (tipoResolucionPub != "PROCEDENTE" &&
                tipoResolucionPub != "IMPROCEDENTE")
                throw new ArgumentException("El tipo de resolución no es válido.");

            if (string.IsNullOrWhiteSpace(numeroInformeEspecialistaPub))
                throw new ArgumentException("El número de informe es obligatorio.");

            // Obtener datos de la solicitud
            var datos = await ObtenerDatosParaResolucion(idSolicitudPub);

            if (datos == null)
                throw new ArgumentException("No se encontraron los datos de la solicitud.");

            // Ubicación de las plantillas
            string carpetaPlantillas = Path.Combine(
                AppContext.BaseDirectory,
                "document",
                "Publicidad",
                "Resoluciones");

            string nombrePlantilla = tipoResolucionPub == "PROCEDENTE"
                ? "Resolucion_Procedente.docx"
                : "Resolucion_Improcedente.docx";

            string rutaPlantilla = Path.Combine(
                carpetaPlantillas,
                nombrePlantilla);

            _logger.LogInformation(
    "Plantilla Word seleccionada: {Ruta}",
    rutaPlantilla);

            _logger.LogInformation(
                "Existe la plantilla: {Existe}",
                File.Exists(rutaPlantilla));

            if (File.Exists(rutaPlantilla))
            {
                var informacion = new FileInfo(rutaPlantilla);

                _logger.LogInformation(
                    "Tamaño de plantilla: {Tamano} bytes",
                    informacion.Length);
            }


            if (!File.Exists(rutaPlantilla))
                throw new FileNotFoundException(
                    "No se encontró la plantilla Word: " + nombrePlantilla);

            var informacionPlantilla = new FileInfo(rutaPlantilla);

            if (informacionPlantilla.Length == 0)
            {
                throw new InvalidOperationException(
                    $"La plantilla {nombrePlantilla} está vacía. " +
                    "No se puede generar la resolución.");
            }

            // Generar nombre del archivo
            string nombreArchivo =
                $"Resolucion_{tipoResolucionPub}_{idSolicitudPub}.docx";

            // Diccionario de reemplazos
            var reemplazos = new Dictionary<string, string>
            {
                ["{{NumeroExpedientePub}}"] = datos.NumeroExpedientePub,
                ["{{FechaExpedientePub}}"] = datos.FechaExpedientePub,

                ["{{empresa_denominacion}}"] = datos.EmpresaDenominacion,
                ["{{nroruc}}"] = datos.NroRuc,
                ["{{nombre}}"] = datos.Nombre,
                ["{{nrodni}}"] = datos.NroDni,
                ["{{nropartida_e}}"] = datos.NroPartida,
                ["{{direccion}}"] = datos.Direccion,

                ["{{direccionGeograficaPub}}"] = datos.DireccionGeograficaPub,
                ["{{UbicacionFisicaPub}}"] = datos.UbicacionFisicaPub,
                ["{{LeyendaPub}}"] = datos.LeyendaPub ?? "",
                ["{{TipoTemporalidadPub}}"] = datos.TipoTemporalidadPub,
                ["{{FechaInicioTemporalidadPub}}"] = datos.FechaInicioTemporalidadPub,
                ["{{FechaFinalTemporalidadPub}}"] = datos.FechaFinalTemporalidadPub,
                ["{{NumeroDiasTemporalidadPub}}"] = datos.NumeroDiasTemporalidadPub,

                ["{{TipologiaPublicidadPub}}"] = datos.TipologiaPublicidadPub,
                ["{{ClasificacionTecnicaPub}}"] = datos.ClasificacionTecnicaPub,
                ["{{MaterialPredominantePub}}"] = datos.MaterialPredominantePub,

                ["{{MedidaBasePub}}"] = datos.MedidaBasePub,
                ["{{MedidaAlturaPub}}"] = datos.MedidaAlturaPub,
                ["{{MedidaAreaPub}}"] = datos.MedidaAreaPub,
                ["{{NumeroCarasPub}}"] = datos.NumeroCarasPub,

                ["{{NumeroInformeEspecialistaPub}}"] =
                    numeroInformeEspecialistaPub.Trim(),

                ["{{FechaInformeEspecialistaPub}}"] =
                    fechaInformeEspecialistaPub.ToString("dd/MM/yyyy"),

                ["{{ResultadoEvaluacionPub}}"] = "",
                ["{{FundamentoEvaluacionPub}}"] = "",
                ["{{FechaResolucionPub}}"] = "",
                ["{{NumeroResolucionPub}}"] = "",
                ["{{ResultadoResolucionPub}}"] = tipoResolucionPub
            };

            // Abrir una copia de la plantilla Word
            // Abrir una copia de la plantilla Word
            using var memoria = new MemoryStream();

            // Copiar la plantilla al MemoryStream ampliable
            using (var archivoPlantilla = File.OpenRead(rutaPlantilla))
            {
                archivoPlantilla.CopyTo(memoria);
            }

            // Regresar al inicio del flujo
            memoria.Position = 0;

            // Abrir y modificar el documento Word
            using (var documento = WordprocessingDocument.Open(memoria, true))
            {

                // Obtener la parte principal del documento
                var partePrincipal = documento.MainDocumentPart;

                if (partePrincipal == null)
                {
                    throw new InvalidOperationException(
                        "La plantilla Word no contiene una parte principal MainDocumentPart.");
                }

                // Obtener el contenido del documento
                var cuerpo = partePrincipal.Document;

                if (cuerpo == null)
                {
                    throw new InvalidOperationException(
                        "La plantilla Word no contiene el elemento Document. " +
                        "Verifica que el archivo DOCX tenga una estructura válida.");
                }

                // Reemplazar campos en el documento principal
                ReemplazarCamposWord(cuerpo, reemplazos);

                // Reemplazar campos en encabezados
                foreach (var encabezado in documento.MainDocumentPart!.HeaderParts)
                {
                    if (encabezado.Header != null)
                    {
                        ReemplazarCamposWord(encabezado.Header, reemplazos);
                        encabezado.Header.Save();
                    }
                }

                // Reemplazar campos en pies de página
                foreach (var pie in documento.MainDocumentPart!.FooterParts)
                {
                    if (pie.Footer != null)
                    {
                        ReemplazarCamposWord(pie.Footer, reemplazos);
                        pie.Footer.Save();
                    }
                }

                cuerpo.Save();
            }

            return (memoria.ToArray(), nombreArchivo);
        }




        // =========================================================
        // GENERAR WORD Y REGISTRAR RESOLUCIÓN
        // =========================================================
        public async Task<(int IdResolucionPub, byte[] Archivo, string NombreArchivo)>
            GenerarYRegistrarResolucion(RegistroResolucionPubModel model)
        {
            // 1. Generar primero el documento Word
            var documento = await GenerarWordResolucion(
     model.IdSolicitudPub,
     model.TipoResolucionPub,
     model.NumeroInformeEspecialistaPub,
     model.FechaInformeEspecialistaPub!.Value
 );

            // 2. Registrar la resolución y su auditoría
            int idResolucion = await RegistrarResolucion(model);

            // 3. Retornar el identificador y el documento generado
            return (
                idResolucion,
                documento.Archivo,
                documento.NombreArchivo
            );
        }



        // =========================================================
        // REEMPLAZAR CAMPOS EN DOCUMENTOS WORD
        // =========================================================
        private static void ReemplazarCamposWord(
            OpenXmlPartRootElement contenido,
            Dictionary<string, string> reemplazos)
        {
            foreach (var parrafo in contenido.Descendants<Paragraph>())
            {
                foreach (var reemplazo in reemplazos)
                {
                    while (true)
                    {
                        var textos = parrafo.Descendants<Text>().ToList();

                        string textoCompleto = string.Concat(
                            textos.Select(t => t.Text));

                        int posicion = textoCompleto.IndexOf(
                            reemplazo.Key,
                            StringComparison.Ordinal);

                        if (posicion < 0)
                            break;

                        int posicionFinal = posicion + reemplazo.Key.Length;

                        int acumulado = 0;
                        int indiceInicio = -1;
                        int indiceFinal = -1;
                        int desplazamientoInicio = 0;
                        int desplazamientoFinal = 0;

                        for (int i = 0; i < textos.Count; i++)
                        {
                            int longitud = textos[i].Text.Length;

                            if (indiceInicio == -1 &&
                                posicion < acumulado + longitud)
                            {
                                indiceInicio = i;
                                desplazamientoInicio = posicion - acumulado;
                            }

                            if (indiceFinal == -1 &&
                                posicionFinal - 1 < acumulado + longitud)
                            {
                                indiceFinal = i;
                                desplazamientoFinal =
                                    posicionFinal - acumulado;
                                break;
                            }

                            acumulado += longitud;
                        }

                        if (indiceInicio < 0 || indiceFinal < 0)
                            break;

                        string valor = reemplazo.Value ?? "";

                        if (indiceInicio == indiceFinal)
                        {
                            string texto = textos[indiceInicio].Text;

                            textos[indiceInicio].Text =
                                texto.Substring(0, desplazamientoInicio) +
                                valor +
                                texto.Substring(desplazamientoFinal);
                        }
                        else
                        {
                            string textoInicial = textos[indiceInicio].Text;
                            string textoFinal = textos[indiceFinal].Text;

                            textos[indiceInicio].Text =
                                textoInicial.Substring(0, desplazamientoInicio) +
                                valor;

                            for (int i = indiceInicio + 1; i < indiceFinal; i++)
                            {
                                textos[i].Text = "";
                            }

                            textos[indiceFinal].Text =
                                textoFinal.Substring(desplazamientoFinal);
                        }

                        textos[indiceInicio].Space =
                            DocumentFormat.OpenXml.SpaceProcessingModeValues.Preserve;
                    }
                }
            }
        }





        // =========================================================
        // ADJUNTAR PDF OFICIAL Y FINALIZAR LA RESOLUCIÓN
        // =========================================================
        // =========================================================
        // ADJUNTAR PDF OFICIAL Y FINALIZAR LA RESOLUCIÓN
        // =========================================================

        public async Task AdjuntarPdfResolucion(
            int idSolicitudPub,
            string numeroResolucionPub,
            DateTime fechaResolucionPub,
            byte[] archivoPdf,
            string nombreArchivoPdf,
            string usuarioEmision)
        {
            // 1. VALIDACIONES
            if (idSolicitudPub <= 0)
                throw new ArgumentException("La solicitud no es válida.");

            if (string.IsNullOrWhiteSpace(numeroResolucionPub))
                throw new ArgumentException("El número de resolución es obligatorio.");

            if (numeroResolucionPub.Trim().Length > 150)
                throw new ArgumentException(
                    "El número de resolución no puede superar los 150 caracteres.");

            if (fechaResolucionPub == default)
                throw new ArgumentException("La fecha de resolución es obligatoria.");

            if (archivoPdf == null || archivoPdf.Length == 0)
                throw new ArgumentException("El archivo PDF está vacío.");

            if (string.IsNullOrWhiteSpace(nombreArchivoPdf))
                throw new ArgumentException("El nombre del archivo es obligatorio.");

            if (!nombreArchivoPdf.EndsWith(
                ".pdf", StringComparison.OrdinalIgnoreCase))
                throw new ArgumentException("El archivo debe tener extensión PDF.");

            if (archivoPdf.Length < 5 ||
                archivoPdf[0] != 0x25 ||
                archivoPdf[1] != 0x50 ||
                archivoPdf[2] != 0x44 ||
                archivoPdf[3] != 0x46 ||
                archivoPdf[4] != 0x2D)
            {
                throw new ArgumentException(
                    "El archivo seleccionado no contiene una cabecera PDF válida.");
            }

            if (nombreArchivoPdf.Length > 255)
                throw new ArgumentException(
                    "El nombre del archivo no puede superar los 255 caracteres.");

            if (string.IsNullOrWhiteSpace(usuarioEmision))
                throw new ArgumentException(
                    "El usuario que adjunta la resolución es obligatorio.");

            if (usuarioEmision.Trim().Length > 200)
                throw new ArgumentException(
                    "El usuario no puede superar los 200 caracteres.");

            // 2. CONEXIÓN Y TRANSACCIÓN
            string cadena = _configuration["ConexionSQL:Licencia:Conexion"]
                ?? throw new InvalidOperationException(
                    "No existe la cadena de conexión ConexionSQL.");

            await using var connection = new SqlConnection(cadena);
            await connection.OpenAsync();

            await using var transaction = await connection.BeginTransactionAsync();

            try
            {
                // 3. VERIFICAR Y BLOQUEAR LA RESOLUCIÓN
                string consultaVerificar = @"
            SELECT
                IdResolucionPub,
                EstadoResolucionPub,
                ModalidadResolucionPub,
                TipoResolucionPub,
                NumeroAutorizacionPub
            FROM [Autorizacion].[Publicidad_Resoluciones]
                WITH (UPDLOCK, HOLDLOCK)
            WHERE IdSolicitudPub = @IdSolicitudPub;";

                int idResolucion;
                string estadoActual;
                string modalidadActual;
                string tipoResolucionActual;
                string numeroAutorizacionActual;

                await using (var comando = new SqlCommand(
                    consultaVerificar,
                    connection,
                    (SqlTransaction)transaction))
                {
                    comando.Parameters.Add(
                        "@IdSolicitudPub", SqlDbType.Int).Value =
                        idSolicitudPub;

                    await using var reader = await comando.ExecuteReaderAsync();

                    if (!await reader.ReadAsync())
                        throw new InvalidOperationException(
                            "No existe una resolución registrada para esta solicitud.");

                    idResolucion = reader.GetInt32(
                        reader.GetOrdinal("IdResolucionPub"));

                    estadoActual = reader.GetString(
                        reader.GetOrdinal("EstadoResolucionPub"));

                    modalidadActual = reader.GetString(
                        reader.GetOrdinal("ModalidadResolucionPub"));

                    tipoResolucionActual = reader.GetString(
                        reader.GetOrdinal("TipoResolucionPub"));

                    numeroAutorizacionActual =
                        reader.IsDBNull(reader.GetOrdinal("NumeroAutorizacionPub"))
                        ? null
                        : reader.GetString(
                            reader.GetOrdinal("NumeroAutorizacionPub"));
                }

                // 4. VALIDAR ESTADO ACTUAL
                if (estadoActual == "ANULADO")
                    throw new InvalidOperationException(
                        "No se puede adjuntar un PDF a una resolución anulada.");

                if (estadoActual == "ATENDIDO")
                    throw new InvalidOperationException(
                        "La resolución ya se encuentra atendida.");

                if (modalidadActual != "GENERADO")
                    throw new InvalidOperationException(
                        "La resolución no se encuentra en modalidad GENERADA.");

                // 5. GENERAR NUMERO DE AUTORIZACION
                // Solamente para resoluciones PROCEDENTES.
                // Si ya tiene número, se conserva.

                string numeroAutorizacionPub = numeroAutorizacionActual;
                DateTime fechaEmisionSistema;

                if (string.Equals(
                    tipoResolucionActual.Trim(),
                    "PROCEDENTE",
                    StringComparison.OrdinalIgnoreCase)
                    && string.IsNullOrWhiteSpace(numeroAutorizacionActual))
                {
                    // 5.1 INCREMENTAR CORRELATIVO GLOBAL
                    string consultaCorrelativo = @"
                UPDATE [Autorizacion].[Publicidad_CorrelativoAutorizacion]
                SET UltimoCorrelativo = UltimoCorrelativo + 1
                OUTPUT INSERTED.UltimoCorrelativo
                WHERE IdControl = 1
                  AND UltimoCorrelativo < 9223372036854775807;";

                    long nuevoCorrelativo;

                    await using (var comandoCorrelativo = new SqlCommand(
                        consultaCorrelativo,
                        connection,
                        (SqlTransaction)transaction))
                    {
                        object resultado =
                            await comandoCorrelativo.ExecuteScalarAsync();

                        if (resultado == null || resultado == DBNull.Value)
                            throw new InvalidOperationException(
                                "No se pudo generar el correlativo de autorización. " +
                                "Verifique la tabla de control.");

                        nuevoCorrelativo = Convert.ToInt64(resultado);
                    }

                    // 5.2 OBTENER FECHA DE EMISION DEL SERVIDOR SQL
                    string consultaFechaEmision = @"
                SELECT SYSDATETIME();";

                    await using (var comandoFecha = new SqlCommand(
                        consultaFechaEmision,
                        connection,
                        (SqlTransaction)transaction))
                    {
                        fechaEmisionSistema =
                            Convert.ToDateTime(
                                await comandoFecha.ExecuteScalarAsync());
                    }

                    // 5.3 CONSTRUIR NUMERO DE AUTORIZACION
                    // D4 = minimo cuatro dígitos.
                    // Si supera 9999, continúa con cinco o más dígitos.

                    numeroAutorizacionPub =
                        nuevoCorrelativo.ToString("D4")
                        + "-"
                        + fechaEmisionSistema.Year.ToString();
                }
                else
                {
                    // Para resoluciones IMPROCEDENTES no se genera número.
                    // Si ya existe uno, se conserva.
                    string consultaFechaEmision = @"
                SELECT SYSDATETIME();";

                    await using (var comandoFecha = new SqlCommand(
                        consultaFechaEmision,
                        connection,
                        (SqlTransaction)transaction))
                    {
                        fechaEmisionSistema =
                            Convert.ToDateTime(
                                await comandoFecha.ExecuteScalarAsync());
                    }
                }

                // 6. GUARDAR DATOS DE RESOLUCION, PDF Y NUMERO DE AUTORIZACION
                string consultaActualizar = @"
            UPDATE [Autorizacion].[Publicidad_Resoluciones]
            SET
                NumeroResolucionPub = @NumeroResolucionPub,
                FechaResolucionPub = @FechaResolucionPub,
                NumeroAutorizacionPub = @NumeroAutorizacionPub,
                ArchivoPdfPub = @ArchivoPdfPub,
                NombreArchivoPdfPub = @NombreArchivoPdfPub,
                ModalidadResolucionPub = 'ADJUNTADO',
                EstadoResolucionPub = 'ATENDIDO',
                FechaEmisionSistemaPub = @FechaEmisionSistemaPub,
                UsuarioEmisionPub = @UsuarioEmisionPub
            WHERE IdResolucionPub = @IdResolucionPub;";

                await using (var comandoActualizar = new SqlCommand(
                    consultaActualizar,
                    connection,
                    (SqlTransaction)transaction))
                {
                    comandoActualizar.Parameters.Add(
                        "@NumeroResolucionPub", SqlDbType.NVarChar, 150).Value =
                        numeroResolucionPub.Trim();

                    comandoActualizar.Parameters.Add(
                        "@FechaResolucionPub", SqlDbType.Date).Value =
                        fechaResolucionPub.Date;

                    comandoActualizar.Parameters.Add(
                        "@NumeroAutorizacionPub", SqlDbType.VarChar, 30).Value =
                        (object)numeroAutorizacionPub ?? DBNull.Value;

                    comandoActualizar.Parameters.Add(
                        "@ArchivoPdfPub", SqlDbType.VarBinary, -1).Value =
                        archivoPdf;

                    comandoActualizar.Parameters.Add(
                        "@NombreArchivoPdfPub", SqlDbType.NVarChar, 255).Value =
                        nombreArchivoPdf.Trim();

                    comandoActualizar.Parameters.Add(
                        "@FechaEmisionSistemaPub", SqlDbType.DateTime2).Value =
                        fechaEmisionSistema;

                    comandoActualizar.Parameters.Add(
                        "@UsuarioEmisionPub", SqlDbType.NVarChar, 200).Value =
                        usuarioEmision.Trim();

                    comandoActualizar.Parameters.Add(
                        "@IdResolucionPub", SqlDbType.Int).Value =
                        idResolucion;

                    int filasActualizadas =
                        await comandoActualizar.ExecuteNonQueryAsync();

                    if (filasActualizadas != 1)
                        throw new InvalidOperationException(
                            "No se pudo actualizar la resolución.");
                }

                // 7. REGISTRAR AUDITORIA
                string consultaAuditoria = @"
            INSERT INTO [Autorizacion].[Publicidad_Resoluciones_Auditoria]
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
                'ADJUNTAR_PDF',
                'EN PROCESO',
                'ATENDIDO',
                @DescripcionPub,
                @UsuarioAuditoriaPub,
                SYSDATETIME()
            );";

                await using (var comandoAuditoria = new SqlCommand(
                    consultaAuditoria,
                    connection,
                    (SqlTransaction)transaction))
                {
                    comandoAuditoria.Parameters.Add(
                        "@IdResolucionPub", SqlDbType.Int).Value =
                        idResolucion;

                    comandoAuditoria.Parameters.Add(
                        "@IdSolicitudPub", SqlDbType.Int).Value =
                        idSolicitudPub;

                    string descripcion =
                        "Se adjuntó el PDF oficial de la resolución " +
                        numeroResolucionPub.Trim() +
                        ", con fecha " +
                        fechaResolucionPub.ToString("dd/MM/yyyy") +
                        ". Archivo: " +
                        nombreArchivoPdf.Trim() +
                        ". La resolución pasó al estado ATENDIDO.";

                    if (!string.IsNullOrWhiteSpace(numeroAutorizacionPub))
                    {
                        descripcion +=
                            " Número de autorización generado: " +
                            numeroAutorizacionPub + ".";
                    }

                    comandoAuditoria.Parameters.Add(
                        "@DescripcionPub", SqlDbType.NVarChar, 1000).Value =
                        descripcion;

                    comandoAuditoria.Parameters.Add(
                        "@UsuarioAuditoriaPub", SqlDbType.NVarChar, 200).Value =
                        usuarioEmision.Trim();

                    await comandoAuditoria.ExecuteNonQueryAsync();
                }

                // 8. CONFIRMAR TRANSACCION
                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }



        public async Task<(byte[]? ArchivoPdf, string? NombreArchivoPdf)>
    ObtenerPdfResolucionPorSolicitud(int idSolicitudPub)
        {
            string cadena = _configuration["ConexionSQL:Licencia:Conexion"]
                ?? throw new InvalidOperationException(
                    "No existe la cadena de conexión ConexionSQL.");

            await using var connection = new SqlConnection(cadena);
            await connection.OpenAsync();

            string consulta = @"
        SELECT
            ArchivoPdfPub,
            NombreArchivoPdfPub
        FROM [Autorizacion].[Publicidad_Resoluciones]
        WHERE IdSolicitudPub = @IdSolicitudPub
          AND EstadoResolucionPub = 'ATENDIDO'
          AND ModalidadResolucionPub = 'ADJUNTADO';";

            await using var comando = new SqlCommand(consulta, connection);

            comando.Parameters.Add("@IdSolicitudPub", SqlDbType.Int).Value =
                idSolicitudPub;

            await using var reader = await comando.ExecuteReaderAsync();

            if (!await reader.ReadAsync())
                return (null, null);

            byte[]? archivoPdf = reader.IsDBNull(
                reader.GetOrdinal("ArchivoPdfPub"))
                ? null
                : (byte[])reader["ArchivoPdfPub"];

            string? nombreArchivoPdf = reader.IsDBNull(
                reader.GetOrdinal("NombreArchivoPdfPub"))
                ? null
                : reader.GetString(
                    reader.GetOrdinal("NombreArchivoPdfPub"));

            return (archivoPdf, nombreArchivoPdf);
        }




    }
}
