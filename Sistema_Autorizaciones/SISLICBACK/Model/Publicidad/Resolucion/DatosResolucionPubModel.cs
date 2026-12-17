
namespace SISLICBACK.Model.Publicidad.Resolucion
{
    public class DatosResolucionPubModel
    {
        // DATOS DE LA SOLICITUD
        public string NumeroExpedientePub { get; set; } = string.Empty;
        public string FechaExpedientePub { get; set; } = string.Empty;

        // DATOS DEL SOLICITANTE
        public string EmpresaDenominacion { get; set; } = string.Empty;
        public string NroRuc { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public string NroDni { get; set; } = string.Empty;
        public string NroPartida { get; set; } = string.Empty;
        public string Direccion { get; set; } = string.Empty;

        // UBICACIÓN Y TEMPORALIDAD
        public string DireccionGeograficaPub { get; set; } = string.Empty;
        public string UbicacionFisicaPub { get; set; } = string.Empty;
        public string TipoTemporalidadPub { get; set; } = string.Empty;
        public string FechaInicioTemporalidadPub { get; set; } = string.Empty;
        public string FechaFinalTemporalidadPub { get; set; } = string.Empty;
        public string NumeroDiasTemporalidadPub { get; set; } = string.Empty;
        public string? LeyendaPub { get; set; }

        // CARACTERÍSTICAS DEL ELEMENTO PUBLICITARIO
        public string TipologiaPublicidadPub { get; set; } = string.Empty;
        public string ClasificacionTecnicaPub { get; set; } = string.Empty;
        public string MaterialPredominantePub { get; set; } = string.Empty;
        public string MedidaBasePub { get; set; } = string.Empty;
        public string MedidaAlturaPub { get; set; } = string.Empty;
        public string MedidaAreaPub { get; set; } = string.Empty;
        public string NumeroCarasPub { get; set; } = string.Empty;
    }
}
