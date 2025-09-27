using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PC2_PIMENTEL_TOVAR.Data;
using PC2_PIMENTEL_TOVAR.Models;

namespace PC2_PIMENTEL_TOVAR.Controllers
{
    [Authorize]
    public class ReservasController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ReservasController(ApplicationDbContext context)
        {
            _context = context;
        }

        // POST: Agendar visita
        [HttpPost]
        public async Task<IActionResult> AgendarVisita(int inmuebleId, DateTime fechaInicio, DateTime fechaFin, string? notas)
        {
            // Validar rango horario (08:00–19:00)
            if (fechaInicio.Hour < 8 || fechaFin.Hour > 19)
            {
                TempData["Error"] = "Las visitas solo se permiten entre las 08:00 y 19:00.";
                return RedirectToAction("Details", "Catalogo", new { id = inmuebleId });
            }

            // Validar solapamiento
            bool solapada = await _context.Visitas.AnyAsync(v =>
                v.InmuebleId == inmuebleId &&
                ((fechaInicio >= v.FechaInicio && fechaInicio < v.FechaFin) ||
                 (fechaFin > v.FechaInicio && fechaFin <= v.FechaFin)));

            if (solapada)
            {
                TempData["Error"] = "Ya existe una visita programada en este horario.";
                return RedirectToAction("Details", "Catalogo", new { id = inmuebleId });
            }

            var visita = new Visita
            {
                InmuebleId = inmuebleId,
                FechaInicio = fechaInicio,
                FechaFin = fechaFin,
                Notas = notas ?? "",
                UsuarioId = User.Identity!.Name!
            };

            _context.Visitas.Add(visita);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Visita agendada correctamente.";
            return RedirectToAction("Details", "Catalogo", new { id = inmuebleId });
        }

        // POST: Reservar
        [HttpPost]
        public async Task<IActionResult> Reservar(int inmuebleId)
        {
            // Verificar si ya hay una reserva activa
            bool existeReserva = await _context.Reservas.AnyAsync(r =>
                r.InmuebleId == inmuebleId && r.FechaExpiracion > DateTime.Now);

            if (existeReserva)
            {
                TempData["Error"] = "Ya existe una reserva activa para este inmueble.";
                return RedirectToAction("Details", "Catalogo", new { id = inmuebleId });
            }

            var reserva = new Reserva
            {
                InmuebleId = inmuebleId,
                UsuarioId = User.Identity!.Name!,
                FechaCreacion = DateTime.Now,
                FechaExpiracion = DateTime.Now.AddHours(48)
            };

            _context.Reservas.Add(reserva);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Reserva realizada por 48 horas.";
            return RedirectToAction("Details", "Catalogo", new { id = inmuebleId });
        }
    }
}
