using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PC2_PIMENTEL_TOVAR.Data;
using PC2_PIMENTEL_TOVAR.Models;
using System.Linq;
using System.Threading.Tasks;

namespace PC2_PIMENTEL_TOVAR.Controllers
{
    public class InmueblesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public InmueblesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /Inmuebles/Catalogo
        public async Task<IActionResult> Catalogo([FromQuery] CatalogoViewModel vm)
        {
            if (vm == null) vm = new CatalogoViewModel();
            // Validaciones del ViewModel (DataAnnotations se aplican automáticamente)
            if (!ModelState.IsValid)
            {
                // seguimos para que se muestren los errores; la vista los mostrará
            }

            var q = _context.Inmuebles.AsQueryable().Where(i => i.Activo);

            if (!string.IsNullOrWhiteSpace(vm.Ciudad))
                q = q.Where(i => i.Ciudad.Contains(vm.Ciudad));

            if (vm.Tipo.HasValue)
                q = q.Where(i => i.Tipo == vm.Tipo.Value);

            if (vm.PrecioMin.HasValue)
                q = q.Where(i => i.Precio >= vm.PrecioMin.Value);

            if (vm.PrecioMax.HasValue)
                q = q.Where(i => i.Precio <= vm.PrecioMax.Value);

            if (vm.Dormitorios.HasValue)
                q = q.Where(i => i.Dormitorios >= vm.Dormitorios.Value);

            // coherencia de rango precios (server-side)
            if (vm.PrecioMin.HasValue && vm.PrecioMax.HasValue && vm.PrecioMin > vm.PrecioMax)
            {
                ModelState.AddModelError(string.Empty, "El precio mínimo no puede ser mayor que el precio máximo.");
            }

            vm.Total = await q.CountAsync();

            if (vm.Page <= 0) vm.Page = 1;
            if (vm.PageSize <= 0) vm.PageSize = 6;

            vm.Inmuebles = await q
                .OrderBy(i => i.Id)
                .Skip((vm.Page - 1) * vm.PageSize)
                .Take(vm.PageSize)
                .ToListAsync();

            return View(vm);
        }

        // GET: /Inmuebles/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return BadRequest();

            var inmueble = await _context.Inmuebles.FirstOrDefaultAsync(i => i.Id == id.Value);
            if (inmueble == null) return NotFound();

            return View(inmueble); // Views/Inmuebles/Details.cshtml
        }
    }
}

