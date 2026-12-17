
using Microsoft.Data.SqlClient;
using SISLICBACK.Model.Publicidad.Solicitud;
using System.Data;

namespace SISLICBACK.Services.Publicidad.Solicitud
{
    public class SolicitudPubService
    {
        private readonly IConfiguration _configuration;

        public SolicitudPubService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task<(bool Exito, string Mensaje, int? Id, string? NumeroSolicitud, DateTime? FechaRegistro)>
    RegistrarSolicitud(RegistroSolicitudModel model, string usuario)
        {
            usuario = usuario?.Trim() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(usuario))
            {
                return (false,
    "No se pudo identificar al usuario que realiza el registro.",
    null, null, null);
            }

            if (model.IdSolicitante <= 0)
            {
                return (false, "El solicitante no es válido.", null, null, null);
            }

            if (model.Requisitos == null)
            {
                return (false, "La lista de requisitos no es válida.", null, null, null);
            }

            if (model.Requisitos.Any(r =>
                string.IsNullOrWhiteSpace(r.GrupoRequisitoPub) ||
                string.IsNullOrWhiteSpace(r.CodigoRequisitoPub)))
            {
                return (false, "Existen requisitos sin grupo o código.", null, null, null);
            }

            // Evitar códigos duplicados por la restricción UNIQUE actual

            // Evitar requisitos duplicados dentro del mismo grupo
            if (model.Requisitos
                .GroupBy(r => new
                {
                    Grupo = r.GrupoRequisitoPub.Trim(),
                    Codigo = r.CodigoRequisitoPub.Trim()
                })
                .Any(g => g.Count() > 1))
            {
                return (false,
                    "Existen requisitos duplicados dentro del mismo grupo.",
                    null, null, null);
            }


            if (usuario.Length > 100)
            {
                return (false, "El usuario supera los 100 caracteres permitidos.",
                    null, null, null);
            }


            // VALIDAR CAMPOS OBLIGATORIOS
            if (string.IsNullOrWhiteSpace(model.NumeroExpedientePub) ||
                string.IsNullOrWhiteSpace(model.UbicacionFisicaPub) ||
                string.IsNullOrWhiteSpace(model.TipologiaPublicidadPub) ||
                string.IsNullOrWhiteSpace(model.ClasificacionTecnicaPub) ||
                string.IsNullOrWhiteSpace(model.EstructuraMarcoPub) ||
                string.IsNullOrWhiteSpace(model.MaterialPredominantePub) ||
                string.IsNullOrWhiteSpace(model.DireccionGeograficaPub) ||
                string.IsNullOrWhiteSpace(model.ZonaUrbanaPub) ||
                string.IsNullOrWhiteSpace(model.ZonificacionPub))
            {
                return (false, "Debe completar todos los campos obligatorios.", null, null, null);
            }

            // VALIDAR FECHA DEL EXPEDIENTE
            if (model.FechaExpedientePub == default)
            {
                return (false, "La fecha del expediente es obligatoria.", null, null, null);
            }

            // VALIDAR DIMENSIONES
            if (model.MedidaBasePub <= 0 ||
                model.MedidaAlturaPub <= 0 ||
                model.NumeroCarasPub <= 0)
            {
                return (false, "Las dimensiones y el número de caras deben ser mayores a cero.", null, null, null);
            }

            // VALIDAR TEMPORALIDAD
            if (string.Equals(model.TipoTemporalidadPub?.Trim(), "TEMPORAL", StringComparison.OrdinalIgnoreCase))
            {
                if (!model.FechaInicioTemporalidadPub.HasValue ||
                    !model.FechaFinalTemporalidadPub.HasValue ||
                    model.FechaFinalTemporalidadPub < model.FechaInicioTemporalidadPub)
                {
                    return (false, "Las fechas de temporalidad no son válidas.", null, null, null);
                }
            }
            else if (string.Equals(model.TipoTemporalidadPub?.Trim(), "INDEFINIDO", StringComparison.OrdinalIgnoreCase))
            {
                if (model.FechaInicioTemporalidadPub.HasValue ||
                    model.FechaFinalTemporalidadPub.HasValue)
                {
                    return (false, "La temporalidad indefinida no debe contener fechas.", null, null, null);
                }
            }
            else
            {
                return (false, "El tipo de temporalidad no es válido.", null, null, null);
            }

            string cadena = _configuration["ConexionSQL:Licencia:Conexion"]
                ?? throw new InvalidOperationException(
                    "No existe la cadena de conexión ConexionSQL.");

            await using var connection = new SqlConnection(cadena);
            await connection.OpenAsync();

            await using var transaction =
                (SqlTransaction)await connection.BeginTransactionAsync(
                    IsolationLevel.Serializable);

