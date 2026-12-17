
namespace SISLICBACK.Model.Publicidad.Resolucion
{
    public class RegistroResolucionPubModel
    {
        public int IdSolicitudPub { get; set; }

        public string TipoResolucionPub { get; set; } = string.Empty;

        public string NumeroInformeEspecialistaPub { get; set; } = string.Empty;

        public DateTime? FechaInformeEspecialistaPub { get; set; }

        public string UsuarioRegistroPub { get; set; } = string.Empty;

        public string UsuarioGeneracionWordPub { get; set; } = string.Empty;

        // DATOS PARA MODIFICACIÓN
        public string UsuarioModificacionPub { get; set; } = string.Empty;

        public string MotivoModificacionPub { get; set; } = string.Empty;
    }
}
