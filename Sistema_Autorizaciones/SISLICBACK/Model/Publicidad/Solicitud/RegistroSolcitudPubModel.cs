
namespace SISLICBACK.Model.Publicidad.Solicitud
{
    public class RegistroSolicitudModel
    {
        // IDENTIFICACIÓN DEL SOLICITANTE
        public int IdSolicitante { get; set; }
        public string operador { get; set; } = string.Empty;

        // DATOS DEL EXPEDIENTE
        public string NumeroExpedientePub { get; set; } = string.Empty;
        public DateTime FechaExpedientePub { get; set; }

        // UBICACIÓN FÍSICA
        public string UbicacionFisicaPub { get; set; } = string.Empty;
        public string? DescripcionUbicacionOtrosPub { get; set; }

        // CARACTERÍSTICAS DEL ELEMENTO PUBLICITARIO
        public string TipologiaPublicidadPub { get; set; } = string.Empty;
        public string? DescripcionTipologiaOtrosPub { get; set; }

        public string ClasificacionTecnicaPub { get; set; } = string.Empty;
        public string? DescripcionClasificacionOtrosPub { get; set; }

        public string EstructuraMarcoPub { get; set; } = string.Empty;
        public string? DescripcionEstructuraOtrosPub { get; set; }

        public string MaterialPredominantePub { get; set; } = string.Empty;
        public string? DescripcionMaterialOtrosPub { get; set; }

        // UBICACIÓN GEOGRÁFICA
        public string DireccionGeograficaPub { get; set; } = string.Empty;
        public string ZonaUrbanaPub { get; set; } = string.Empty;
        public string ZonificacionPub { get; set; } = string.Empty;

        // DIMENSIONES
        public decimal MedidaBasePub { get; set; }
        public decimal MedidaAlturaPub { get; set; }
        public int NumeroCarasPub { get; set; }

        // TEMPORALIDAD
        public string TipoTemporalidadPub { get; set; } = string.Empty;
        public DateTime? FechaInicioTemporalidadPub { get; set; }
        public DateTime? FechaFinalTemporalidadPub { get; set; }

        // HORARIO
        public string? HorarioFuncionamientoPub { get; set; }

        // LICENCIA DE FUNCIONAMIENTO (OPCIONAL)
        public string? NumeroLicenciaPub { get; set; }
        public int? AnioLicenciaPub { get; set; }
        public string? DistritoLicenciaPub { get; set; }

        public string? CoordenadasPub { get; set; }
        public string? LeyendaPub { get; set; }

        // REQUISITOS
        public List<RegistroSolicitudRequisitoModel> Requisitos { get; set; } = new();
    }

    public class RegistroSolicitudRequisitoModel
    {
        public string GrupoRequisitoPub { get; set; } = string.Empty;

        public string CodigoRequisitoPub { get; set; } = string.Empty;

        public bool PresentadoPub { get; set; }
    }
}