            try
            {
                // 1. BLOQUEAR LA GENERACIÓN DEL CORRELATIVO ANUAL

                int anio = DateTime.Now.Year;

                string prefijo = $"PUB-{anio}-";

                await using (var cmdBloqueo = new SqlCommand(@"
                    DECLARE @resultado INT;

                    EXEC @resultado = sp_getapplock
                        @Resource = @recurso,
                        @LockMode = 'Exclusive',
                        @LockOwner = 'Transaction',
                        @LockTimeout = 15000;

                    SELECT @resultado;",
                    connection, transaction))
                {
                    cmdBloqueo.Parameters.Add("@recurso",
                        SqlDbType.NVarChar, 255).Value =
                        $"PublicidadSolicitudNumero_{anio}";

                    int resultado = Convert.ToInt32(
                        await cmdBloqueo.ExecuteScalarAsync());

                    if (resultado < 0)
                    {
                        throw new Exception(
                            "No se pudo obtener el bloqueo para generar el número de solicitud.");
                    }
                }

                // 2. OBTENER EL SIGUIENTE CORRELATIVO


                string sqlCorrelativo = @"
    SELECT ISNULL(
        MAX(
            CASE
                WHEN ISNUMERIC(
                    SUBSTRING(
                        NumeroSolicitudPub,
                        LEN(@prefijo) + 1,
                        20
                    )
                ) = 1
                THEN CAST(
                    SUBSTRING(
                        NumeroSolicitudPub,
                        LEN(@prefijo) + 1,
                        20
                    ) AS BIGINT
                )
                ELSE NULL
            END
        ), 0
    ) + 1
    FROM [Autorizacion].[Publicidad_Solicitud]
    WHERE NumeroSolicitudPub LIKE @prefijo + '%';";


                long correlativo;

                await using (var cmdCorrelativo =
                    new SqlCommand(sqlCorrelativo, connection, transaction))
                {
                    cmdCorrelativo.Parameters.Add("@prefijo",
                        SqlDbType.VarChar, 20).Value = prefijo;

                    correlativo = Convert.ToInt64(
                        await cmdCorrelativo.ExecuteScalarAsync());
                }

                string numeroSolicitud =
                    $"{prefijo}{correlativo:D6}";

                // 3. INSERTAR LA SOLICITUD PRINCIPAL

                string sqlSolicitud = @"
                    INSERT INTO [Autorizacion].[Publicidad_Solicitud]
                    (
                        NumeroSolicitudPub,
                        IdSolicitante,
                        NumeroExpedientePub,
                        FechaExpedientePub,
                        UbicacionFisicaPub,
                        DescripcionUbicacionOtrosPub,
                        TipologiaPublicidadPub,
                        DescripcionTipologiaOtrosPub,
                        ClasificacionTecnicaPub,
                        DescripcionClasificacionOtrosPub,
                        EstructuraMarcoPub,
                        DescripcionEstructuraOtrosPub,
                        MaterialPredominantePub,
                        DescripcionMaterialOtrosPub,
                        DireccionGeograficaPub,
                        CoordenadasPub,
                        LeyendaPub,
                        ZonaUrbanaPub,
                        ZonificacionPub,
                        MedidaBasePub,
                        MedidaAlturaPub,
                        NumeroCarasPub,
                        TipoTemporalidadPub,
                        FechaInicioTemporalidadPub,
                        FechaFinalTemporalidadPub,
                        HorarioFuncionamientoPub,
                        NumeroLicenciaPub,
                        AnioLicenciaPub,
                        DistritoLicenciaPub,
                        UsuarioRegistraPub
                    )
                    VALUES
                    (
                        @NumeroSolicitudPub,
                        @IdSolicitante,
                        @NumeroExpedientePub,
                        @FechaExpedientePub,
                        @UbicacionFisicaPub,
                        @DescripcionUbicacionOtrosPub,
                        @TipologiaPublicidadPub,
                        @DescripcionTipologiaOtrosPub,
                        @ClasificacionTecnicaPub,
                        @DescripcionClasificacionOtrosPub,
                        @EstructuraMarcoPub,
                        @DescripcionEstructuraOtrosPub,
                        @MaterialPredominantePub,
                        @DescripcionMaterialOtrosPub,
                        @DireccionGeograficaPub,
                        @CoordenadasPub,
                        @LeyendaPub,
                        @ZonaUrbanaPub,
                        @ZonificacionPub,
                        @MedidaBasePub,
                        @MedidaAlturaPub,
                        @NumeroCarasPub,
                        @TipoTemporalidadPub,
                        @FechaInicioTemporalidadPub,
                        @FechaFinalTemporalidadPub,
                        @HorarioFuncionamientoPub,
                        @NumeroLicenciaPub,
                        @AnioLicenciaPub,
                        @DistritoLicenciaPub,
                        @UsuarioRegistraPub
                    );

                    DECLARE @Id INT = CAST(SCOPE_IDENTITY() AS INT);

SELECT
    IdSolicitudPub,
    FechaRegistroPub
FROM [Autorizacion].[Publicidad_Solicitud]
WHERE IdSolicitudPub = @Id;";


                int idSolicitud;
                DateTime fechaRegistro;

                await using (var cmdSolicitud =
                    new SqlCommand(sqlSolicitud, connection, transaction))
                {
                    cmdSolicitud.Parameters.Add("@NumeroSolicitudPub",
                        SqlDbType.VarChar, 20).Value = numeroSolicitud;

                    cmdSolicitud.Parameters.Add("@IdSolicitante",
                        SqlDbType.Int).Value = model.IdSolicitante;

                    cmdSolicitud.Parameters.Add("@NumeroExpedientePub",
                        SqlDbType.VarChar, 50).Value =
                        model.NumeroExpedientePub.Trim();

                    cmdSolicitud.Parameters.Add("@FechaExpedientePub",
                        SqlDbType.Date).Value = model.FechaExpedientePub.Date;

                    AgregarTexto(cmdSolicitud, "@UbicacionFisicaPub",
                        model.UbicacionFisicaPub, 200);

                    AgregarTexto(cmdSolicitud, "@DescripcionUbicacionOtrosPub",
                        model.DescripcionUbicacionOtrosPub, 400);

                    AgregarTexto(cmdSolicitud, "@TipologiaPublicidadPub",
                        model.TipologiaPublicidadPub, 200);

                    AgregarTexto(cmdSolicitud, "@DescripcionTipologiaOtrosPub",
                        model.DescripcionTipologiaOtrosPub, 400);

                    AgregarTexto(cmdSolicitud, "@ClasificacionTecnicaPub",
                        model.ClasificacionTecnicaPub, 200);

                    AgregarTexto(cmdSolicitud, "@DescripcionClasificacionOtrosPub",
                        model.DescripcionClasificacionOtrosPub, 400);

                    AgregarTexto(cmdSolicitud, "@EstructuraMarcoPub",
                        model.EstructuraMarcoPub, 200);

                    AgregarTexto(cmdSolicitud, "@DescripcionEstructuraOtrosPub",
                        model.DescripcionEstructuraOtrosPub, 400);

                    AgregarTexto(cmdSolicitud, "@MaterialPredominantePub",
                        model.MaterialPredominantePub, 200);

                    AgregarTexto(cmdSolicitud, "@DescripcionMaterialOtrosPub",
                        model.DescripcionMaterialOtrosPub, 400);

                    AgregarTexto(cmdSolicitud, "@DireccionGeograficaPub",
                        model.DireccionGeograficaPub, 600);

                    AgregarTexto(cmdSolicitud, "@CoordenadasPub",
                        model.CoordenadasPub, 500, SqlDbType.VarChar);

                    AgregarTexto(cmdSolicitud, "@LeyendaPub",
                        model.LeyendaPub, 1000, SqlDbType.VarChar);

                    AgregarTexto(cmdSolicitud, "@ZonaUrbanaPub",
                        model.ZonaUrbanaPub, 300);

                    AgregarTexto(cmdSolicitud, "@ZonificacionPub",
                        model.ZonificacionPub, 300);

                    cmdSolicitud.Parameters.Add("@MedidaBasePub",
                        SqlDbType.Decimal).Value = model.MedidaBasePub;

                    cmdSolicitud.Parameters["@MedidaBasePub"].Precision = 10;
                    cmdSolicitud.Parameters["@MedidaBasePub"].Scale = 2;

                    cmdSolicitud.Parameters.Add("@MedidaAlturaPub",
                        SqlDbType.Decimal).Value = model.MedidaAlturaPub;

                    cmdSolicitud.Parameters["@MedidaAlturaPub"].Precision = 10;
                    cmdSolicitud.Parameters["@MedidaAlturaPub"].Scale = 2;

                    cmdSolicitud.Parameters.Add("@NumeroCarasPub",
                        SqlDbType.Int).Value = model.NumeroCarasPub;

                    AgregarTexto(cmdSolicitud, "@TipoTemporalidadPub",
                        model.TipoTemporalidadPub, 20,
                        SqlDbType.VarChar);

                    cmdSolicitud.Parameters.Add("@FechaInicioTemporalidadPub",
                        SqlDbType.Date).Value =
                        (object?)model.FechaInicioTemporalidadPub?.Date
                        ?? DBNull.Value;

                    cmdSolicitud.Parameters.Add("@FechaFinalTemporalidadPub",
                        SqlDbType.Date).Value =
                        (object?)model.FechaFinalTemporalidadPub?.Date
                        ?? DBNull.Value;

                    AgregarTexto(cmdSolicitud, "@HorarioFuncionamientoPub",
                        model.HorarioFuncionamientoPub, 1000);

                    AgregarTexto(cmdSolicitud, "@NumeroLicenciaPub",
                        model.NumeroLicenciaPub, 100);

                    cmdSolicitud.Parameters.Add("@AnioLicenciaPub",
                        SqlDbType.Int).Value =
                        (object?)model.AnioLicenciaPub ?? DBNull.Value;

                    AgregarTexto(cmdSolicitud, "@DistritoLicenciaPub",
                        model.DistritoLicenciaPub, 300);

                    AgregarTexto(cmdSolicitud, "@UsuarioRegistraPub",
                        usuario, 100, SqlDbType.VarChar);

                    await using (var reader = await cmdSolicitud.ExecuteReaderAsync())
                    {
                        if (!await reader.ReadAsync())
                        {
                            throw new InvalidOperationException(
                                "No se pudo recuperar la fecha de registro.");
                        }

                        idSolicitud = reader.GetInt32(0);
                        fechaRegistro = reader.GetDateTime(1);
                    }
                }

                // 4. INSERTAR LOS REQUISITOS DE LA SOLICITUD


                // 4. INSERTAR LOS REQUISITOS DE LA SOLICITUD

                string sqlRequisito = @"
    INSERT INTO [Autorizacion].[Publicidad_Solicitud_Requisitos]
    (
        IdSolicitudPub,
        IdCatalogoRequisitoPub,
        GrupoRequisitoPub,
        CodigoRequisitoPub,
        PresentadoPub,
        UsuarioRegistraPub
    )
    SELECT
        @IdSolicitudPub,
        c.IdCatalogoRequisitoPub,
        @GrupoRequisitoPub,
        @CodigoRequisitoPub,
        @PresentadoPub,
        @UsuarioRegistraPub
    FROM [Autorizacion].[Publicidad_Catalogo_Requisitos] c
    WHERE c.GrupoRequisitoPub = @GrupoRequisitoPub
      AND c.CodigoRequisitoPub = @CodigoRequisitoPub;";

                foreach (var requisito in model.Requisitos)
                {
                    await using var cmdRequisito =
                        new SqlCommand(sqlRequisito, connection, transaction);

                    cmdRequisito.Parameters.Add("@IdSolicitudPub",
                        SqlDbType.Int).Value = idSolicitud;

                    AgregarTexto(cmdRequisito, "@GrupoRequisitoPub",
                        requisito.GrupoRequisitoPub.Trim(), 100,
                        SqlDbType.VarChar);

                    AgregarTexto(cmdRequisito, "@CodigoRequisitoPub",
                        requisito.CodigoRequisitoPub.Trim(), 150,
                        SqlDbType.VarChar);

                    cmdRequisito.Parameters.Add("@PresentadoPub",
                        SqlDbType.Bit).Value = requisito.PresentadoPub;

                    AgregarTexto(cmdRequisito, "@UsuarioRegistraPub",
                        usuario, 100, SqlDbType.VarChar);

                    int filasInsertadas = await cmdRequisito.ExecuteNonQueryAsync();

                    if (filasInsertadas != 1)
                    {
                        throw new InvalidOperationException(
                            $"No se encontró un requisito válido en el catálogo. " +
                            $"Grupo: {requisito.GrupoRequisitoPub}, " +
                            $"Código: {requisito.CodigoRequisitoPub}.");
                    }
                }


                // 5. CONFIRMAR TODA LA TRANSACCIÓN

                await transaction.CommitAsync();

                return (true,
                    "Solicitud registrada correctamente.",
                    idSolicitud,
                    numeroSolicitud,
                    fechaRegistro);
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        // MÉTODO AUXILIAR PARA AGREGAR PARÁMETROS DE TEXTO

        private static void AgregarTexto(
            SqlCommand comando,
            string nombre,
            string? valor,
            int longitud,
            SqlDbType tipo = SqlDbType.NVarChar)
        {
            comando.Parameters.Add(nombre, tipo, longitud).Value =
                string.IsNullOrWhiteSpace(valor)
                    ? DBNull.Value
                    : valor.Trim();
        }





        public async Task<List<CatalogoRequisitoPubModel>> ListarCatalogoRequisitos()
        {
            var lista = new List<CatalogoRequisitoPubModel>();

            string cadena = _configuration["ConexionSQL:Licencia:Conexion"];

            await using var connection = new SqlConnection(cadena);
            await connection.OpenAsync();

            string sql = @"
        SELECT
            IdCatalogoRequisitoPub,
            GrupoRequisitoPub,
            CodigoRequisitoPub,
            DescripcionRequisitoPub
        FROM [Autorizacion].[Publicidad_Catalogo_Requisitos]
        WHERE EstadoPub = 1
        ORDER BY GrupoRequisitoPub, IdCatalogoRequisitoPub;";

            await using var cmd = new SqlCommand(sql, connection);

            await using var reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                lista.Add(new CatalogoRequisitoPubModel
                {
                    IdCatalogoRequisitoPub = reader.GetInt32(0),
                    GrupoRequisitoPub = reader.GetString(1),
                    CodigoRequisitoPub = reader.GetString(2),
                    DescripcionRequisitoPub = reader.GetString(3)
                });
            }

            return lista;
        }





