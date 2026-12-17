
using Microsoft.AspNetCore.Http;

namespace SISLICBACK.Model.Publicidad.Certificado
{
    public class EmitirCertificadoPubModel
    {
        public int IdSolicitudPub { get; set; }

        // CERTIFICADO FIRMADO
        public IFormFile? ArchivoCertificadoFirmadoPub { get; set; }

        // RECIBO DE PAGO
        public IFormFile? ArchivoReciboPagoPub { get; set; }

        // DATOS DEL PAGO
        public string NumeroReciboPub { get; set; } = string.Empty;

        public decimal MontoPagoPub { get; set; }

        public DateTime FechaPagoPub { get; set; }

        // USUARIO QUE REALIZA EL REGISTRO
        public string UsuarioEmisionPub { get; set; } = string.Empty;
    }
}
