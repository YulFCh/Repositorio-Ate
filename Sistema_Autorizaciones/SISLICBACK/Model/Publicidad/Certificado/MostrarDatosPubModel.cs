
namespace SISLICBACK.Model.Publicidad.Certificado
{
    public class MostrarDatosPubModel
    {
        // IDENTIFICACIÓN DEL CERTIFICADO
        public string NumeroAutorizacionPub { get; set; } = string.Empty;
        public string NumeroResolucionPub { get; set; } = string.Empty;
        public string NumeroExpedientePub { get; set; } = string.Empty;

        // DATOS DEL TITULAR
        public string NombreTitular { get; set; } = string.Empty;
        public string TipoDocumento { get; set; } = string.Empty;
        public string NumeroDocumento { get; set; } = string.Empty;

        // UBICACIÓN
        public string DireccionGeograficaPub { get; set; } = string.Empty;
        public string UbicacionFisicaPub { get; set; } = string.Empty;

        // CARACTERÍSTICAS DEL ELEMENTO PUBLICITARIO
        public string TipologiaPublicidadPub { get; set; } = string.Empty;
        public string ClasificacionTecnicaPub { get; set; } = string.Empty;
        public string MaterialPredominantePub { get; set; } = string.Empty;
        public string MedidaBasePub { get; set; } = string.Empty;
        public string MedidaAlturaPub { get; set; } = string.Empty;
        public string MedidaAreaPub { get; set; } = string.Empty;
        public string NumeroCarasPub { get; set; } = string.Empty;
        public string? LeyendaPub { get; set; }

        // VIGENCIA
        public string TipoTemporalidadPub { get; set; } = string.Empty;
        public string FechaInicioTemporalidadPub { get; set; } = string.Empty;
        public string FechaFinalTemporalidadPub { get; set; } = string.Empty;

        // EMISIÓN
        public string FechaEmisionSistemaPub { get; set; } = string.Empty;
    }
}
