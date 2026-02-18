using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PortafolioNet.Data;
using PortafolioNet.Models;

namespace PortafolioNet.Controllers
{
    public class ContactosController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ContactosController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            return View(await _context.Contactos.ToListAsync());
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Contacto contacto)
        {
            if (!ModelState.IsValid)
                return View(contacto);

            _context.Contactos.Add(contacto);
            await _context.SaveChangesAsync();

            TempData["Success"] = $"Se ha creado el contacto {contacto.Nombre}";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Contacto contacto)
        {
            if (!ModelState.IsValid)
                return View(contacto);

            _context.Update(contacto);
            await _context.SaveChangesAsync();

            TempData["Success"] = $"Se ha editado el contacto {contacto.Nombre} correctamente";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            var contacto = await _context.Contactos.FindAsync(id);
            if (contacto == null) return NotFound();

            _context.Contactos.Remove(contacto);
            await _context.SaveChangesAsync();

            TempData["Success"] = $"Contacto {contacto.Nombre} eliminado";
            return RedirectToAction(nameof(Index));
        }

    }
}
