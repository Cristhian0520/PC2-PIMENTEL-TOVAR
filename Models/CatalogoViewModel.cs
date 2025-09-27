using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace PC2_PIMENTEL_TOVAR.Models
{
    public class CatalogoViewModel
    {
        public IEnumerable<Inmueble> Inmuebles { get; set; } = new List<Inmueble>();

        // filtros
        public string? Ciudad { get; set; }
        public TipoInmueble? Tipo { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "El precio debe ser >= 0")]
        public decimal? PrecioMin { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "El precio debe ser >= 0")]
        public decimal? PrecioMax { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "Dormitorios debe ser >= 0")]
        public int? Dormitorios { get; set; }

        // paginación
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 6;
        public int Total { get; set; }
    }
}
