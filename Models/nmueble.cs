using System.ComponentModel.DataAnnotations;

namespace PC2_PIMENTEL_TOVAR.Models
{
    public enum TipoInmueble { Departamento, Casa, Oficina, Local }

    public class Inmueble
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(20)]
        public string Codigo { get; set; } = string.Empty; // único

        [Required]
        public string Titulo { get; set; } = string.Empty;

        public string? Imagen { get; set; }

        [Required]
        public TipoInmueble Tipo { get; set; }

        [Required]
        public string Ciudad { get; set; } = string.Empty;

        [Required]
        public string Direccion { get; set; } = string.Empty;

        [Range(0, 20)]
        public int Dormitorios { get; set; }

        [Range(0, 20)]
        public int Banos { get; set; }

        [Range(1, int.MaxValue)]
        public int MetrosCuadrados { get; set; }

        [Range(1, double.MaxValue)]
        public decimal Precio { get; set; }

        public bool Activo { get; set; } = true;

        public ICollection<Visita>? Visitas { get; set; }
        public ICollection<Reserva>? Reservas { get; set; }
    }
}
