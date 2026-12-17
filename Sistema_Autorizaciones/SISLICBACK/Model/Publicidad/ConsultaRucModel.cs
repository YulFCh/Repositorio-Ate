namespace SISLICBACK.Model.Publicidad
{
    public class ConsultaRucModel
    {
        public string Ruc { get; set; } = string.Empty;

        public List<RepresentanteLegalModel> Representantes { get; set; } = new();

        public string? des_parreg { get; set; }

        public string? des_asiento { get; set; }

        public bool esActivo { get; set; }

        public string? ddp_nombre { get; set; }
    }
}