        // =====================================================
        // OBTENER TODAS LAS SOLICITUDES DE PUBLICIDAD
        // =====================================================

        public async Task<List<VerSolicitudModel>> ObtenerSolicitudes()
        {
            var lista = new List<VerSolicitudModel>();

            string cadena = _configuration["ConexionSQL:Licencia:Conexion"]
                ?? throw new InvalidOperationException(
                    "No existe la cadena de conexión ConexionSQL.");

            await using var connection = new SqlConnection(cadena);
            await connection.OpenAsync();

            string sql = @"
    SELECT
        p.IdSolicitudPub,
        p.NumeroSolicitudPub,
        p.IdSolicitante,
        p.NumeroExpedientePub,
        p.FechaExpedientePub,
        p.FechaRegistroPub,
        p.UsuarioRegistraPub,
        p.TipoTemporalidadPub,
        p.FechaInicioTemporalidadPub,
        p.FechaFinalTemporalidadPub,

        CASE
            WHEN UPPER(LTRIM(RTRIM(ISNULL(p.TipoTemporalidadPub, '')))) = 'INDEFINIDO'
                THEN 'VIGENTE'

            WHEN p.FechaInicioTemporalidadPub IS NULL
                 OR p.FechaFinalTemporalidadPub IS NULL
                THEN 'SIN FECHAS'

            WHEN CAST(GETDATE() AS DATE)
                 BETWEEN CAST(p.FechaInicioTemporalidadPub AS DATE)
                     AND CAST(p.FechaFinalTemporalidadPub AS DATE)
                THEN 'VIGENTE'

            ELSE 'VENCIDO'
        END AS EstadoTemporalidadPub,

        s.tipo_persona AS TipoPersona,
        s.codContrib AS CodigoContribuyente,
        COALESCE(
            NULLIF(LTRIM(RTRIM(s.nombre)), ''),
            NULLIF(LTRIM(RTRIM(s.empresa_denominacion)), ''),
            NULLIF(LTRIM(RTRIM(s.denominacion)), ''),
            CONCAT(
                ISNULL(s.nombres, ''), ' ',
                ISNULL(s.apellido_pat, ''), ' ',
                ISNULL(s.apellido_mat, '')
            )
        ) AS NombreSolicitante,

        s.nrodni AS DNI,
        s.nroruc AS RUC,
        s.telefono AS Telefono,

        CASE
            WHEN p.EstadoPub = 0 THEN 'ANULADO'
            WHEN p.EstadoPub = 1 THEN 'ACTIVO'
            ELSE 'PENDIENTE'
        END AS EstadoSolicitudPub,

        ISNULL(r.EstadoResolucionPub, '') AS EstadoResolucionPub,

        r.NumeroInformeEspecialistaPub,
        r.FechaInformeEspecialistaPub,
        r.NumeroResolucionPub,
        r.FechaResolucionPub,
        r.FechaEmisionSistemaPub,
        r.TipoResolucionPub,
        r.NumeroAutorizacionPub,

        ISNULL(r.EstadoCertificadoPub, 'PENDIENTE') AS EstadoCertificadoPub,

r.NombreReciboPagoPub

    FROM [Autorizacion].[Publicidad_Solicitud] p

    INNER JOIN [Autorizacion].[Solicitante_AUT] s
        ON p.IdSolicitante = s.idSolicitante

    LEFT JOIN [Autorizacion].[Publicidad_Resoluciones] r
        ON p.IdSolicitudPub = r.IdSolicitudPub

    ORDER BY p.FechaRegistroPub DESC, p.IdSolicitudPub DESC;";

            await using var command = new SqlCommand(sql, connection);
            await using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                lista.Add(new VerSolicitudModel
                {
                    IdSolicitudPub = Convert.ToInt32(reader["IdSolicitudPub"]),
                    NumeroSolicitudPub = LeerTexto(reader, "NumeroSolicitudPub"),
                    IdSolicitante = Convert.ToInt32(reader["IdSolicitante"]),
                    NumeroExpedientePub = LeerTexto(reader, "NumeroExpedientePub"),
                    FechaExpedientePub = LeerFecha(reader, "FechaExpedientePub"),
                    FechaRegistroPub = LeerFecha(reader, "FechaRegistroPub"),
                    UsuarioRegistraPub = LeerTexto(reader, "UsuarioRegistraPub"),
                    TipoTemporalidadPub = LeerTexto(reader, "TipoTemporalidadPub"),
                    FechaInicioTemporalidadPub = LeerFecha(reader, "FechaInicioTemporalidadPub"),
                    FechaFinalTemporalidadPub = LeerFecha(reader, "FechaFinalTemporalidadPub"),
                    EstadoTemporalidadPub = LeerTexto(reader, "EstadoTemporalidadPub"),

                    TipoPersona = LeerEntero(reader, "TipoPersona"),
                    CodigoContribuyente = LeerTexto(reader, "CodigoContribuyente"),
                    NombreSolicitante = LeerTexto(reader, "NombreSolicitante"),
                    DNI = LeerTexto(reader, "DNI"),
                    RUC = LeerTexto(reader, "RUC"),
                    Telefono = LeerTexto(reader, "Telefono"),
                    EstadoSolicitudPub = LeerTexto(reader, "EstadoSolicitudPub"),
                    EstadoResolucionPub = LeerTexto(reader, "EstadoResolucionPub"),
                    NumeroInformeEspecialistaPub = LeerTexto(reader, "NumeroInformeEspecialistaPub"),
                    FechaInformeEspecialistaPub = LeerFecha(reader, "FechaInformeEspecialistaPub"),
                    NumeroResolucionPub = LeerTexto(reader, "NumeroResolucionPub"),
                    FechaResolucionPub = LeerFecha(reader, "FechaResolucionPub"),
                    FechaEmisionSistemaPub = LeerFecha(reader, "FechaEmisionSistemaPub"),
                    TipoResolucionPub = LeerTexto(reader, "TipoResolucionPub"),
                    NumeroAutorizacionPub = LeerTexto(reader, "NumeroAutorizacionPub"),
                    EstadoCertificadoPub = LeerTexto(reader, "EstadoCertificadoPub"),
                    NombreReciboPagoPub = LeerTexto(reader, "NombreReciboPagoPub")
                });
            }

