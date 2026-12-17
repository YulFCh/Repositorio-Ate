
namespace SISLICBACK.Model.Publicidad.Resolucion
{
    public class ResolucionAuditoriaPubModel
    {
        public int IdAuditoriaResolucionPub { get; set; }

        public int IdResolucionPub { get; set; }
        public int IdSolicitudPub { get; set; }

        public string AccionPub { get; set; } = string.Empty;

        public string? EstadoAnteriorPub { get; set; }
        public string? EstadoNuevoPub { get; set; }

        public string? DescripcionPub { get; set; }

        public string UsuarioAuditoriaPub { get; set; } = string.Empty;

        public DateTime FechaAuditoriaPub { get; set; }
    }
}
