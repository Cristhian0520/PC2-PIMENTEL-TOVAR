using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace PC2_PIMENTEL_TOVAR.Models
{
    public class CatalogoFilter : IValidatableObject
    {
        public string? Ciudad { get; set; }
        public TipoInmueble? Tipo { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "El precio debe ser >= 0")]
        public decimal? PrecioMin { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "El precio debe ser >= 0")]
        public decimal? PrecioMax { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "Dormitorios debe ser >= 0")]
        public int? Dormitorios { get; set; }

        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 6;

        // Resultado llenado por el controlador
        public int Total { get; set; }
        public List<Inmueble>? Resultados { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (PrecioMin.HasValue && PrecioMax.HasValue && PrecioMin.Value > PrecioMax.Value)
                yield return new ValidationResult("El precio mínimo no puede ser mayor que el máximo",
                    new[] { nameof(PrecioMin), nameof(PrecioMax) });
        }
    }
}