            return lista;
        }



        // =====================================================
        // OBTENER UNA SOLICITUD POR SU ID
        // =====================================================

        public async Task<VerSolicitudModel?> ObtenerSolicitudPorId(int idSolicitudPub)
        {
            string cadena = _configuration["ConexionSQL:Licencia:Conexion"]
                ?? throw new InvalidOperationException(
                    "No existe la cadena de conexión ConexionSQL.");

            await using var connection = new SqlConnection(cadena);
            await connection.OpenAsync();

            string sql = @"
        SELECT
            p.*,

            s.tipo_persona AS TipoPersona,
            s.codContrib AS CodigoContribuyente,
            s.nombre AS NombreSolicitante,
            s.nombres AS Nombres,
            s.apellido_pat AS ApellidoPaterno,
            s.apellido_mat AS ApellidoMaterno,
            s.nrodni AS DNI,
            s.nroruc AS RUC,
            s.correo AS Correo,
            s.telefono AS Telefono,
            s.direccion AS DireccionSolicitante,
            s.denominacion AS Denominacion,
            s.empresa_denominacion AS EmpresaDenominacion,
            s.nombre_rl AS NombreRepresentanteLegal,
            s.id_tipoDoc_rl AS TipoDocumentoRepresentante,
            s.nroDoc_rl AS NumeroDocumentoRepresentante

        FROM [Autorizacion].[Publicidad_Solicitud] p
        INNER JOIN [Autorizacion].[Solicitante_AUT] s
            ON p.IdSolicitante = s.idSolicitante

        WHERE p.IdSolicitudPub = @IdSolicitudPub;";

            VerSolicitudModel? solicitud = null;

            await using (var command = new SqlCommand(sql, connection))
            {
                command.Parameters.Add("@IdSolicitudPub",
                    SqlDbType.Int).Value = idSolicitudPub;

                await using var reader = await command.ExecuteReaderAsync();

                if (await reader.ReadAsync())
                {
                    solicitud = new VerSolicitudModel
                    {
                        IdSolicitudPub = Convert.ToInt32(reader["IdSolicitudPub"]),
                        NumeroSolicitudPub = LeerTexto(reader, "NumeroSolicitudPub"),
                        IdSolicitante = Convert.ToInt32(reader["IdSolicitante"]),
                        NumeroExpedientePub = LeerTexto(reader, "NumeroExpedientePub"),
                        FechaExpedientePub = LeerFecha(reader, "FechaExpedientePub"),
                        FechaRegistroPub = LeerFecha(reader, "FechaRegistroPub"),

                        UbicacionFisicaPub = LeerTexto(reader, "UbicacionFisicaPub"),
                        DescripcionUbicacionOtrosPub = LeerTexto(reader, "DescripcionUbicacionOtrosPub"),
                        TipologiaPublicidadPub = LeerTexto(reader, "TipologiaPublicidadPub"),
                        DescripcionTipologiaOtrosPub = LeerTexto(reader, "DescripcionTipologiaOtrosPub"),
                        ClasificacionTecnicaPub = LeerTexto(reader, "ClasificacionTecnicaPub"),
                        DescripcionClasificacionOtrosPub = LeerTexto(reader, "DescripcionClasificacionOtrosPub"),
                        EstructuraMarcoPub = LeerTexto(reader, "EstructuraMarcoPub"),
                        DescripcionEstructuraOtrosPub = LeerTexto(reader, "DescripcionEstructuraOtrosPub"),
                        MaterialPredominantePub = LeerTexto(reader, "MaterialPredominantePub"),
                        DescripcionMaterialOtrosPub = LeerTexto(reader, "DescripcionMaterialOtrosPub"),

                        DireccionGeograficaPub = LeerTexto(reader, "DireccionGeograficaPub"),
                        CoordenadasPub = LeerTexto(reader, "CoordenadasPub"),
                        LeyendaPub = LeerTexto(reader, "LeyendaPub"),
                        ZonaUrbanaPub = LeerTexto(reader, "ZonaUrbanaPub"),
                        ZonificacionPub = LeerTexto(reader, "ZonificacionPub"),

                        MedidaBasePub = LeerDecimal(reader, "MedidaBasePub"),
                        MedidaAlturaPub = LeerDecimal(reader, "MedidaAlturaPub"),
                        MedidaAreaPub = LeerDecimal(reader, "MedidaAreaPub"),
                        NumeroCarasPub = LeerEntero(reader, "NumeroCarasPub"),

                        TipoTemporalidadPub = LeerTexto(reader, "TipoTemporalidadPub"),
                        FechaInicioTemporalidadPub = LeerFecha(reader, "FechaInicioTemporalidadPub"),
                        FechaFinalTemporalidadPub = LeerFecha(reader, "FechaFinalTemporalidadPub"),
                        HorarioFuncionamientoPub = LeerTexto(reader, "HorarioFuncionamientoPub"),

                        NumeroLicenciaPub = LeerTexto(reader, "NumeroLicenciaPub"),
                        AnioLicenciaPub = LeerEntero(reader, "AnioLicenciaPub"),
                        DistritoLicenciaPub = LeerTexto(reader, "DistritoLicenciaPub"),

                        UsuarioRegistraPub = LeerTexto(reader, "UsuarioRegistraPub"),

                        TipoPersona = LeerEntero(reader, "TipoPersona"),
                        CodigoContribuyente = LeerTexto(reader, "CodigoContribuyente"),
                        NombreSolicitante = LeerTexto(reader, "NombreSolicitante"),
                        Nombres = LeerTexto(reader, "Nombres"),
                        ApellidoPaterno = LeerTexto(reader, "ApellidoPaterno"),
                        ApellidoMaterno = LeerTexto(reader, "ApellidoMaterno"),
                        DNI = LeerTexto(reader, "DNI"),
                        RUC = LeerTexto(reader, "RUC"),
                        Correo = LeerTexto(reader, "Correo"),
                        Telefono = LeerTexto(reader, "Telefono"),
                        DireccionSolicitante = LeerTexto(reader, "DireccionSolicitante"),
                        Denominacion = LeerTexto(reader, "Denominacion"),
                        EmpresaDenominacion = LeerTexto(reader, "EmpresaDenominacion"),
                        NombreRepresentanteLegal = LeerTexto(reader, "NombreRepresentanteLegal"),
                        TipoDocumentoRepresentante = LeerTexto(reader, "TipoDocumentoRepresentante"),
                        NumeroDocumentoRepresentante = LeerTexto(reader, "NumeroDocumentoRepresentante")
                    };
                }
            }

            if (solicitud == null)
                return null;

            // RECUPERAR LOS REQUISITOS

            string sqlRequisitos = @"
        SELECT
            IdRequisitoPub,
            IdCatalogoRequisitoPub,
            GrupoRequisitoPub,
            CodigoRequisitoPub,
            PresentadoPub
        FROM [Autorizacion].[Publicidad_Solicitud_Requisitos]
        WHERE IdSolicitudPub = @IdSolicitudPub
        ORDER BY IdRequisitoPub;";

            await using (var command = new SqlCommand(sqlRequisitos, connection))
            {
                command.Parameters.Add("@IdSolicitudPub",
                    SqlDbType.Int).Value = idSolicitudPub;

                await using var reader = await command.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    solicitud.Requisitos.Add(new VerSolicitudRequisitoModel
                    {
                        IdRequisitoPub = Convert.ToInt32(reader["IdRequisitoPub"]),
                        IdCatalogoRequisitoPub = Convert.ToInt32(reader["IdCatalogoRequisitoPub"]),
                        GrupoRequisitoPub = LeerTexto(reader, "GrupoRequisitoPub"),
                        CodigoRequisitoPub = LeerTexto(reader, "CodigoRequisitoPub"),
                        PresentadoPub = Convert.ToBoolean(reader["PresentadoPub"])
                    });
                }
            }

