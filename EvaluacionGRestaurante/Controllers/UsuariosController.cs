using EvaluacionGRestaurante.Data;
using EvaluacionGRestaurante.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace EvaluacionGRestaurante.Controllers
{
    [Authorize(Roles = "Admin")]
    public class UsuariosController : Controller
    {
        private readonly AppDbContext _context;
        private readonly PasswordHasher<Usuario> _hasher = new();

        public UsuariosController(AppDbContext context)
        {
            _context = context;
        }

        // Vista principal
        public async Task<IActionResult> Index()
        {
            var usuarios = await _context.Usuarios.AsNoTracking().ToListAsync();
            return View(usuarios);
        }

        // Solo la tabla para refrescar por AJAX
        [HttpGet]
        public async Task<IActionResult> Table()
        {
            var usuarios = await _context.Usuarios.AsNoTracking().ToListAsync();
            return PartialView("_Table", usuarios);
        }

        // GET: Create (partial para modal)
        [HttpGet]
        public IActionResult Create()
        {
            return PartialView("_CreateEdit", new Usuario());
        }

        // POST: Create (JSON si ok, partial si hay errores)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Usuario usuario, string password)
        {
            ModelState.Remove(nameof(Usuario.PasswordHash));
            if (!ModelState.IsValid)
                return PartialView("_CreateEdit", usuario);

            if (string.IsNullOrWhiteSpace(password))
            {
                ModelState.AddModelError(string.Empty, "La contraseña es obligatoria.");
                return PartialView("_CreateEdit", usuario);
            }

            var exists = await _context.Usuarios.AnyAsync(u => u.Username == usuario.Username);
            if (exists)
            {
                ModelState.AddModelError(nameof(Usuario.Username), "El username ya existe.");
                return PartialView("_CreateEdit", usuario);
            }

            usuario.PasswordHash = _hasher.HashPassword(usuario, password);
            _context.Add(usuario);
            await _context.SaveChangesAsync();

            return Json(new { ok = true });
        }

        // GET: Edit (partial para modal)
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var usuario = await _context.Usuarios.FindAsync(id);
            if (usuario == null) return NotFound();
            return PartialView("_CreateEdit", usuario);
        }

        // POST: Edit (JSON si ok, partial si hay errores)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Usuario usuario, string? password)
        {
            ModelState.Remove(nameof(Usuario.PasswordHash));
            var dbUser = await _context.Usuarios.FindAsync(usuario.UsuarioId);
            if (dbUser == null) return NotFound();

            if (!ModelState.IsValid)
                return PartialView("_CreateEdit", usuario);

            // Validación de username duplicado (excluyendo el propio)
            var exists = await _context.Usuarios
                .AnyAsync(u => u.Username == usuario.Username && u.UsuarioId != usuario.UsuarioId);
            if (exists)
            {
                ModelState.AddModelError(nameof(Usuario.Username), "El username ya existe.");
                return PartialView("_CreateEdit", usuario);
            }

            dbUser.Username = usuario.Username;
            dbUser.Rol = usuario.Rol;
            if (!string.IsNullOrWhiteSpace(password))
                dbUser.PasswordHash = _hasher.HashPassword(dbUser, password);

            await _context.SaveChangesAsync();
            return Json(new { ok = true });
        }


        // GET: Delete (partial para modal)
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var usuario = await _context.Usuarios.FindAsync(id);
            if (usuario == null) return NotFound();
            return PartialView("_Delete", usuario);
        }

        // POST: Delete (JSON)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var usuario = await _context.Usuarios.FindAsync(id);
            if (usuario != null)
            {
                _context.Usuarios.Remove(usuario);
                await _context.SaveChangesAsync();
            }
            return Json(new { ok = true });
        }
    }
}
