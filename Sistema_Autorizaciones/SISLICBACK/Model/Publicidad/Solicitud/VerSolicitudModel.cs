namespace SISLICBACK.Model.Publicidad.Solicitud
{
    public class VerSolicitudModel
    {
        // SOLICITUD
        public int IdSolicitudPub { get; set; }
        public string? NumeroSolicitudPub { get; set; }
        public int IdSolicitante { get; set; }
        public string? NumeroExpedientePub { get; set; }
        public DateTime? FechaExpedientePub { get; set; }
        public DateTime? FechaRegistroPub { get; set; }

        public string? UbicacionFisicaPub { get; set; }
        public string? DescripcionUbicacionOtrosPub { get; set; }
        public string? TipologiaPublicidadPub { get; set; }
        public string? DescripcionTipologiaOtrosPub { get; set; }
        public string? ClasificacionTecnicaPub { get; set; }
        public string? DescripcionClasificacionOtrosPub { get; set; }
        public string? EstructuraMarcoPub { get; set; }
        public string? DescripcionEstructuraOtrosPub { get; set; }
        public string? MaterialPredominantePub { get; set; }
        public string? DescripcionMaterialOtrosPub { get; set; }

        public string? DireccionGeograficaPub { get; set; }
        public string? ZonaUrbanaPub { get; set; }
        public string? ZonificacionPub { get; set; }

        public decimal? MedidaBasePub { get; set; }
        public decimal? MedidaAlturaPub { get; set; }
        public decimal? MedidaAreaPub { get; set; }
        public int? NumeroCarasPub { get; set; }

        public string? TipoTemporalidadPub { get; set; }
        public DateTime? FechaInicioTemporalidadPub { get; set; }
        public DateTime? FechaFinalTemporalidadPub { get; set; }
        public string? HorarioFuncionamientoPub { get; set; }

        public string? NumeroLicenciaPub { get; set; }
        public int? AnioLicenciaPub { get; set; }
        public string? DistritoLicenciaPub { get; set; }

        public string? UsuarioRegistraPub { get; set; }
        // ESTADO DE LA RESOLUCIÓN
        public string? EstadoSolicitudPub { get; set; }
        public string? EstadoResolucionPub { get; set; }

        // INFORME Y RESOLUCIÓN
        public string? NumeroInformeEspecialistaPub { get; set; }
        public DateTime? FechaInformeEspecialistaPub { get; set; }
        public string? NumeroResolucionPub { get; set; }
        public DateTime? FechaResolucionPub { get; set; }
        public DateTime? FechaEmisionSistemaPub { get; set; }
        public string? TipoResolucionPub { get; set; }
        public string? NumeroAutorizacionPub { get; set; }
        public string? NombreReciboPagoPub { get; set; }

        // SOLICITANTE
        public int? TipoPersona { get; set; }
        public string? CodigoContribuyente { get; set; }
        public string? NombreSolicitante { get; set; }
        public string? Nombres { get; set; }
        public string? ApellidoPaterno { get; set; }
        public string? ApellidoMaterno { get; set; }
        public string? DNI { get; set; }
        public string? RUC { get; set; }
        public string? Correo { get; set; }
        public string? Telefono { get; set; }
        public string? DireccionSolicitante { get; set; }
        public string? Denominacion { get; set; }
        public string? EmpresaDenominacion { get; set; }
        public string? NombreRepresentanteLegal { get; set; }
        public string? TipoDocumentoRepresentante { get; set; }
        public string? NumeroDocumentoRepresentante { get; set; }
        public string EstadoTemporalidadPub { get; set; } = string.Empty;
        public string? CoordenadasPub { get; set; }
        public string? LeyendaPub { get; set; }


        // ESTADO DEL CERTIFICADO
        public string EstadoCertificadoPub { get; set; } = "PENDIENTE";

        // REQUISITOS
        public List<VerSolicitudRequisitoModel> Requisitos { get; set; } = new();
    }

    public class VerSolicitudRequisitoModel
    {
        public int IdRequisitoPub { get; set; }
        public int IdCatalogoRequisitoPub { get; set; }
        public string? GrupoRequisitoPub { get; set; }
        public string? CodigoRequisitoPub { get; set; }
        public bool PresentadoPub { get; set; }
    }
}