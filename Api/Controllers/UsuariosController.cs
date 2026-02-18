using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PortafolioNet.Data;
using PortafolioNet.Filters;
using PortafolioNet.Models;
using PortafolioNet.ViewModels;

namespace PortafolioNet.Controllers
{
    [AuthorizeRole("Admin")]
    public class UsuariosController : Controller
    {
        private readonly ApplicationDbContext _context;

        public UsuariosController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Usuarios
        public async Task<IActionResult> Index()
        {
            var usuarios = await _context.Usuarios.ToListAsync();
            return View(usuarios);
        }
        // GET
        public IActionResult Create()
        {
            return View();
        }

        // POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(UsuarioCreateViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            if (await _context.Usuarios.AnyAsync(u => u.Email == model.Email))
            {
                TempData["Error"] = "El correo ya existe";
                return RedirectToAction(nameof(Create));
            }

            var usuario = new Usuario
            {
                Nombre = model.Nombre,
                Email = model.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(model.Password),
                Rol = model.Rol,
                Activo = true
            };

            _context.Usuarios.Add(usuario);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Usuario creado correctamente";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var u = await _context.Usuarios.FindAsync(id);
            if (u == null) return NotFound();

            return View(new UsuarioEditViewModel
            {
                Id = u.Id,
                Nombre = u.Nombre,
                Email = u.Email,
                Rol = u.Rol,
                Activo = u.Activo
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(UsuarioEditViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var u = await _context.Usuarios.FindAsync(model.Id);
            if (u == null) return NotFound();

            u.Nombre = model.Nombre;
            u.Email = model.Email;
            u.Rol = model.Rol;
            u.Activo = model.Activo;

            await _context.SaveChangesAsync();

            TempData["Success"] = "Usuario actualizado";
            return RedirectToAction(nameof(Index));
        }
    }
}


