
namespace SISLICBACK.Model.Publicidad.Resolucion
{
    public class ResolucionPubModel
    {
        // IDENTIFICACIÓN
        public int IdResolucionPub { get; set; }
        public int IdSolicitudPub { get; set; }

        // DATOS DE LA RESOLUCIÓN
        public string TipoResolucionPub { get; set; } = string.Empty;
        public string ModalidadResolucionPub { get; set; } = "GENERADA";
         
        public string NumeroInformeEspecialistaPub { get; set; } = string.Empty;
        public DateTime? FechaInformeEspecialistaPub { get; set; }

        public string? NumeroResolucionPub { get; set; }
        public DateTime? FechaResolucionPub { get; set; }
        public string? NumeroAutorizacionPub { get; set; }

        // DOCUMENTO PDF OFICIAL
        public byte[]? ArchivoPdfPub { get; set; }
        public string? NombreArchivoPdfPub { get; set; }

        // ESTADO
        public string EstadoResolucionPub { get; set; } = "EN PROCESO";

        // AUDITORÍA DE REGISTRO
        public string UsuarioRegistroPub { get; set; } = string.Empty;
        public DateTime FechaRegistroPub { get; set; }

        // AUDITORÍA DE GENERACIÓN WORD
        public DateTime? FechaGeneracionWordPub { get; set; }
        public string? UsuarioGeneracionWordPub { get; set; }

        // AUDITORÍA DE EMISIÓN
        public DateTime? FechaEmisionSistemaPub { get; set; }
        public string? UsuarioEmisionPub { get; set; }

        // AUDITORÍA DE MODIFICACIÓN
        public DateTime? FechaModificacionPub { get; set; }
        public string? UsuarioModificacionPub { get; set; }
        public string? MotivoModificacionPub { get; set; }

        // AUDITORÍA DE ANULACIÓN
        public DateTime? FechaAnulacionPub { get; set; }
        public string? UsuarioAnulaPub { get; set; }
        public string? MotivoAnulacionPub { get; set; }
    }
}
