namespace SISLICBACK.Model.Publicidad.Certificado
{
    public class AnularCertificadoPubModel
    {
        public int IdSolicitudPub { get; set; }

        public string UsuarioAnulacion { get; set; } = string.Empty;

        public string MotivoAnulacion { get; set; } = string.Empty;
    }
}