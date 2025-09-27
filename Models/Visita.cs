using System.ComponentModel.DataAnnotations;

namespace PC2_PIMENTEL_TOVAR.Models
{
    public enum EstadoVisita { Solicitada, Confirmada, Cancelada }

    public class Visita
    {
        public int Id { get; set; }

        [Required]
        public int InmuebleId { get; set; }
        public Inmueble? Inmueble { get; set; }

        [Required]
        public string UsuarioId { get; set; } = string.Empty; // IdentityUser.Id

        [Required]
        public DateTime FechaInicio { get; set; }

        [Required]
        public DateTime FechaFin { get; set; }

        [Required]
        public EstadoVisita Estado { get; set; } = EstadoVisita.Solicitada;

        public string? Notas { get; set; }
    }
}
