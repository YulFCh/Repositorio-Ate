using System.ComponentModel.DataAnnotations;

namespace SISLICBACK.Model.Publicidad
{
    public class RegistroPersonaModel
    {
        [Required]
        [Range(1, 2, ErrorMessage = "El tipo de persona debe ser 1 o 2.")]
        public int tipo_persona { get; set; }

        [Required]
        [StringLength(15)]
        public string nrodni { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string apellido_pat { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string apellido_mat { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string nombres { get; set; } = string.Empty;

        // Datos exclusivos de persona jurídica
        [StringLength(100)]
        public string? nropartida_e { get; set; }

        [StringLength(100)]
        public string? nroAsiento_sunarp { get; set; }

        [StringLength(13)]
        public string? nroruc { get; set; }

        public string? empresa_denominacion { get; set; }

        // Datos de ubicación y contacto
        [Required]
        [StringLength(100)]
        public string departamento { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string provincia { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string distrito { get; set; } = string.Empty;

        [Required]
        public string direccion { get; set; } = string.Empty;

        [Required]
        [StringLength(60)]
        public string telefono { get; set; } = string.Empty;

        [StringLength(100)]
        public string operador { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        [EmailAddress]
        public string correo { get; set; } = string.Empty;

        [Range(1, int.MaxValue)]
        public int tipo_doc { get; set; }
    }
}