            return solicitud;
        }



        // =====================================================
        // MÉTODOS AUXILIARES PARA LEER DATOS SQL
        // =====================================================

        private static string? LeerTexto(SqlDataReader reader, string columna)
        {
            return reader[columna] == DBNull.Value
                ? null
                : Convert.ToString(reader[columna]);
        }

        private static int? LeerEntero(SqlDataReader reader, string columna)
        {
            return reader[columna] == DBNull.Value
                ? null
                : Convert.ToInt32(reader[columna]);
        }

        private static decimal? LeerDecimal(SqlDataReader reader, string columna)
        {
            return reader[columna] == DBNull.Value
                ? null
                : Convert.ToDecimal(reader[columna]);
        }

        private static DateTime? LeerFecha(SqlDataReader reader, string columna)
        {
            return reader[columna] == DBNull.Value
                ? null
                : Convert.ToDateTime(reader[columna]);
        }


        // =====================================================
        // ANULAR TRÁMITE DE SOLICITUD DE PUBLICIDAD
        // =====================================================



        public async Task<(bool Exito, string Mensaje)> AnularSolicitud(
            int idSolicitudPub,
            string motivoAnulacionPub,
            string usuarioAnulacionPub)
        {
            if (idSolicitudPub <= 0)
                return (false, "El identificador de la solicitud no es válido.");

            motivoAnulacionPub = motivoAnulacionPub?.Trim() ?? string.Empty;
            usuarioAnulacionPub = usuarioAnulacionPub?.Trim() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(motivoAnulacionPub))
                return (false, "Debe indicar el motivo de la anulación.");

            if (motivoAnulacionPub.Length > 500)
                return (false, "El motivo de anulación no puede superar los 500 caracteres.");

            if (string.IsNullOrWhiteSpace(usuarioAnulacionPub))
                return (false, "No se pudo identificar al usuario que realiza la anulación.");

            if (usuarioAnulacionPub.Length > 100)
                return (false, "El usuario supera los 100 caracteres permitidos.");

            string cadena = _configuration["ConexionSQL:Licencia:Conexion"]
                ?? throw new InvalidOperationException(
                    "No existe la cadena de conexión ConexionSQL.");

            await using var connection = new SqlConnection(cadena);
            await connection.OpenAsync();

            await using var transaction =
                (SqlTransaction)await connection.BeginTransactionAsync(
                    IsolationLevel.Serializable);

            try
            {
                string sql = @"
            DECLARE @Existe BIT = 0;
            DECLARE @EstadoSolicitud INT;

            SELECT
                @Existe = 1,
                @EstadoSolicitud = EstadoPub
            FROM [Autorizacion].[Publicidad_Solicitud]
                WITH (UPDLOCK, HOLDLOCK)
            WHERE IdSolicitudPub = @IdSolicitudPub;

            IF @Existe = 0
            BEGIN
                SELECT 0;
                RETURN;
            END;

            IF @EstadoSolicitud = 0
            BEGIN
                SELECT 2;
                RETURN;
            END;

            UPDATE [Autorizacion].[Publicidad_Solicitud]
            SET
                EstadoPub = 0,
                FechaAnulacionPub = GETDATE(),
                MotivoAnulacionPub = @MotivoAnulacionPub,
                UsuarioAnulacionPub = @UsuarioAnulacionPub
            WHERE IdSolicitudPub = @IdSolicitudPub;

            UPDATE [Autorizacion].[Publicidad_Resoluciones]
            SET EstadoResolucionPub = 'ANULADO'
            WHERE IdSolicitudPub = @IdSolicitudPub;

            SELECT 1;
        ";

                int resultado;

                await using (var command = new SqlCommand(
                    sql, connection, transaction))
                {
                    command.Parameters.Add("@IdSolicitudPub",
                        SqlDbType.Int).Value = idSolicitudPub;

                    command.Parameters.Add("@MotivoAnulacionPub",
                        SqlDbType.VarChar, 500).Value = motivoAnulacionPub;

                    command.Parameters.Add("@UsuarioAnulacionPub",
                        SqlDbType.VarChar, 100).Value = usuarioAnulacionPub;

                    resultado = Convert.ToInt32(
                        await command.ExecuteScalarAsync());
                }

                if (resultado == 0)
                {
                    await transaction.RollbackAsync();
                    return (false, "La solicitud no existe.");
                }

                if (resultado == 2)
                {
                    await transaction.RollbackAsync();
                    return (false, "La solicitud ya se encuentra anulada.");
                }

                await transaction.CommitAsync();

                return (true, "La solicitud se anuló correctamente.");
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }




    }
}
