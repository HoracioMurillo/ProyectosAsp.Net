using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PortafolioNet.Data;
using PortafolioNet.Services;
using PortafolioNet.ViewModels;

namespace PortafolioNet.Controllers
{
    public class AuthController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IEmailService _emailService;

        public AuthController(ApplicationDbContext context, IEmailService emailService)
        {
            _context = context;
            _emailService = emailService;
        }


        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var usuario = await _context.Usuarios
                .FirstOrDefaultAsync(u => u.Email == model.Email && u.Activo);

            if (usuario == null || !BCrypt.Net.BCrypt.Verify(model.Password, usuario.PasswordHash))
            {
                TempData["Error"] = "No se encontró el usuario o la contraseña es incorrecta";
                return RedirectToAction(nameof(Login));
            }

            // Sesión
            HttpContext.Session.SetInt32("UserId", usuario.Id);
            HttpContext.Session.SetString("UserRole", usuario.Rol);
            HttpContext.Session.SetString("UserName", usuario.Nombre);

            TempData["Success"] = $"Bienvenido {usuario.Nombre}";
            return RedirectToAction("Index", "Contactos");
        }


        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }

        [HttpGet]
        public IActionResult ForgotPassword()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> ForgotPassword(string email)
        {
            var user = await _context.Usuarios.FirstOrDefaultAsync(x => x.Email == email && x.Activo);

            if (user == null)
            {
                TempData["Error"] = "Correo no registrado";
                return RedirectToAction(nameof(ForgotPassword));
            }

            var newPassword = Guid.NewGuid().ToString("N")[..8];
            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(newPassword);
            await _context.SaveChangesAsync();

            await _emailService.SendAsync(
                email,
                "Recuperación de contraseña",
                $"Hola {user.Nombre}, tu nueva contraseña es: {newPassword}"
            );

            TempData["Success"] = "Se envio una nueva contraseña a tu correo";
            return RedirectToAction(nameof(Login));
        }

    }
}
