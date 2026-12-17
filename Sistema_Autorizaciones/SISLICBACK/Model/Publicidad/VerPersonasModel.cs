namespace SISLICBACK.Model.Publicidad
{
    public class VerPersonasModel
    {
        public int IdSolicitante { get; set; }
        public string nombre { get; set; } = string.Empty;
        public string nrodni { get; set; } = string.Empty;
        public string correo { get; set; } = string.Empty;
        public string telefono { get; set; } = string.Empty;
        public string nroruc { get; set; } = string.Empty;
        public string direccion { get; set; } = string.Empty;
        public string tipo_persona { get; set; } = string.Empty;
        public string tipo_doc { get; set; } = string.Empty;
        public string nropartida_e { get; set; } = string.Empty;
        public string nroAsiento_sunarp { get; set; } = string.Empty;
        public string empresa_denominacion { get; set; } = string.Empty;
        public string operador { get; set; } = string.Empty;
        public DateTime fecharegistro { get; set; }
    }
}